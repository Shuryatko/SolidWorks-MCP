using SolidWorksMcp.Core;
using SolidWorksMcp.Server.Hosting;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using SolidWorksMcp.Core.Com;
using Xunit;

namespace SolidWorksMcp.UnitTests;

public class ConnectionDiagnosticsTests
{
    private sealed class Sink(bool enabled = true, bool broken = false) : ILogger
    {
        public readonly List<string> Lines = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel level) => enabled && level == LogLevel.Debug;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error,
            Func<TState, Exception?, string> format)
        {
            if (broken) throw new IOException();
            Lines.Add(format(state, error) + error);
        }
    }

    [Theory]
    [InlineData(0, "0x00000000(S_OK)")]
    [InlineData(1, "0x00000001(S_FALSE)")]
    [InlineData(unchecked((int)0x800401E3), "0x800401E3(MK_E_UNAVAILABLE)")]
    [InlineData(unchecked((int)0x80070005), "0x80070005(E_ACCESSDENIED)")]
    [InlineData(-1, "0xFFFFFFFF(unknown)")]
    public void FormatsSignedCodes(int hr, string expected) =>
        Assert.Equal(expected, ConnectionDiagnostics.HResult(hr));

    [Theory]
    [InlineData(0x80010108u, true, false)]
    [InlineData(0x8001010Au, false, true)]
    [InlineData(0x80070005u, false, false)]
    [InlineData(0x800401E3u, false, false)]
    public void KeepsDisconnectSeparateFromBusyAndLookup(uint hr, bool disconnected, bool busy)
    {
        var error = new COMException("private", unchecked((int)hr));
        Assert.Equal(disconnected, ComArgs.IsDisconnect(error));
        Assert.Equal(busy, ComArgs.IsRejected(error));
    }

    [Fact]
    public void UnavailableDoesNotMeanZero()
    {
        Assert.Equal("unavailable", ConnectionDiagnostics.Number(() => null));
        Assert.Equal("unavailable", ConnectionDiagnostics.Number(() => throw new UnauthorizedAccessException("private")));
        Assert.Equal("0", ConnectionDiagnostics.Number(() => 0));
    }

    [Fact]
    public void DisabledDoesNotProbe()
    {
        bool called = false;
        ConnectionDiagnostics.Debug(new Sink(false), () => { called = true; return ""; });
        Assert.False(called);
    }

    private static int Resolve(string progId, out Guid clsid)
    {
        Assert.Equal("SldWorks.Application", progId);
        clsid = Guid.Empty;
        return 0;
    }

    [Fact]
    public void FailedResolutionSkipsLookup()
    {
        var log = new Sink();
        var result = ComAttachment.Running(log,
            (string name, out Guid id) => { id = default; return unchecked((int)0x800401F3); },
            (ref Guid id, IntPtr reserved, out object? value) => throw new InvalidOperationException(),
            o => o as string);
        Assert.Null(result);
        Assert.Contains(log.Lines, x => x.Contains("stage=CLSIDFromProgID hr=0x800401F3"));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(unchecked((int)0x800401E3))]
    [InlineData(unchecked((int)0x80070005))]
    public void LookupFailureStillReturnsNullWithoutCasting(int hr)
    {
        var log = new Sink();
        Assert.Null(ComAttachment.Running<string>(log, Resolve,
            (ref Guid id, IntPtr reserved, out object? value) => { value = "private"; return hr; },
            _ => throw new InvalidOperationException()));
        Assert.Contains(log.Lines, x => x.Contains($"stage=GetActiveObject hr={ConnectionDiagnostics.HResult(hr)}"));
    }

    [Fact]
    public void InterfaceMismatchNeverFormatsReturnedValue()
    {
        var log = new Sink();
        Assert.Null(ComAttachment.Running(log, Resolve,
            (ref Guid id, IntPtr reserved, out object? value) => { value = "private"; return 0; },
            o => o as Stream));
        Assert.Contains(log.Lines, x => x.Contains("ISldWorks=mismatch"));
        Assert.DoesNotContain(log.Lines, x => x.Contains("private"));
    }

    [Fact]
    public void ExceptionPropagatesWithoutLeakingMessage()
    {
        var log = new Sink();
        var error = new COMException("private\nS-1-5-21-123 C:\\private", unchecked((int)0x80070005));
        Assert.Same(error, Assert.Throws<COMException>(() => ComAttachment.Running(log, Resolve,
            (ref Guid id, IntPtr reserved, out object? value) => throw error, o => o as string)));
        Assert.Contains(log.Lines, x => x.Contains("stage=GetActiveObject exceptionHr=0x80070005"));
        Assert.DoesNotContain(log.Lines, x => x.Contains("private") || x.Contains("S-1-") || x.Contains('\n'));
    }

    [Fact]
    public void BrokenLoggerCannotPreventSuccess()
    {
        var result = ComAttachment.Running(new Sink(broken: true), Resolve,
            (ref Guid id, IntPtr reserved, out object? value) => { value = "ok"; return 0; },
            o => o as string);
        Assert.Equal("ok", result);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void FailedLookupRetainsNotConnected(bool visible, bool mayLaunch)
    {
        var ex = Assert.Throws<SwException>(() => ComAttachment.CheckLaunch(visible ? [123] : [], mayLaunch));
        Assert.Equal("NOT_CONNECTED", ex.Code);
        Assert.Contains(visible ? "pid 123" : "not running", ex.Message);
    }

    [Fact]
    public void ExistingExplicitLaunchDecisionStillAllowedWithoutProcess() =>
        ComAttachment.CheckLaunch([], true);

    private sealed class TempDirectory : IDisposable
    {
        public DirectoryInfo Directory { get; } = System.IO.Directory.CreateTempSubdirectory();
        public void Dispose() => Directory.Delete(recursive: true);
    }

    [Theory]
    [InlineData(LogLevel.Information)]
    [InlineData(LogLevel.Debug)]
    public void FileProviderGatesAndFormatsContext(LogLevel level)
    {
        using var temp = new TempDirectory();
        var dir = temp.Directory;
        using (var provider = new FileLoggerProvider(dir.FullName, level))
            ConnectionDiagnostics.Debug(provider.CreateLogger("test"), ConnectionDiagnostics.Context);

        var lines = dir.GetFiles("*.log").SelectMany(f => File.ReadAllLines(f.FullName)).ToArray();
        if (level == LogLevel.Information)
        {
            Assert.Empty(lines);
            return;
        }
        Assert.Matches(@"COM-001 pid=\d+ parentPid=(\d+|unavailable) session=(\d+|unavailable) " +
            @"processArch=\w+ osArch=\w+ integrity=\w+ restricted=(0|1|unavailable) " +
            @"apartment=\w+ swCount=(\d+|unavailable) sw=(unavailable|\[(pid=(\d+|unavailable),session=(\d+|unavailable);?)*\])$",
            Assert.Single(lines));
    }
}

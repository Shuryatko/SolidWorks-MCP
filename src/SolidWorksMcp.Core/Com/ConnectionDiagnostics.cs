using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;

namespace SolidWorksMcp.Core.Com;

/// <summary>Local diagnostics only. Never format an exception, COM object, path or process name.</summary>
internal static class ConnectionDiagnostics
{
    internal static string HResult(int hr)
    {
        var name = (uint)hr switch
        {
            0 => "S_OK",
            1 => "S_FALSE",
            0x800401F3 => "CO_E_CLASSSTRING",
            0x80040154 => "REGDB_E_CLASSNOTREG",
            0x800401E3 => "MK_E_UNAVAILABLE",
            0x80070005 => "E_ACCESSDENIED",
            0x80004002 => "E_NOINTERFACE",
            0x800401F0 => "CO_E_NOTINITIALIZED",
            0x80010106 => "RPC_E_CHANGED_MODE",
            0x8001010E => "RPC_E_WRONG_THREAD",
            0x80010001 => "RPC_E_CALL_REJECTED",
            0x8001010A => "RPC_E_SERVERCALL_RETRYLATER",
            0x80010108 => "RPC_E_DISCONNECTED",
            0x800401FD => "CO_E_OBJNOTCONNECTED",
            0x800706BA => "RPC_S_SERVER_UNAVAILABLE",
            0x800706BE => "RPC_S_CALL_FAILED",
            0x80010105 => "RPC_E_SERVERFAULT",
            _ => "unknown"
        };
        return $"0x{hr:X8}({name})";
    }

    internal static void Debug(ILogger log, Func<string> message)
    {
        try
        {
            if (log.IsEnabled(LogLevel.Debug))
                log.LogDebug("COM-001 pid={Pid} {Details}", Environment.ProcessId, message());
        }
        catch (Exception) { /* A failed probe or log sink must never change attachment. */ }
    }

    internal static string Number(Func<int?> read)
    {
        try { return read()?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "unavailable"; }
        catch (Exception) { return "unavailable"; }
    }

    internal static string Context()
    {
        var session = Number(() => { using var p = Process.GetCurrentProcess(); return p.SessionId; });
        return $"parentPid={Number(WindowsContext.ParentPid)} session={session} " +
            $"processArch={RuntimeInformation.ProcessArchitecture} osArch={RuntimeInformation.OSArchitecture} " +
            $"integrity={WindowsContext.Integrity()} restricted={Number(WindowsContext.Restricted)} " +
            $"apartment={Thread.CurrentThread.GetApartmentState()} {Processes()}";
    }

    private static string Processes()
    {
        try
        {
            var processes = Process.GetProcessesByName("SLDWORKS");
            try
            {
                var rows = processes.Select(p => $"pid={Number(() => p.Id)},session={Number(() => p.SessionId)}");
                return $"swCount={processes.Length} sw=[{string.Join(";", rows)}]";
            }
            finally { foreach (var p in processes) p.Dispose(); }
        }
        catch (Exception) { return "swCount=unavailable sw=unavailable"; }
    }
}

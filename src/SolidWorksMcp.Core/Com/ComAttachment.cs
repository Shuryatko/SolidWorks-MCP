using Microsoft.Extensions.Logging;

namespace SolidWorksMcp.Core.Com;

internal static class ComAttachment
{
    internal static void CheckLaunch(IReadOnlyList<int> running, bool mayLaunch)
    {
        if (running.Count > 0)
            throw new SwException(ErrorCodes.NotConnected,
                $"SOLIDWORKS is running (pid {string.Join(", ", running)}) but can't be reached over COM: it may still be starting, " +
                "or it runs with different privileges than this server.",
                "Wait until SOLIDWORKS has finished starting and retry. If it was started 'as administrator' (or the MCP client was), " +
                "restart one of them so both run at the same level. A second SOLIDWORKS is never launched.");
        if (!mayLaunch)
            throw new SwException(ErrorCodes.NotConnected, "SOLIDWORKS is not running.",
                "Ask the user to start SOLIDWORKS, or call sw_connect with launch=true (this starts it and takes a license seat).");
    }

    internal delegate int Resolve(string progId, out Guid clsid);
    internal delegate int Lookup(ref Guid clsid, IntPtr reserved, out object? value);

    // Preserve the original exact S_OK checks and the caller's interface cast.
    internal static T? Running<T>(ILogger log, Resolve resolve, Lookup lookup, Func<object?, T?> cast) where T : class
    {
        ConnectionDiagnostics.Debug(log, () => $"stage=lookup {ConnectionDiagnostics.Context()}");
        var stage = "CLSIDFromProgID";
        try
        {
            int clsidHr = resolve("SldWorks.Application", out var clsid);
            ConnectionDiagnostics.Debug(log, () => $"stage=CLSIDFromProgID hr={ConnectionDiagnostics.HResult(clsidHr)}");
            if (clsidHr != 0) return null;

            stage = "GetActiveObject";
            int activeHr = lookup(ref clsid, IntPtr.Zero, out var value);
            ConnectionDiagnostics.Debug(log, () => $"stage=GetActiveObject hr={ConnectionDiagnostics.HResult(activeHr)}");
            if (activeHr != 0) return null;

            stage = "interface";
            var app = cast(value);
            ConnectionDiagnostics.Debug(log, () => $"stage=interface ISldWorks={(app != null ? "match" : value == null ? "null" : "mismatch")}");
            return app;
        }
        catch (Exception ex)
        {
            ConnectionDiagnostics.Debug(log, () => $"stage={stage} exceptionHr={ConnectionDiagnostics.HResult(ex.HResult)}");
            throw;
        }
    }
}

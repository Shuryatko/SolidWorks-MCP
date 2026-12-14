using System.Runtime.InteropServices;

namespace SolidWorksMcp.Core.Com;

/// <summary>Read-only queries against this process. Pseudo handles are not owned.</summary>
internal static class WindowsContext
{
    private const int TokenIntegrityLevel = 25;
    private const int TokenIsRestricted = 40;
    private static readonly IntPtr CurrentProcessToken = new(-4); // GetCurrentProcessToken(), Windows 8+

    [DllImport("ntdll.dll")]
    private static extern int NtQueryInformationProcess(IntPtr process, int infoClass,
        [Out] IntPtr[] info, int size, out int returned);

    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool GetTokenInformation(IntPtr token, int infoClass, IntPtr buffer, int size, out int returned);

    [DllImport("advapi32.dll")]
    private static extern IntPtr GetSidSubAuthority(IntPtr sid, uint index);

    internal static int? ParentPid()
    {
        // PROCESS_BASIC_INFORMATION has six pointer-sized slots. Last is InheritedFromUniqueProcessId.
        var info = new IntPtr[6];
        int bytes = info.Length * IntPtr.Size;
        if (NtQueryInformationProcess(new IntPtr(-1), 0, info, bytes, out int size) != 0 || size != bytes)
            return null;
        return info[5].ToInt64() is > 0 and <= int.MaxValue ? info[5].ToInt32() : null;
    }

    internal static int? Restricted()
    {
        var data = Marshal.AllocHGlobal(sizeof(int));
        try
        {
            if (!GetTokenInformation(CurrentProcessToken, TokenIsRestricted, data, sizeof(int), out int size)
                || size != sizeof(int)) return null;
            return Marshal.ReadInt32(data) == 0 ? 0 : 1;
        }
        finally { Marshal.FreeHGlobal(data); }
    }

    internal static string Integrity()
    {
        try
        {
            // TOKEN_MANDATORY_LABEL contains a mandatory label SID with one integrity RID.
            // No TokenUser query and no conversion to a SID string.
            if (!GetTokenInformation(CurrentProcessToken, TokenIntegrityLevel, IntPtr.Zero, 0, out int size)
                && Marshal.GetLastWin32Error() == 122 && size >= IntPtr.Size)
            {
                var data = Marshal.AllocHGlobal(size);
                try
                {
                    if (GetTokenInformation(CurrentProcessToken, TokenIntegrityLevel, data, size, out _))
                    {
                        var label = Marshal.ReadIntPtr(data);
                        if (label != IntPtr.Zero && Marshal.ReadByte(label, 1) == 1)
                            return Marshal.ReadInt32(GetSidSubAuthority(label, 0)) switch
                            {
                                0 => "untrusted",
                                0x1000 => "low",
                                0x2000 => "medium",
                                0x2100 => "mediumPlus",
                                0x3000 => "high",
                                0x4000 => "system",
                                0x5000 => "protected",
                                _ => "other"
                            };
                    }
                }
                finally { Marshal.FreeHGlobal(data); }
            }
        }
        catch (Exception) { /* Unsupported or inaccessible. */ }
        return "unavailable";
    }
}

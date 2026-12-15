using System.Text.RegularExpressions;

namespace SolidWorksMcp.Core.Files;

/// <summary>Authorizes client destinations and manages private backups and scratch space.</summary>
public sealed class PathPolicy
{
    private static readonly Regex DeviceName = new(@"^(CON|PRN|AUX|NUL|CONIN\$|CONOUT\$|COM[0-9¹²³]|LPT[0-9¹²³])$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex ReadDeviceName = new(@"^(CON|PRN|AUX|NUL|COM[0-9]|LPT[0-9])(\..*)?$", RegexOptions.IgnoreCase);
    private static readonly StringComparer PathComparer =
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
    private static readonly StringComparison PathComparison =
        OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
    private readonly string _internalRoot;
    private readonly string _backupDir;

    public PathPolicy(string outputDir, IEnumerable<string> writeRoots, bool allowNetwork, string backupDir)
        : this(outputDir, writeRoots, allowNetwork, backupDir, backupDir)
    {
    }

    private PathPolicy(string outputDir, IEnumerable<string> writeRoots, bool allowNetwork, string internalRoot, string backupDir)
    {
        OutputDir = ConfiguredDirectory(outputDir, "SWMCP_OUTPUT_DIR");
        _internalRoot = ConfiguredDirectory(internalRoot, "SWMCP_DATA_DIR");
        _backupDir = ConfiguredDirectory(backupDir, "SWMCP_DATA_DIR");
        WriteRoots = Array.AsReadOnly(writeRoots.Select(r => ConfiguredDirectory(r, "SWMCP_WRITE_ROOTS"))
            .Prepend(OutputDir).Distinct(PathComparer).ToArray());
        if (WriteRoots.Any(r => Contains(_internalRoot, r)))
            throw SwException.InvalidArgument("A write root cannot be inside SWMCP_DATA_DIR.");
        AllowNetwork = allowNetwork;
    }

    /// <summary>The base for relative paths.</summary>
    public string OutputDir { get; }
    public IReadOnlyList<string> WriteRoots { get; }
    /// <summary>Legacy network opt-in for reads only.</summary>
    public bool AllowNetwork { get; }
    public string DataDir => _internalRoot;

    public static PathPolicy FromOptions(SwOptions options)
    {
        string dataDir = ConfiguredDirectory(options.DataDir, "SWMCP_DATA_DIR");
        var policy = new PathPolicy(options.OutputDir, options.WriteRoots, options.AllowNetworkPaths, dataDir, Path.Combine(dataDir, "backups"));
        if (policy.WriteRoots.Any(r => Contains(r, dataDir)))
            throw SwException.InvalidArgument("Write roots and SWMCP_DATA_DIR must be separate directories.");
        CheckLocalPath(Path.Combine(dataDir, "tmp"), "SWMCP_DATA_DIR");
        CheckLocalPath(Path.Combine(dataDir, "logs"), "SWMCP_DATA_DIR");
        return policy;
    }

    /// <summary>Validates an existing input. Dedicated read roots are tracked in SEC-002.</summary>
    public string ForRead(string path, string argName = "path")
    {
        string full = NormalizeRead(path, argName);
        if (Contains(_internalRoot, full)) throw SwException.InvalidArgument($"'{argName}': access to application storage is not allowed.");
        if (!File.Exists(full))
            throw new SwException(ErrorCodes.IoError, $"File not found: '{full}'.");
        return full;
    }

    // Preserve develop's read path handling until SEC-002 changes it.
    internal string NormalizeRead(string path, string argName = "path")
    {
        if (string.IsNullOrWhiteSpace(path)) throw SwException.InvalidArgument($"'{argName}' is empty.");
        string p = path.Trim().Trim('"');
        if (p.StartsWith(@"\\?\") || p.StartsWith(@"\\.\") || p.StartsWith("//?/") || p.StartsWith("//./"))
            throw SwException.InvalidArgument($"'{argName}': device and extended-length paths are not allowed.");
        if (!AllowNetwork && (p.StartsWith(@"\\") || p.StartsWith("//")))
            throw SwException.InvalidArgument($"'{argName}': network paths are not allowed.");
        int colon = p.IndexOf(':', Path.IsPathRooted(p) && p.Length > 1 && p[1] == ':' ? 2 : 0);
        if (colon >= 0) throw SwException.InvalidArgument($"'{argName}': ':' is only allowed after the drive letter.");
        string full = Path.IsPathFullyQualified(p) ? Path.GetFullPath(p) : Path.GetFullPath(Path.Combine(OutputDir, p));
        foreach (string segment in full.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries).Skip(1))
        {
            if (ReadDeviceName.IsMatch(segment) || segment.EndsWith('.') || segment.EndsWith(' '))
                throw SwException.InvalidArgument($"'{argName}': unsafe path segment.");
        }
        if (!AllowNetwork && full.StartsWith(@"\\"))
            throw SwException.InvalidArgument($"'{argName}': network paths are not allowed.");
        return full;
    }

    /// <summary>Validates an output directory without creating it.</summary>
    public string ForDirectory(string path, string argName = "folder")
    {
        string full = Authorize(path, argName, directory: true);
        if (File.Exists(full)) throw new SwException(ErrorCodes.IoError, $"'{argName}' must name a directory.");
        return full;
    }

    /// <summary>Authorizes a file path without applying file or directory conflict rules to the final component.</summary>
    internal string ValidateWritePath(string path, string argName = "path") => Authorize(path, argName, directory: false);

    /// <summary>Validates the final file destination without creating any directory or backup.</summary>
    public string CheckWrite(string path, bool overwrite, string argName = "path")
    {
        string full = ValidateWritePath(path, argName);
        if (Directory.Exists(full)) throw new SwException(ErrorCodes.IoError, $"'{argName}' must name a file.");
        if (!overwrite && File.Exists(full)) throw ExistingFile(argName);
        return full;
    }

    /// <summary>Checks all destinations before any directory or backup is created.</summary>
    public string[] CheckBatch(IEnumerable<string> paths, bool overwrite, string? folder = null, string argName = "path")
    {
        string[] files = paths.Select(p =>
        {
            if (folder is not null && !Path.IsPathFullyQualified(p))
                throw SwException.InvalidArgument($"'{argName}': an absolute destination is required.");
            string full = CheckWrite(p, overwrite, argName);
            if (folder is not null && (!Contains(folder, full) || PathComparer.Equals(folder, full) || !PathComparer.Equals(p, full)))
                throw SwException.InvalidArgument($"'{argName}': the derived destination is not allowed in the selected folder.");
            return full;
        }).ToArray();
        var destinations = files.ToHashSet(PathComparer);
        if (destinations.Count != files.Length)
            throw SwException.InvalidArgument($"'{argName}': several outputs have the same destination.");
        foreach (string file in files)
            for (string? parent = Path.GetDirectoryName(file); parent is not null; parent = Path.GetDirectoryName(parent))
                if (destinations.Contains(parent))
                    throw SwException.InvalidArgument($"'{argName}': one output would be a directory for another output.");
        return files;
    }

    /// <summary>Prepares an authorized destination and backs up any existing file before replacement.</summary>
    public string ForWrite(string path, bool overwrite, out string? backupPath, string argName = "path")
    {
        string full = CheckWrite(path, overwrite, argName);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        backupPath = null;
        if (File.Exists(full))
        {
            if (!overwrite) throw ExistingFile(argName);
            backupPath = BackUpExisting(full);
        }
        return full;
    }

    private static SwException ExistingFile(string argName) => new(ErrorCodes.IoError, $"'{argName}' already exists.",
        "Pass overwrite=true when replacement is intended, or choose another name.");

    internal string? Publish(string staged, string destination, bool overwrite, string argName = "path")
    {
        string source = Normalize(staged, "scratch", null, directory: false);
        if (!Contains(Path.Combine(DataDir, "tmp"), source))
            throw SwException.InvalidArgument("Publishing requires a file in application scratch storage.");
        CheckLocalPath(source, "scratch");
        if (!File.Exists(source)) throw new SwException(ErrorCodes.IoError, "The staged output file is missing.");
        string full = ForWrite(destination, overwrite, out string? backup, argName);
        // An unbacked destination that appeared after preflight cannot be replaced by this move.
        try { File.Move(source, full, overwrite: backup is not null); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new SwException(ErrorCodes.IoError, "The staged file could not be published.",
                "Check the destination before retrying. Any completed backup was retained.", ex);
        }
        return backup;
    }

    /// <summary>Validates the absolute path reported by SOLIDWORKS before allowing an in-place save.</summary>
    internal string WriteExisting(string path, Action write)
    {
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path))
            throw SwException.InvalidArgument("'path': an absolute document path is required.");
        string full = CheckWrite(path, overwrite: true);
        if (!File.Exists(full)) throw new SwException(ErrorCodes.IoError, "The document's file is missing.");
        string backup = BackUpExisting(full);
        write();
        return backup;
    }

    private string BackUpExisting(string full)
    {
        try
        {
            string backup = NewBackup(Path.GetExtension(full));
            string partial = backup + ".partial";
            File.Copy(full, partial, overwrite: false);
            File.Move(partial, backup, overwrite: false);
            return backup;
        }
        catch (Exception ex) when (ex is SwException or IOException or UnauthorizedAccessException)
        {
            throw new SwException(ErrorCodes.IoError, "The existing file could not be backed up. Replacement was refused.",
                "Check application storage and whether the existing file can be read.", ex);
        }
    }

    internal string NewBackup(string extension)
    {
        string folder = Path.Combine(_backupDir, Guid.NewGuid().ToString("N"));
        string file = Normalize(Path.Combine(folder, "document" + extension), "backup", null, directory: false);
        CheckLocalPath(file, "backup");
        Directory.CreateDirectory(folder);
        return file;
    }

    internal ScratchDirectory CreateScratch()
    {
        string path = Path.Combine(DataDir, "tmp", Guid.NewGuid().ToString("N"));
        CheckLocalPath(path, "scratch");
        Directory.CreateDirectory(path);
        return new ScratchDirectory(path);
    }

    internal sealed class ScratchDirectory(string path) : IDisposable
    {
        public string Path { get; } = path;

        public void Dispose()
        {
            try { Directory.Delete(Path, recursive: true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* best effort */ }
        }
    }

    private string Authorize(string path, string argName, bool directory)
    {
        string full = Normalize(path, argName, OutputDir, directory);
        if (Contains(_internalRoot, full) ||
            !WriteRoots.Any(r => Contains(r, full) && (directory || !PathComparer.Equals(r, full))))
            throw SwException.InvalidArgument($"'{argName}': writing to this path is not allowed.",
                "Use a destination under the output folder or an administrator-configured project root.");
        CheckLocalPath(full, argName);
        return full;
    }

    private static string ConfiguredDirectory(string path, string name)
    {
        string full = Normalize(path, name, null, directory: true);
        string[] broad = [Path.GetTempPath(), Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)];
        if (PathComparer.Equals(full, Path.GetPathRoot(full)) ||
            broad.Any(p => Path.IsPathFullyQualified(p) && Contains(full, Path.TrimEndingDirectorySeparator(Path.GetFullPath(p)))))
            throw SwException.InvalidArgument($"'{name}': configure a dedicated local directory.");
        CheckLocalPath(full, name);
        if (File.Exists(full)) throw SwException.InvalidArgument($"'{name}' must name a directory.");
        return full;
    }

    private static bool Contains(string root, string path) =>
        PathComparer.Equals(root, path) || path.StartsWith(root + Path.DirectorySeparatorChar, PathComparison);

    private static string Normalize(string path, string argName, string? relativeTo, bool directory)
    {
        if (string.IsNullOrWhiteSpace(path)) throw SwException.InvalidArgument($"'{argName}' is empty.");
        string p = path.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
        if (p.StartsWith(@"\\", StringComparison.Ordinal))
            throw SwException.InvalidArgument($"'{argName}': network and device paths are not allowed.");

        bool absolute = Path.IsPathFullyQualified(p);
        if ((!absolute && (relativeTo is null || Path.IsPathRooted(p))) ||
            (!directory && (Path.EndsInDirectorySeparator(p) || Path.GetFileName(p) is "." or "..")))
            throw SwException.InvalidArgument($"'{argName}': unsupported path form.");

        int rootLength = Path.GetPathRoot(p)?.Length ?? 0;
        int colonStart = OperatingSystem.IsWindows() && absolute && rootLength == 3 && char.IsAsciiLetter(p[0]) && p[1] == ':' ? 2 : 0;
        if (p.AsSpan(colonStart).Contains(':') || p.Any(c => c < ' ' || c is '"' or '<' or '>' or '|' or '?' or '*'))
            throw SwException.InvalidArgument($"'{argName}': invalid characters in path.");

        foreach (string segment in p[rootLength..].Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries))
        {
            if (segment == ".") continue;
            if (segment.EndsWith('.') || segment.EndsWith(' ') || DeviceName.IsMatch(segment.Split('.')[0].TrimEnd(' ')))
                throw SwException.InvalidArgument($"'{argName}': unsafe path segment.");
        }

        try { return Path.TrimEndingDirectorySeparator(absolute ? Path.GetFullPath(p) : Path.GetFullPath(p, relativeTo!)); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or IOException)
        {
            throw SwException.InvalidArgument($"'{argName}': invalid path.");
        }
    }

    private static void CheckLocalPath(string path, string argName)
    {
        try
        {
            if (OperatingSystem.IsWindows() && new DriveInfo(Path.GetPathRoot(path)!).DriveType
                is not (DriveType.Fixed or DriveType.Removable or DriveType.Ram))
                throw SwException.InvalidArgument($"'{argName}': an available local drive is required.");

            for (string? part = path; part is not null; part = Path.GetDirectoryName(part))
            {
                FileAttributes attributes;
                try { attributes = File.GetAttributes(part); }
                catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { continue; }
                if ((attributes & FileAttributes.ReparsePoint) != 0)
                    throw SwException.InvalidArgument($"'{argName}': reparse points are not allowed.");
                if (part != path && (attributes & FileAttributes.Directory) == 0)
                    throw SwException.InvalidArgument($"'{argName}': a parent is not a directory.");
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            throw SwException.InvalidArgument($"'{argName}': the local destination could not be validated.");
        }
    }
}

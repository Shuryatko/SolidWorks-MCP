using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Files;
using Xunit;

namespace SolidWorksMcp.UnitTests;

public sealed class WriteRootTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"swmcp-write-roots-{Guid.NewGuid():N}");
    private string Output => Path.Combine(_root, "output");
    private string Data => Path.Combine(_root, "private");
    private string Project => Path.Combine(_root, "project");
    private SwOptions Options => new() { OutputDir = Output, DataDir = Data };
    private PathPolicy Policy => PathPolicy.FromOptions(Options);

    [Fact]
    public void Relative_paths_and_explicit_project_roots_allow_writes()
    {
        var policy = PathPolicy.FromOptions(Options with { WriteRoots = [Project] });
        string output = policy.ForWrite(@"parts\plate.step", false, out _);
        string project = policy.ForWrite(Path.Combine(Project, "plate.csv"), false, out _);
        File.WriteAllText(output, "output");
        File.WriteAllText(project, "project");
        Assert.Equal("output", File.ReadAllText(Path.Combine(Output, "parts", "plate.step")));
        Assert.Equal("project", File.ReadAllText(Path.Combine(Project, "plate.csv")));
    }

    [Fact]
    public void Windows_compares_root_case_and_respects_directory_boundaries()
    {
        var policy = Policy;
        string accepted = policy.ForWrite(Path.Combine(_root, "OUTPUT", "plate.step"), false, out _);
        File.WriteAllText(accepted, "allowed");
        Assert.True(File.Exists(Path.Combine(Output, "plate.step")));
        var ex = Assert.Throws<SwException>(() => policy.ForWrite(Path.Combine(_root, "output2", "plate.step"), true, out _));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        Assert.False(Directory.Exists(Path.Combine(_root, "output2")));
    }

    [Theory]
    [InlineData(".sldprt")]
    [InlineData(".step")]
    [InlineData(".png")]
    [InlineData(".dxf")]
    [InlineData(".sldasm")]
    public void Existing_stem_directory_leaves_the_suffixed_filename_available(string extension)
    {
        var policy = Policy;
        string directory = Path.Combine(Output, "plate");
        Directory.CreateDirectory(directory);
        string kept = Path.Combine(directory, "keep.txt");
        File.WriteAllText(kept, "original");

        string requested = policy.ValidateWritePath("plate");
        Assert.Equal(directory, requested);
        string final = policy.ForWrite(requested + extension, overwrite: false, out var backup);

        Assert.Equal(Path.Combine(Output, "plate" + extension), final);
        Assert.Null(backup);
        Assert.False(File.Exists(final));
        File.WriteAllText(final, "new output");
        Assert.Equal("original", File.ReadAllText(kept));
        Assert.Equal("new output", File.ReadAllText(final));
        Assert.False(Directory.Exists(Data));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void Only_the_final_destination_controls_file_and_directory_conflicts(bool directory, bool overwrite)
    {
        var policy = Policy;
        Directory.CreateDirectory(Output);
        string requestedPath = Path.Combine(Output, "plate");
        File.WriteAllText(requestedPath, "extensionless file");
        string final = requestedPath + ".sldprt";
        if (directory)
        {
            Directory.CreateDirectory(final);
            File.WriteAllText(Path.Combine(final, "keep.txt"), "directory contents");
        }
        else File.WriteAllText(final, "existing file");
        string[] before = Snapshot();

        string requested = policy.ValidateWritePath("plate");
        var ex = Assert.Throws<SwException>(() => policy.ForWrite(requested + ".sldprt", overwrite, out _));

        Assert.Equal(ErrorCodes.IoError, ex.Code);
        Assert.Contains(directory ? "must name a file" : "already exists", ex.Message);
        Assert.Equal(before, Snapshot());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Final_destination_is_reauthorized_even_after_input_validation(bool internalStorage)
    {
        var policy = Policy;
        string prohibited = internalStorage ? Data : Project;
        Directory.CreateDirectory(prohibited);
        string existing = Path.Combine(prohibited, "plate.sldprt");
        File.WriteAllText(existing, "keep");
        string[] before = Snapshot();

        string allowedInput = policy.ValidateWritePath("plate");
        Assert.Equal(Path.Combine(Output, "plate"), allowedInput);
        Assert.Equal(ErrorCodes.InvalidArgument,
            Assert.Throws<SwException>(() => policy.ValidateWritePath(Path.Combine(prohibited, "plate"))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument,
            Assert.Throws<SwException>(() => policy.ForWrite(existing, overwrite: true, out _)).Code);
        Assert.Equal(before, Snapshot());
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(@"..\outside\file.step")]
    [InlineData(@"parts\..\file.step")]
    [InlineData(@"C:file.step")]
    [InlineData(@"\file.step")]
    [InlineData(@"\\server\share\file.step")]
    [InlineData(@"//server/share/file.step")]
    [InlineData(@"\\?\C:\file.step")]
    [InlineData(@"//./C:/file.step")]
    [InlineData(@"file.step:hidden")]
    [InlineData(@"CON .step")]
    [InlineData(@"COM¹.step")]
    [InlineData(@"bad. \file.step")]
    [InlineData(@"bad?.step")]
    [InlineData("bad\0.step")]
    public void Unsupported_paths_do_not_create_files_or_directories(string path)
    {
        var policy = PathPolicy.FromOptions(Options with { AllowNetworkPaths = true });
        var raw = Assert.Throws<SwException>(() => policy.ValidateWritePath(path));
        Assert.Equal(ErrorCodes.InvalidArgument, raw.Code);
        var final = Assert.Throws<SwException>(() => policy.ForWrite(path, true, out _));
        Assert.Equal(ErrorCodes.InvalidArgument, final.Code);
        Assert.False(Directory.Exists(_root));
    }

    [Fact]
    public void Outside_profile_temp_and_private_paths_are_denied_without_disclosing_roots()
    {
        const string syntheticName = "swmcp-denied-SEC001.step";
        foreach (string path in new[]
        {
            Path.Combine(Project, syntheticName),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), syntheticName),
            Path.Combine(Path.GetTempPath(), syntheticName),
            Path.Combine(Data, "logs", syntheticName),
            Path.Combine(Data, "backups", syntheticName),
            Path.Combine(Data, "tmp", syntheticName),
        })
        {
            var ex = Assert.Throws<SwException>(() => Policy.ForWrite(path, true, out _));
            Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
            Assert.DoesNotContain(path, ex.ToAgentText());
            Assert.DoesNotContain(Output, ex.ToAgentText());
            Assert.DoesNotContain(Data, ex.ToAgentText());
        }
        Assert.False(Directory.Exists(_root));
    }

    [Fact]
    public void Invalid_configuration_fails_closed_before_touching_disk()
    {
        SwOptions[] invalid =
        [
            Options with { OutputDir = "" },
            Options with { OutputDir = "relative" },
            Options with { DataDir = Path.Combine(Output, "private") },
            Options with { WriteRoots = [Data] },
            Options with { WriteRoots = [Project, ""] },
            Options with { WriteRoots = [Path.GetPathRoot(Output)!] },
            Options with { WriteRoots = [Path.GetTempPath()] },
            Options with { WriteRoots = [Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)] },
            Options with { WriteRoots = [@"\\server\share\project"], AllowNetworkPaths = true },
        ];
        Assert.All(invalid, options =>
            Assert.Equal(ErrorCodes.InvalidArgument, Assert.Throws<SwException>(() => PathPolicy.FromOptions(options)).Code));
        Assert.False(Directory.Exists(_root));
    }

    [Fact]
    public void Mixed_destination_list_fails_before_preparing_the_valid_entries()
    {
        Directory.CreateDirectory(Output);
        string existing = Path.Combine(Output, "existing.sldprt");
        File.WriteAllText(existing, "keep");
        string newFile = Path.Combine(Output, "new", "file.sldprt");
        string outside = Path.Combine(Project, "denied.sldprt");
        var policy = PathPolicy.FromOptions(Options with { WriteRoots = [Project] });
        Assert.Throws<SwException>(() => policy.CheckBatch([existing, newFile, outside], true, Output));
        Assert.Throws<SwException>(() => policy.CheckBatch([existing, existing.ToUpperInvariant()], true, Output));
        Assert.Throws<SwException>(() => policy.CheckBatch(["file.sldprt"], true, Output));
        Assert.Equal("keep", File.ReadAllText(existing));
        Assert.False(Directory.Exists(Path.GetDirectoryName(newFile)));
        Assert.False(Directory.Exists(Project));
        Assert.False(Directory.Exists(Data));
    }

    [Fact]
    public void Denied_in_place_save_leaves_existing_files_and_never_calls_the_writer()
    {
        Directory.CreateDirectory(Project);
        string existing = Path.Combine(Project, "part.sldprt");
        File.WriteAllText(existing, "preserve");
        bool called = false;
        var ex = Assert.Throws<SwException>(() => Policy.WriteExisting(existing, () => called = true));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        Assert.False(called);
        Assert.Equal("preserve", File.ReadAllText(existing));
        Assert.False(Directory.Exists(Data));
        Assert.False(Directory.Exists(Output));
    }

    [Fact]
    public void Authorized_in_place_save_backs_up_before_invoking_the_writer()
    {
        Directory.CreateDirectory(Output);
        string existing = Path.Combine(Output, "part.sldprt");
        File.WriteAllText(existing, "original");
        var policy = Policy;
        string? backup = policy.WriteExisting(existing, () =>
        {
            string file = Assert.Single(Directory.EnumerateFiles(Data, "*.sldprt", SearchOption.AllDirectories));
            Assert.Equal("original", File.ReadAllText(file));
            File.WriteAllText(existing, "updated");
        });
        Assert.Equal("updated", File.ReadAllText(existing));
        Assert.Equal("original", File.ReadAllText(backup!));
        Assert.Throws<SwException>(() => policy.ForRead(backup!));
        Assert.Throws<SwException>(() => policy.ForWrite(backup!, true, out _));
    }

    [Fact]
    public void Staging_does_not_delete_or_replace_denied_targets()
    {
        var policy = Policy;
        Directory.CreateDirectory(Output);
        Directory.CreateDirectory(Project);
        string existing = Path.Combine(Output, "plate.pdf");
        string outside = Path.Combine(Project, "plate.pdf");
        File.WriteAllText(existing, "allowed original");
        File.WriteAllText(outside, "denied original");
        using var scratch = policy.CreateScratch();
        string staged = Path.Combine(scratch.Path, "plate.pdf");
        File.WriteAllText(staged, "new export");

        Assert.Equal(ErrorCodes.InvalidArgument, Assert.Throws<SwException>(() => policy.Publish(staged, outside, true)).Code);
        Assert.Equal(ErrorCodes.IoError, Assert.Throws<SwException>(() => policy.Publish(staged, existing, false)).Code);
        Assert.Equal("allowed original", File.ReadAllText(existing));
        Assert.Equal("denied original", File.ReadAllText(outside));
        Assert.Equal("new export", File.ReadAllText(staged));
        Assert.False(Directory.Exists(Path.Combine(Data, "backups")));

        var backup = policy.Publish(staged, existing, true);
        Assert.Equal("new export", File.ReadAllText(existing));
        Assert.Equal("allowed original", File.ReadAllText(backup!));
        Assert.Equal("denied original", File.ReadAllText(outside));
        Assert.False(File.Exists(staged));
    }

    [Fact]
    public void Backups_of_same_named_files_are_independent()
    {
        var policy = Policy;
        string first = policy.ForWrite(@"first\plate.step", false, out _);
        string second = policy.ForWrite(@"second\plate.step", false, out _);
        File.WriteAllText(first, "first");
        File.WriteAllText(second, "second");
        policy.ForWrite(first, true, out var backup1);
        policy.ForWrite(second, true, out var backup2);
        Assert.NotEqual(backup1, backup2);
        Assert.Equal("first", File.ReadAllText(backup1!));
        Assert.Equal("second", File.ReadAllText(backup2!));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("1", true)]
    [InlineData("true", true)]
    [InlineData("TRUE", false)]
    [InlineData("True", false)]
    [InlineData("on", false)]
    [InlineData("0", false)]
    [InlineData(" true ", false)]
    [InlineData("unknown", false)]
    public void Unc_read_opt_in_matches_develop_and_never_authorizes_writes(string? setting, bool allowed)
    {
        const string variable = "SWMCP_ALLOW_NETWORK_PATHS";
        string? previous = Environment.GetEnvironmentVariable(variable);
        SwOptions configured;
        try
        {
            Environment.SetEnvironmentVariable(variable, setting);
            configured = SwOptions.FromEnvironment();
        }
        finally { Environment.SetEnvironmentVariable(variable, previous); }

        var policy = PathPolicy.FromOptions(Options with { AllowNetworkPaths = configured.AllowNetworkPaths });
        Assert.Equal(allowed, policy.AllowNetwork);
        const string input = "//example.invalid/share/sub/../plate.sldprt";
        if (allowed)
            Assert.Equal(@"\\example.invalid\share\plate.sldprt", policy.NormalizeRead(input));
        else
            Assert.Equal(ErrorCodes.InvalidArgument, Assert.Throws<SwException>(() => policy.NormalizeRead(input)).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, Assert.Throws<SwException>(() => policy.ForWrite(input, true, out _)).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, Assert.Throws<SwException>(() => policy.ForDirectory(@"\\example.invalid\share")).Code);
        Assert.False(Directory.Exists(_root));
    }

    [Theory]
    [InlineData(@"\\example.invalid\share\part.sldprt:stream")]
    [InlineData(@"\\?\UNC\example.invalid\share\part.sldprt")]
    [InlineData(@"\\example.invalid\share\CON.txt")]
    public void Unc_read_opt_in_preserves_legacy_path_rejections(string path)
    {
        var policy = PathPolicy.FromOptions(Options with { AllowNetworkPaths = true });
        Assert.Equal(ErrorCodes.InvalidArgument, Assert.Throws<SwException>(() => policy.NormalizeRead(path)).Code);
    }

    [Fact]
    public void Replacement_backs_up_a_file_externally_replaced_after_publication()
    {
        var policy = Policy;
        using var scratch = policy.CreateScratch();
        string staged = Path.Combine(scratch.Path, "part.step");
        string output = Path.Combine(Output, "part.step");
        File.WriteAllText(staged, "first export");
        Assert.Null(policy.Publish(staged, output, overwrite: false));

        string replacement = Path.Combine(_root, "replacement.step");
        File.WriteAllText(replacement, "external replacement");
        File.Move(replacement, output, overwrite: true);
        File.WriteAllText(staged, "second export");

        string? backup = policy.Publish(staged, output, overwrite: true);
        Assert.NotNull(backup);
        Assert.Equal("external replacement", File.ReadAllText(backup));
        Assert.Equal("second export", File.ReadAllText(output));
    }

    [Fact]
    public void Backup_failure_refuses_publication_save_as_and_in_place_save()
    {
        var policy = Policy;
        Directory.CreateDirectory(Output);
        using var scratch = policy.CreateScratch();
        string staged = Path.Combine(scratch.Path, "part.sldprt");
        string output = Path.Combine(Output, "part.sldprt");
        File.WriteAllText(staged, "new");
        File.WriteAllText(output, "existing");
        File.WriteAllText(Path.Combine(Data, "backups"), "blocks backup directory creation");
        string[] before = Snapshot();

        string requested = policy.ValidateWritePath("part");
        var saveAs = Assert.Throws<SwException>(() =>
            File.WriteAllText(policy.ForWrite(requested + ".sldprt", overwrite: true, out _), "replacement"));
        Assert.Equal(ErrorCodes.IoError, saveAs.Code);
        Assert.Contains("backed up", saveAs.Message);

        var publish = Assert.Throws<SwException>(() => policy.Publish(staged, output, overwrite: true));
        Assert.Equal(ErrorCodes.IoError, publish.Code);
        Assert.Contains("backed up", publish.Message);
        bool writerCalled = false;
        var save = Assert.Throws<SwException>(() => policy.WriteExisting(output, () => writerCalled = true));
        Assert.Equal(ErrorCodes.IoError, save.Code);
        Assert.False(writerCalled);
        Assert.Equal("existing", File.ReadAllText(output));
        Assert.Equal("new", File.ReadAllText(staged));
        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public void Batch_rejects_file_and_directory_conflicts_before_preparation()
    {
        string parentOutput = Path.Combine(Output, "part.sldprt");
        string childOutput = Path.Combine(parentOutput, "nested.sldprt");
        var ex = Assert.Throws<SwException>(() => Policy.CheckBatch([childOutput, parentOutput], false, Output));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        Assert.False(Directory.Exists(_root));
    }

    private string[] Snapshot() => Directory.EnumerateFileSystemEntries(_root, "*", SearchOption.AllDirectories)
        .OrderBy(path => path, StringComparer.Ordinal)
        .Select(path => Directory.Exists(path) ? path : $"{path}|{File.GetLastWriteTimeUtc(path).Ticks}|{File.ReadAllText(path)}")
        .ToArray();

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }
}

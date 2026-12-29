using AnWaSolar.Core.Logging;
using AnWaSolar.Core.Projects;
using AnWaSolar.Core.Services;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace AnWaSolar.Core.Tests;

/// <summary>The environment variable is process-wide; these tests do not run in parallel with others.</summary>
[CollectionDefinition(nameof(EnvironmentCollection), DisableParallelization = true)]
public sealed class EnvironmentCollection;

[Collection(nameof(EnvironmentCollection))]
public sealed class UserDataLocationTests : IDisposable
{
    private static readonly string s_defaultFolder =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AnWa-Solar");

    private readonly string? _previous = Environment.GetEnvironmentVariable(UserDataLocation.OverrideVariable);
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "AnWaSolar.Tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        Environment.SetEnvironmentVariable(UserDataLocation.OverrideVariable, _previous);
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void Default_is_the_local_application_data_folder(string? value)
    {
        Environment.SetEnvironmentVariable(UserDataLocation.OverrideVariable, value);

        Assert.Equal(s_defaultFolder, new UserDataLocation().DirectoryPath);
    }

    [Fact]
    public void Environment_variable_replaces_the_folder()
    {
        Environment.SetEnvironmentVariable(UserDataLocation.OverrideVariable, Path.Combine(_folder, "x", ".."));

        Assert.Equal(_folder, new UserDataLocation().DirectoryPath.TrimEnd(Path.DirectorySeparatorChar));
    }

    [Fact]
    public void Variables_in_the_folder_are_expanded()
    {
        Environment.SetEnvironmentVariable(UserDataLocation.OverrideVariable, @"%LOCALAPPDATA%\SolarDemo");

        Assert.Equal(Path.Combine(Environment.GetEnvironmentVariable("LOCALAPPDATA")!, "SolarDemo"), new UserDataLocation().DirectoryPath);
    }

    [Theory]
    [InlineData("Demo")]
    [InlineData(@"\Demo")]
    [InlineData("D:Demo")]
    [InlineData(@"%ANWA_SOLAR_UNKNOWN%\Demo")]
    [InlineData("\"D:\\Demo\"")]
    public void A_folder_without_full_path_is_rejected(string value)
    {
        Environment.SetEnvironmentVariable(UserDataLocation.OverrideVariable, value);

        IOException error = Assert.Throws<IOException>(() => new UserDataLocation());

        Assert.Contains(UserDataLocation.OverrideVariable, error.Message, StringComparison.Ordinal);
        Assert.Contains(value, error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Open_creates_the_folder_and_leaves_no_file()
    {
        Environment.SetEnvironmentVariable(UserDataLocation.OverrideVariable, _folder);

        Assert.Equal(_folder, UserDataLocation.Open().DirectoryPath);

        Assert.True(Directory.Exists(_folder));
        Assert.Empty(Directory.EnumerateFileSystemEntries(_folder));
    }

    [Fact]
    public void Open_names_the_variable_and_the_folder_that_cannot_be_created()
    {
        // A file in the place of the parent folder fails for every user, also with administrator rights.
        Directory.CreateDirectory(_folder);
        string file = Path.Combine(_folder, "file");
        File.WriteAllText(file, string.Empty);
        string folder = Path.Combine(file, "data");
        Environment.SetEnvironmentVariable(UserDataLocation.OverrideVariable, folder);

        IOException error = Assert.Throws<IOException>(UserDataLocation.Open);

        Assert.Contains(UserDataLocation.OverrideVariable, error.Message, StringComparison.Ordinal);
        Assert.Contains(folder, error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Settings_projects_master_data_and_logs_use_the_replaced_folder()
    {
        Environment.SetEnvironmentVariable(UserDataLocation.OverrideVariable, _folder);
        var location = new UserDataLocation();

        var settings = new SettingsService(NullLogger<SettingsService>.Instance, location);
        var projects = new ProjectService(NullLogger<ProjectService>.Instance, location, settings);
        var logs = new LogFilePathProvider(new ConfigurationBuilder().Build(), location);

        Assert.Equal(Path.Combine(_folder, "settings.json"), settings.SettingsFilePath);
        Assert.Equal(Path.Combine(_folder, "Projects"), projects.DirectoryPath);
        Assert.Equal(Path.Combine(_folder, "Data"), new DataPathProvider(location).UserDirectory);
        Assert.Equal(Path.Combine(_folder, "logs"), Path.GetDirectoryName(logs.GetCurrentLogFilePath()));
    }

    [Fact]
    public void Configured_log_folder_wins()
    {
        Environment.SetEnvironmentVariable(UserDataLocation.OverrideVariable, _folder);
        string configured = Path.Combine(_folder, "other logs");
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["AnWaSolar:LogDirectory"] = configured })
            .Build();

        Assert.Equal(configured, Path.GetDirectoryName(new LogFilePathProvider(configuration, new UserDataLocation()).GetCurrentLogFilePath()));
    }
}

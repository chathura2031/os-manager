using CommandLine;

namespace OsManager.CLI.Commands;

[Verb("configure", HelpText = "Configure installed packages")]
public class ConfigureCommand
{
    [Value(0, MetaName = "package", Required = true, HelpText = "Package name to configure")]
    public string PackageName { get; set; } = string.Empty;

    [Option('p', "path", Required = false, HelpText = "Custom path for configuration file")]
    public string? CustomPath { get; set; }

    [Option('v', "verbose", Required = false, HelpText = "Enable verbose output")]
    public bool Verbose { get; set; }
}
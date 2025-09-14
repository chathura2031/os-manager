using CommandLine;

namespace OsManager.CLI.Commands;

[Verb("install", HelpText = "Install a package")]
public class InstallCommand
{
    [Value(0, MetaName = "package", Required = true, HelpText = "Package name to install")]
    public string PackageName { get; set; } = string.Empty;

    [Option('v', "verbose", Required = false, HelpText = "Enable verbose output")]
    public bool Verbose { get; set; }
}
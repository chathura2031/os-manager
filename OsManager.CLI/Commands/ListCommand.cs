using CommandLine;

namespace OsManager.CLI.Commands;

[Verb("list", HelpText = "List installed packages")]
public class ListCommand
{
    [Option('v', "verbose", Required = false, HelpText = "Enable verbose output")]
    public bool Verbose { get; set; }
}
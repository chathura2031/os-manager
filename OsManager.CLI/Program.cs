using CommandLine;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OsManager.Application.Commands;
using OsManager.Application.Queries;
using OsManager.CLI.Commands;
using OsManager.Domain.Interfaces;
using OsManager.Infrastructure.Repositories;
using OsManager.Infrastructure.Services;

namespace OsManager.CLI;

class Program
{
    static async Task<int> Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();
        
        var parser = new Parser(with =>
        {
            with.EnableDashDash = true;
            with.CaseInsensitiveEnumValues = true;
            with.HelpWriter = System.Console.Error;
        });

        var result = await parser.ParseArguments<InstallCommand, ConfigureCommand, ListCommand>(args)
            .MapResult(
                (InstallCommand opts) => HandleInstallCommand(host, opts),
                (ConfigureCommand opts) => HandleConfigureCommand(host, opts),
                (ListCommand opts) => HandleListCommand(host, opts),
                errs => Task.FromResult(1));

        return result;
    }

    private static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                // Add MediatR
                services.AddMediatR(cfg => 
                {
                    cfg.RegisterServicesFromAssembly(typeof(InstallPackageCommand).Assembly);
                });
                
                // Register domain services
                services.AddScoped<IPackageInstaller, UbuntuPackageInstaller>();
                services.AddScoped<IConfigurationService, VimConfigurationService>();
                services.AddSingleton<IPackageRepository, InMemoryPackageRepository>();
                
                // Add logging
                services.AddLogging(builder =>
                {
                    builder.AddConsole();
                    builder.SetMinimumLevel(LogLevel.Information);
                });
            });

    private static async Task<int> HandleInstallCommand(IHost host, InstallCommand command)
    {
        try
        {
            var mediator = host.Services.GetRequiredService<IMediator>();
            var logger = host.Services.GetRequiredService<ILogger<Program>>();

            if (command.Verbose)
            {
                logger.LogInformation("Installing package: {PackageName}", command.PackageName);
            }

            var result = await mediator.Send(new InstallPackageCommand(command.PackageName));

            switch (result.Result)
            {
                case Domain.Enums.InstallationResult.PackageNotFound:
                    System.Console.WriteLine($"✗ Package {command.PackageName} not found in repositories");
                    if (command.Verbose && !string.IsNullOrEmpty(result.Error))
                    {
                        System.Console.WriteLine($"Error: {result.Error}");
                    }
                    return 1;

                case Domain.Enums.InstallationResult.InsufficientPermissions:
                    System.Console.WriteLine($"✗ Insufficient permissions to install {command.PackageName}");
                    System.Console.WriteLine("Please run with sudo or as root user");
                    return 1;

                case Domain.Enums.InstallationResult.NetworkError:
                    System.Console.WriteLine($"✗ Network error while installing {command.PackageName}");
                    if (command.Verbose && !string.IsNullOrEmpty(result.Error))
                    {
                        System.Console.WriteLine($"Error: {result.Error}");
                    }
                    return 1;

                default:
                    System.Console.WriteLine($"✗ Failed to install {command.PackageName}: {result.Message}");
                    if (command.Verbose)
                    {
                        if (!string.IsNullOrEmpty(result.Output))
                            System.Console.WriteLine($"Output: {result.Output}");
                        if (!string.IsNullOrEmpty(result.Error))
                            System.Console.WriteLine($"Error: {result.Error}");
                    }
                    return 1;
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"✗ An error occurred: {ex.Message}");
            return 1;
        }
    }

    private static async Task<int> HandleConfigureCommand(IHost host, ConfigureCommand command)
    {
        try
        {
            var mediator = host.Services.GetRequiredService<IMediator>();
            var logger = host.Services.GetRequiredService<ILogger<Program>>();

            if (command.PackageName.ToLower() != "vim")
            {
                System.Console.WriteLine($"✗ Configuration not supported for package: {command.PackageName}");
                System.Console.WriteLine("Currently supported packages: vim");
                return 1;
            }

            if (command.Verbose)
            {
                logger.LogInformation("Configuring {PackageName}", command.PackageName);
            }

            var result = await mediator.Send(new GenerateVimConfigCommand(command.CustomPath));

            switch (result.Result)
            {
                case Domain.Enums.ConfigurationResult.Success:
                    System.Console.WriteLine($"✓ Successfully configured {command.PackageName}");
                    System.Console.WriteLine($"Configuration file created at: {result.FilePath}");
                    return 0;

                case Domain.Enums.ConfigurationResult.PermissionDenied:
                    System.Console.WriteLine($"✗ Permission denied while configuring {command.PackageName}");
                    System.Console.WriteLine("Please check file permissions or try a different path");
                    return 1;

                case Domain.Enums.ConfigurationResult.FileNotFound:
                    System.Console.WriteLine($"✗ Directory not found for configuration file");
                    return 1;

                default:
                    System.Console.WriteLine($"✗ Failed to configure {command.PackageName}: {result.Message}");
                    return 1;
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"✗ An error occurred: {ex.Message}");
            return 1;
        }
    }

    private static async Task<int> HandleListCommand(IHost host, ListCommand command)
    {
        try
        {
            var mediator = host.Services.GetRequiredService<IMediator>();
            var logger = host.Services.GetRequiredService<ILogger<Program>>();

            if (command.Verbose)
            {
                logger.LogInformation("Listing installed packages");
            }

            var packages = await mediator.Send(new GetInstalledPackagesQuery());
            var packageList = packages.ToList();

            if (!packageList.Any())
            {
                System.Console.WriteLine("No packages found in the local registry.");
                System.Console.WriteLine("Note: This tool maintains its own package registry.");
                return 0;
            }

            System.Console.WriteLine($"Installed packages ({packageList.Count}):");
            System.Console.WriteLine();

            foreach (var package in packageList)
            {
                System.Console.WriteLine($"  {package.Name} - {package.Version}");
                if (command.Verbose)
                {
                    System.Console.WriteLine($"    Description: {package.Description}");
                    System.Console.WriteLine($"    Installed: {package.InstallDate:yyyy-MM-dd HH:mm:ss}");
                    System.Console.WriteLine();
                }
            }

            return 0;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"✗ An error occurred: {ex.Message}");
            return 1;
        }
    }
}
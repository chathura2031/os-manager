using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Logging;
using OsManager.Domain.Enums;
using OsManager.Domain.Interfaces;
using OsManager.Domain.ValueObjects;

namespace OsManager.Infrastructure.Services;

public class UbuntuPackageInstaller : IPackageInstaller
{
    private readonly ILogger<UbuntuPackageInstaller> _logger;

    public UbuntuPackageInstaller(ILogger<UbuntuPackageInstaller> logger)
    {
        _logger = logger;
    }

    public async Task<InstallationStatus> InstallPackageAsync(string packageName, CancellationToken cancellationToken = default)
    {
        try
        {
            // First check if package is already installed
            if (await IsPackageInstalledAsync(packageName, cancellationToken))
            {
                return new InstallationStatus(
                    InstallationResult.AlreadyInstalled,
                    $"Package '{packageName}' is already installed");
            }

            // Update package lists first
            _logger.LogInformation("Updating package lists...");
            var updateResult = await ExecuteCommandAsync("apt", "update", cancellationToken);
            if (updateResult.ExitCode != 0)
            {
                _logger.LogWarning("Failed to update package lists: {Error}", updateResult.Error);
            }

            // Install the package
            _logger.LogInformation("Installing package: {PackageName}", packageName);
            var installResult = await ExecuteCommandAsync("apt", $"install -y {packageName}", cancellationToken);

            if (installResult.ExitCode == 0)
            {
                return new InstallationStatus(
                    InstallationResult.Success,
                    $"Package '{packageName}' installed successfully",
                    installResult.Output,
                    installResult.Error);
            }
            else if (installResult.Error?.Contains("Unable to locate package") == true)
            {
                return new InstallationStatus(
                    InstallationResult.PackageNotFound,
                    $"Package '{packageName}' not found in repositories",
                    installResult.Output,
                    installResult.Error);
            }
            else if (installResult.Error?.Contains("Permission denied") == true || installResult.ExitCode == 100)
            {
                return new InstallationStatus(
                    InstallationResult.InsufficientPermissions,
                    "Insufficient permissions. Please run with sudo or as root",
                    installResult.Output,
                    installResult.Error);
            }
            else
            {
                return new InstallationStatus(
                    InstallationResult.UnknownError,
                    $"Installation failed with exit code {installResult.ExitCode}",
                    installResult.Output,
                    installResult.Error);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception occurred while installing package: {PackageName}", packageName);
            return new InstallationStatus(
                InstallationResult.UnknownError,
                $"Exception occurred: {ex.Message}");
        }
    }

    public async Task<InstallationStatus> UninstallPackageAsync(string packageName, CancellationToken cancellationToken = default)
    {
        try
        {
            // Check if package is installed
            if (!await IsPackageInstalledAsync(packageName, cancellationToken))
            {
                return new InstallationStatus(
                    InstallationResult.PackageNotFound,
                    $"Package '{packageName}' is not installed");
            }

            // Uninstall the package
            _logger.LogInformation("Uninstalling package: {PackageName}", packageName);
            var result = await ExecuteCommandAsync("apt", $"remove -y {packageName}", cancellationToken);

            if (result.ExitCode == 0)
            {
                return new InstallationStatus(
                    InstallationResult.Success,
                    $"Package '{packageName}' uninstalled successfully",
                    result.Output,
                    result.Error);
            }
            else
            {
                return new InstallationStatus(
                    InstallationResult.UnknownError,
                    $"Uninstallation failed with exit code {result.ExitCode}",
                    result.Output,
                    result.Error);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception occurred while uninstalling package: {PackageName}", packageName);
            return new InstallationStatus(
                InstallationResult.UnknownError,
                $"Exception occurred: {ex.Message}");
        }
    }

    public async Task<bool> IsPackageInstalledAsync(string packageName, CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await ExecuteCommandAsync("dpkg", $"-l {packageName}", cancellationToken);
            return result.ExitCode == 0 && result.Output?.Contains("ii") == true;
        }
        catch
        {
            return false;
        }
    }

    private async Task<CommandResult> ExecuteCommandAsync(string command, string arguments, CancellationToken cancellationToken)
    {
        var processStartInfo = new ProcessStartInfo
        {
            FileName = command,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = processStartInfo };
        var outputBuilder = new StringBuilder();
        var errorBuilder = new StringBuilder();

        process.OutputDataReceived += (_, args) =>
        {
            if (args.Data != null)
                outputBuilder.AppendLine(args.Data);
        };

        process.ErrorDataReceived += (_, args) =>
        {
            if (args.Data != null)
                errorBuilder.AppendLine(args.Data);
        };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync(cancellationToken);

        return new CommandResult
        {
            ExitCode = process.ExitCode,
            Output = outputBuilder.ToString().Trim(),
            Error = errorBuilder.ToString().Trim()
        };
    }

    private class CommandResult
    {
        public int ExitCode { get; set; }
        public string? Output { get; set; }
        public string? Error { get; set; }
    }
}
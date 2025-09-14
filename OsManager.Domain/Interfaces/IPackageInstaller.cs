using OsManager.Domain.ValueObjects;

namespace OsManager.Domain.Interfaces;

public interface IPackageInstaller
{
    Task<InstallationStatus> InstallPackageAsync(string packageName, CancellationToken cancellationToken = default);
    Task<InstallationStatus> UninstallPackageAsync(string packageName, CancellationToken cancellationToken = default);
    Task<bool> IsPackageInstalledAsync(string packageName, CancellationToken cancellationToken = default);
}
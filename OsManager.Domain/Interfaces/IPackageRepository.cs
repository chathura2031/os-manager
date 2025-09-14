using OsManager.Domain.Entities;

namespace OsManager.Domain.Interfaces;

public interface IPackageRepository
{
    Task<Package?> GetPackageAsync(string packageName, CancellationToken cancellationToken = default);
    Task<IEnumerable<Package>> GetInstalledPackagesAsync(CancellationToken cancellationToken = default);
    Task UpdatePackageStatusAsync(Package package, CancellationToken cancellationToken = default);
}
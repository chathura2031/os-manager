using OsManager.Domain.Entities;
using OsManager.Domain.Interfaces;

namespace OsManager.Infrastructure.Repositories;

public class InMemoryPackageRepository : IPackageRepository
{
    private readonly Dictionary<string, Package> _packages = new();

    public Task<Package?> GetPackageAsync(string packageName, CancellationToken cancellationToken = default)
    {
        _packages.TryGetValue(packageName, out var package);
        return Task.FromResult(package);
    }

    public Task<IEnumerable<Package>> GetInstalledPackagesAsync(CancellationToken cancellationToken = default)
    {
        var installedPackages = _packages.Values.Where(p => p.IsInstalled);
        return Task.FromResult(installedPackages);
    }

    public Task UpdatePackageStatusAsync(Package package, CancellationToken cancellationToken = default)
    {
        _packages[package.Name] = package;
        return Task.CompletedTask;
    }
}
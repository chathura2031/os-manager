using OsManager.Domain.ValueObjects;

namespace OsManager.Domain.Interfaces;

public interface IConfigurationService
{
    Task<ConfigurationStatus> GenerateVimConfigurationAsync(string? customPath = null, CancellationToken cancellationToken = default);
    Task<ConfigurationStatus> ApplyConfigurationAsync(string configPath, CancellationToken cancellationToken = default);
}
using MediatR;
using Microsoft.Extensions.Logging;
using OsManager.Application.Commands;
using OsManager.Domain.Interfaces;
using OsManager.Domain.ValueObjects;

namespace OsManager.Application.Handlers;

public class InstallPackageHandler : IRequestHandler<InstallPackageCommand, InstallationStatus>
{
    private readonly IPackageInstaller _packageInstaller;
    private readonly ILogger<InstallPackageHandler> _logger;

    public InstallPackageHandler(IPackageInstaller packageInstaller, ILogger<InstallPackageHandler> logger)
    {
        _packageInstaller = packageInstaller;
        _logger = logger;
    }

    public async Task<InstallationStatus> Handle(InstallPackageCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Installing package: {PackageName}", request.PackageName);
        
        try
        {
            var result = await _packageInstaller.InstallPackageAsync(request.PackageName, cancellationToken);
            
            _logger.LogInformation("Package installation completed with result: {Result}", result.Result);
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while installing package: {PackageName}", request.PackageName);
            return new InstallationStatus(Domain.Enums.InstallationResult.UnknownError, ex.Message);
        }
    }
}
using MediatR;
using Microsoft.Extensions.Logging;
using OsManager.Application.Queries;
using OsManager.Domain.Entities;
using OsManager.Domain.Interfaces;

namespace OsManager.Application.Handlers;

public class GetInstalledPackagesHandler : IRequestHandler<GetInstalledPackagesQuery, IEnumerable<Package>>
{
    private readonly IPackageRepository _packageRepository;
    private readonly ILogger<GetInstalledPackagesHandler> _logger;

    public GetInstalledPackagesHandler(IPackageRepository packageRepository, ILogger<GetInstalledPackagesHandler> logger)
    {
        _packageRepository = packageRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<Package>> Handle(GetInstalledPackagesQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting installed packages");
        
        return await _packageRepository.GetInstalledPackagesAsync(cancellationToken);
    }
}
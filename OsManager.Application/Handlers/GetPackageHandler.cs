using MediatR;
using Microsoft.Extensions.Logging;
using OsManager.Application.Queries;
using OsManager.Domain.Entities;
using OsManager.Domain.Interfaces;

namespace OsManager.Application.Handlers;

public class GetPackageHandler : IRequestHandler<GetPackageQuery, Package?>
{
    private readonly IPackageRepository _packageRepository;
    private readonly ILogger<GetPackageHandler> _logger;

    public GetPackageHandler(IPackageRepository packageRepository, ILogger<GetPackageHandler> logger)
    {
        _packageRepository = packageRepository;
        _logger = logger;
    }

    public async Task<Package?> Handle(GetPackageQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting package information for: {PackageName}", request.PackageName);
        
        return await _packageRepository.GetPackageAsync(request.PackageName, cancellationToken);
    }
}
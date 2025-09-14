using MediatR;
using OsManager.Domain.Entities;

namespace OsManager.Application.Queries;

public record GetInstalledPackagesQuery : IRequest<IEnumerable<Package>>;
using MediatR;
using OsManager.Domain.Entities;

namespace OsManager.Application.Queries;

public record GetPackageQuery(string PackageName) : IRequest<Package?>;
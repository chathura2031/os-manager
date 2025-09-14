using MediatR;
using OsManager.Domain.ValueObjects;

namespace OsManager.Application.Commands;

public record InstallPackageCommand(string PackageName) : IRequest<InstallationStatus>;
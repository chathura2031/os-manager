using MediatR;
using OsManager.Domain.ValueObjects;

namespace OsManager.Application.Commands;

public record GenerateVimConfigCommand(string? CustomPath = null) : IRequest<ConfigurationStatus>;
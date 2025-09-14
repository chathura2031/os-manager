using OsManager.Domain.Enums;

namespace OsManager.Domain.ValueObjects;

public record InstallationStatus(
    InstallationResult Result,
    string Message,
    string? Output = null,
    string? Error = null);
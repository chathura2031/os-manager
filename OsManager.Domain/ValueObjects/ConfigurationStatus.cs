using OsManager.Domain.Enums;

namespace OsManager.Domain.ValueObjects;

public record ConfigurationStatus(
    ConfigurationResult Result,
    string Message,
    string? FilePath = null);
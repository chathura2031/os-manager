namespace OsManager.Domain.Enums;

public enum InstallationResult
{
    Success,
    AlreadyInstalled,
    PackageNotFound,
    InsufficientPermissions,
    NetworkError,
    UnknownError
}
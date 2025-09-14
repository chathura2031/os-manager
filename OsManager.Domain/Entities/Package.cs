namespace OsManager.Domain.Entities;

public class Package
{
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsInstalled { get; set; }
    public DateTime? InstallDate { get; set; }
}
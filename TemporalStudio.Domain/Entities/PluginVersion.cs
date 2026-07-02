namespace TemporalStudio.Domain.Entities;

public class PluginVersion : BaseEntity
{
    public Guid PluginId { get; set; }
    public string Version { get; set; } = string.Empty;
    public string AssemblyName { get; set; } = string.Empty;
    public string? Changelog { get; set; }
    public bool IsActive { get; set; }
    public DateTime? PublishedAt { get; set; }

    public Plugin Plugin { get; set; } = null!;
}

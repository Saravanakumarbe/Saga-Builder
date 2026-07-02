namespace TemporalStudio.Domain.Entities;

public class Plugin : BaseEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;

    public Tenant Tenant { get; set; } = null!;
    public ICollection<PluginVersion> Versions { get; set; } = new List<PluginVersion>();
}

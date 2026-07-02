namespace TemporalStudio.Domain.Entities;

public class WorkflowDefinition : BaseEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TriggerType { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;

    public Tenant Tenant { get; set; } = null!;
    public ICollection<WorkflowVersion> Versions { get; set; } = new List<WorkflowVersion>();
    public ICollection<WorkflowExecution> Executions { get; set; } = new List<WorkflowExecution>();
}

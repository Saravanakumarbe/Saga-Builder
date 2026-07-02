namespace TemporalStudio.Domain.Entities;

public class WorkflowExecution : BaseEntity
{
    public Guid TenantId { get; set; }
    public Guid WorkflowDefinitionId { get; set; }
    public Guid? WorkflowVersionId { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public string? ErrorMessage { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public string? ContextJson { get; set; }

    public Tenant Tenant { get; set; } = null!;
    public WorkflowDefinition WorkflowDefinition { get; set; } = null!;
    public WorkflowVersion? WorkflowVersion { get; set; }
    public ICollection<WorkflowExecutionStep> Steps { get; set; } = new List<WorkflowExecutionStep>();
    public ICollection<ExecutionLog> Logs { get; set; } = new List<ExecutionLog>();
    public ICollection<ExecutionEvent> Events { get; set; } = new List<ExecutionEvent>();
}

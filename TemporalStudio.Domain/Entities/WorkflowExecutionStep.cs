namespace TemporalStudio.Domain.Entities;

public class WorkflowExecutionStep : BaseEntity
{
    public Guid WorkflowExecutionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string StepType { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public string? InputJson { get; set; }
    public string? OutputJson { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    public WorkflowExecution WorkflowExecution { get; set; } = null!;
}

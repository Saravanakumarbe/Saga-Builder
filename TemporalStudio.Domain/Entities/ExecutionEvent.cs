namespace TemporalStudio.Domain.Entities;

public class ExecutionEvent : BaseEntity
{
    public Guid WorkflowExecutionId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? PayloadJson { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

    public WorkflowExecution WorkflowExecution { get; set; } = null!;
}

namespace TemporalStudio.Domain.Entities;

public class ExecutionLog : BaseEntity
{
    public Guid WorkflowExecutionId { get; set; }
    public string Level { get; set; } = "Information";
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? ContextJson { get; set; }

    public WorkflowExecution WorkflowExecution { get; set; } = null!;
}

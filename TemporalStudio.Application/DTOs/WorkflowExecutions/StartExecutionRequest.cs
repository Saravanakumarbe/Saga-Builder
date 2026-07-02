namespace TemporalStudio.Application.DTOs.WorkflowExecutions;

public class StartExecutionRequest
{
    public Guid TenantId { get; set; }
    public Guid WorkflowDefinitionId { get; set; }
    public Guid? WorkflowVersionId { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public string? ContextJson { get; set; }
}

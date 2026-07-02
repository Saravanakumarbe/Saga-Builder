namespace TemporalStudio.Application.DTOs.WorkflowDefinitions;

public class UpdateWorkflowDefinitionRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TriggerType { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
}

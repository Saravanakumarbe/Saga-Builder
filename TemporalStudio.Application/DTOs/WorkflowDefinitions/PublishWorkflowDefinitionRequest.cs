namespace TemporalStudio.Application.DTOs.WorkflowDefinitions;

public class PublishWorkflowDefinitionRequest
{
    public int VersionNumber { get; set; } = 1;
    public string DefinitionJson { get; set; } = string.Empty;
}

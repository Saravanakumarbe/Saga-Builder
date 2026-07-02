namespace TemporalStudio.Domain.Entities;

public class WorkflowVersion : BaseEntity
{
    public Guid WorkflowDefinitionId { get; set; }
    public int VersionNumber { get; set; }
    public string DefinitionJson { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }

    public WorkflowDefinition WorkflowDefinition { get; set; } = null!;
    public ICollection<WorkflowExecution> Executions { get; set; } = new List<WorkflowExecution>();
    public ICollection<WorkflowVariable> Variables { get; set; } = new List<WorkflowVariable>();
}

namespace TemporalStudio.Domain.Entities;

public class WorkflowVariable : BaseEntity
{
    public Guid WorkflowVersionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public string? DefaultValueJson { get; set; }
    public bool IsRequired { get; set; }

    public WorkflowVersion WorkflowVersion { get; set; } = null!;
}

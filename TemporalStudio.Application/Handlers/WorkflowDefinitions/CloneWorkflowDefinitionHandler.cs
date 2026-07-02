using MediatR;
using TemporalStudio.Application.Commands.WorkflowDefinitions;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;
using TemporalStudio.Domain.Entities;
using TemporalStudio.Infrastructure.Persistence;

namespace TemporalStudio.Application.Handlers.WorkflowDefinitions;

public class CloneWorkflowDefinitionHandler : IRequestHandler<CloneWorkflowDefinitionCommand, WorkflowDefinitionDto?>
{
    private readonly ApplicationDbContext _dbContext;

    public CloneWorkflowDefinitionHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<WorkflowDefinitionDto?> Handle(CloneWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        var source = await _dbContext.WorkflowDefinitions.FindAsync(new object?[] { request.Id }, cancellationToken);
        if (source is null) return null;

        var clone = new WorkflowDefinition
        {
            TenantId = source.TenantId,
            Name = $"{source.Name} (Copy)",
            Description = source.Description,
            TriggerType = source.TriggerType,
            IsEnabled = source.IsEnabled
        };

        _dbContext.WorkflowDefinitions.Add(clone);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new WorkflowDefinitionDto
        {
            Id = clone.Id,
            TenantId = clone.TenantId,
            Name = clone.Name,
            Description = clone.Description,
            TriggerType = clone.TriggerType,
            IsEnabled = clone.IsEnabled,
            CreatedAt = clone.CreatedAt,
            UpdatedAt = clone.UpdatedAt
        };
    }
}

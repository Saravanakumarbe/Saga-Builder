using MediatR;
using TemporalStudio.Application.Commands.WorkflowDefinitions;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;
using TemporalStudio.Infrastructure.Persistence;

namespace TemporalStudio.Application.Handlers.WorkflowDefinitions;

public class UpdateWorkflowDefinitionHandler : IRequestHandler<UpdateWorkflowDefinitionCommand, WorkflowDefinitionDto?>
{
    private readonly ApplicationDbContext _dbContext;

    public UpdateWorkflowDefinitionHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<WorkflowDefinitionDto?> Handle(UpdateWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.WorkflowDefinitions.FindAsync(new object?[] { request.Id }, cancellationToken);
        if (entity is null) return null;

        entity.Name = request.Request.Name;
        entity.Description = request.Request.Description;
        entity.TriggerType = request.Request.TriggerType;
        entity.IsEnabled = request.Request.IsEnabled;
        entity.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new WorkflowDefinitionDto
        {
            Id = entity.Id,
            TenantId = entity.TenantId,
            Name = entity.Name,
            Description = entity.Description,
            TriggerType = entity.TriggerType,
            IsEnabled = entity.IsEnabled,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }
}

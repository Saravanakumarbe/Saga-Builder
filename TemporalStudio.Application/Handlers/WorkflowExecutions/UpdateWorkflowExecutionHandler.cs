using MediatR;
using TemporalStudio.Application.Commands.WorkflowExecutions;
using TemporalStudio.Application.DTOs.WorkflowExecutions;
using TemporalStudio.Infrastructure.Persistence;

namespace TemporalStudio.Application.Handlers.WorkflowExecutions;

public class UpdateWorkflowExecutionHandler : IRequestHandler<UpdateWorkflowExecutionCommand, WorkflowExecutionDto?>
{
    private readonly ApplicationDbContext _dbContext;

    public UpdateWorkflowExecutionHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<WorkflowExecutionDto?> Handle(UpdateWorkflowExecutionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.WorkflowExecutions.FindAsync(new object?[] { request.Id }, cancellationToken);
        if (entity is null) return null;

        entity.Status = request.Status;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.CompletedAt = request.Status is "Completed" or "Canceled" or "Terminated" ? DateTime.UtcNow : null;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new WorkflowExecutionDto
        {
            Id = entity.Id,
            TenantId = entity.TenantId,
            WorkflowDefinitionId = entity.WorkflowDefinitionId,
            WorkflowVersionId = entity.WorkflowVersionId,
            CorrelationId = entity.CorrelationId,
            Status = entity.Status,
            ErrorMessage = entity.ErrorMessage,
            StartedAt = entity.StartedAt,
            CompletedAt = entity.CompletedAt,
            ContextJson = entity.ContextJson
        };
    }
}

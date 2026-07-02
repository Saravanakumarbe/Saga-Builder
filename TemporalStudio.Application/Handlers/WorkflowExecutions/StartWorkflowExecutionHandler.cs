using MediatR;
using TemporalStudio.Application.Commands.WorkflowExecutions;
using TemporalStudio.Application.DTOs.WorkflowExecutions;
using TemporalStudio.Domain.Entities;
using TemporalStudio.Infrastructure.Persistence;

namespace TemporalStudio.Application.Handlers.WorkflowExecutions;

public class StartWorkflowExecutionHandler : IRequestHandler<StartWorkflowExecutionCommand, WorkflowExecutionDto>
{
    private readonly ApplicationDbContext _dbContext;

    public StartWorkflowExecutionHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<WorkflowExecutionDto> Handle(StartWorkflowExecutionCommand request, CancellationToken cancellationToken)
    {
        var entity = new WorkflowExecution
        {
            TenantId = request.Request.TenantId,
            WorkflowDefinitionId = request.Request.WorkflowDefinitionId,
            WorkflowVersionId = request.Request.WorkflowVersionId,
            CorrelationId = request.Request.CorrelationId,
            Status = "Started",
            ContextJson = request.Request.ContextJson
        };

        _dbContext.WorkflowExecutions.Add(entity);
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

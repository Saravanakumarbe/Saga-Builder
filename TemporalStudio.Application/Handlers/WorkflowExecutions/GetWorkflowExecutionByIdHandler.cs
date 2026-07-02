using MediatR;
using Microsoft.EntityFrameworkCore;
using TemporalStudio.Application.DTOs.WorkflowExecutions;
using TemporalStudio.Application.Queries.WorkflowExecutions;
using TemporalStudio.Infrastructure.Persistence;

namespace TemporalStudio.Application.Handlers.WorkflowExecutions;

public class GetWorkflowExecutionByIdHandler : IRequestHandler<GetWorkflowExecutionByIdQuery, WorkflowExecutionDto?>
{
    private readonly ApplicationDbContext _dbContext;

    public GetWorkflowExecutionByIdHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<WorkflowExecutionDto?> Handle(GetWorkflowExecutionByIdQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.WorkflowExecutions.AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new WorkflowExecutionDto
            {
                Id = x.Id,
                TenantId = x.TenantId,
                WorkflowDefinitionId = x.WorkflowDefinitionId,
                WorkflowVersionId = x.WorkflowVersionId,
                CorrelationId = x.CorrelationId,
                Status = x.Status,
                ErrorMessage = x.ErrorMessage,
                StartedAt = x.StartedAt,
                CompletedAt = x.CompletedAt,
                ContextJson = x.ContextJson
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}

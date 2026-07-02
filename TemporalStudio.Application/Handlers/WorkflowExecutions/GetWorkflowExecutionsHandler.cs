using MediatR;
using Microsoft.EntityFrameworkCore;
using TemporalStudio.Application.DTOs.WorkflowExecutions;
using TemporalStudio.Application.Queries.WorkflowExecutions;
using TemporalStudio.Infrastructure.Persistence;

namespace TemporalStudio.Application.Handlers.WorkflowExecutions;

public class GetWorkflowExecutionsHandler : IRequestHandler<GetWorkflowExecutionsQuery, IReadOnlyList<WorkflowExecutionDto>>
{
    private readonly ApplicationDbContext _dbContext;

    public GetWorkflowExecutionsHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<WorkflowExecutionDto>> Handle(GetWorkflowExecutionsQuery request, CancellationToken cancellationToken)
    {
        var query = _dbContext.WorkflowExecutions.AsNoTracking().AsQueryable();

        if (request.WorkflowDefinitionId.HasValue)
        {
            query = query.Where(x => x.WorkflowDefinitionId == request.WorkflowDefinitionId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(x => x.Status == request.Status);
        }

        return await query
            .OrderByDescending(x => x.StartedAt)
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
            .ToListAsync(cancellationToken);
    }
}

using MediatR;
using Microsoft.EntityFrameworkCore;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;
using TemporalStudio.Application.Queries.WorkflowDefinitions;
using TemporalStudio.Infrastructure.Persistence;

namespace TemporalStudio.Application.Handlers.WorkflowDefinitions;

public class GetWorkflowDefinitionsHandler : IRequestHandler<GetWorkflowDefinitionsQuery, IReadOnlyList<WorkflowDefinitionDto>>
{
    private readonly ApplicationDbContext _dbContext;

    public GetWorkflowDefinitionsHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<WorkflowDefinitionDto>> Handle(GetWorkflowDefinitionsQuery request, CancellationToken cancellationToken)
    {
        var query = _dbContext.WorkflowDefinitions.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(x => x.Name.Contains(request.Search) || (x.Description != null && x.Description.Contains(request.Search)));
        }

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new WorkflowDefinitionDto
            {
                Id = x.Id,
                TenantId = x.TenantId,
                Name = x.Name,
                Description = x.Description,
                TriggerType = x.TriggerType,
                IsEnabled = x.IsEnabled,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync(cancellationToken);
    }
}

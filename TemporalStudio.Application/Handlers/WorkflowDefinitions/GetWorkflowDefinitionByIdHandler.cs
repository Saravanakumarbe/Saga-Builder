using MediatR;
using Microsoft.EntityFrameworkCore;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;
using TemporalStudio.Application.Queries.WorkflowDefinitions;
using TemporalStudio.Infrastructure.Persistence;

namespace TemporalStudio.Application.Handlers.WorkflowDefinitions;

public class GetWorkflowDefinitionByIdHandler : IRequestHandler<GetWorkflowDefinitionByIdQuery, WorkflowDefinitionDto?>
{
    private readonly ApplicationDbContext _dbContext;

    public GetWorkflowDefinitionByIdHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<WorkflowDefinitionDto?> Handle(GetWorkflowDefinitionByIdQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.WorkflowDefinitions.AsNoTracking()
            .Where(x => x.Id == request.Id)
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
            .FirstOrDefaultAsync(cancellationToken);
    }
}

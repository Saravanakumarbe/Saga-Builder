using MediatR;
using Microsoft.EntityFrameworkCore;
using TemporalStudio.Application.Commands.WorkflowDefinitions;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;
using TemporalStudio.Domain.Entities;
using TemporalStudio.Infrastructure.Persistence;

namespace TemporalStudio.Application.Handlers.WorkflowDefinitions;

public class CreateWorkflowDefinitionHandler : IRequestHandler<CreateWorkflowDefinitionCommand, WorkflowDefinitionDto>
{
    private readonly ApplicationDbContext _dbContext;

    public CreateWorkflowDefinitionHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<WorkflowDefinitionDto> Handle(CreateWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        var entity = new WorkflowDefinition
        {
            TenantId = request.Request.TenantId,
            Name = request.Request.Name,
            Description = request.Request.Description,
            TriggerType = request.Request.TriggerType,
            IsEnabled = request.Request.IsEnabled
        };

        _dbContext.WorkflowDefinitions.Add(entity);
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

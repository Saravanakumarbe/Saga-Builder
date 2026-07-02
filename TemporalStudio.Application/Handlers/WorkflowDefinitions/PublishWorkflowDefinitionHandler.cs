using MediatR;
using TemporalStudio.Application.Commands.WorkflowDefinitions;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;
using TemporalStudio.Domain.Entities;
using TemporalStudio.Infrastructure.Persistence;

namespace TemporalStudio.Application.Handlers.WorkflowDefinitions;

public class PublishWorkflowDefinitionHandler : IRequestHandler<PublishWorkflowDefinitionCommand, WorkflowDefinitionDto?>
{
    private readonly ApplicationDbContext _dbContext;

    public PublishWorkflowDefinitionHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<WorkflowDefinitionDto?> Handle(PublishWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        var definition = await _dbContext.WorkflowDefinitions.FindAsync(new object?[] { request.Id }, cancellationToken);
        if (definition is null) return null;

        var version = new WorkflowVersion
        {
            WorkflowDefinitionId = definition.Id,
            VersionNumber = request.Request.VersionNumber,
            DefinitionJson = request.Request.DefinitionJson,
            IsPublished = true,
            PublishedAt = DateTime.UtcNow
        };

        _dbContext.WorkflowVersions.Add(version);
        definition.UpdatedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new WorkflowDefinitionDto
        {
            Id = definition.Id,
            TenantId = definition.TenantId,
            Name = definition.Name,
            Description = definition.Description,
            TriggerType = definition.TriggerType,
            IsEnabled = definition.IsEnabled,
            CreatedAt = definition.CreatedAt,
            UpdatedAt = definition.UpdatedAt
        };
    }
}

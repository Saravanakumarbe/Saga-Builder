using MediatR;
using TemporalStudio.Application.Commands.WorkflowDefinitions;
using TemporalStudio.Infrastructure.Persistence;

namespace TemporalStudio.Application.Handlers.WorkflowDefinitions;

public class DeleteWorkflowDefinitionHandler : IRequestHandler<DeleteWorkflowDefinitionCommand, bool>
{
    private readonly ApplicationDbContext _dbContext;

    public DeleteWorkflowDefinitionHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> Handle(DeleteWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.WorkflowDefinitions.FindAsync(new object?[] { request.Id }, cancellationToken);
        if (entity is null) return false;

        _dbContext.WorkflowDefinitions.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}

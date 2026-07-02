using MediatR;

namespace TemporalStudio.Application.Commands.WorkflowDefinitions;

public record DeleteWorkflowDefinitionCommand(Guid Id) : IRequest<bool>;

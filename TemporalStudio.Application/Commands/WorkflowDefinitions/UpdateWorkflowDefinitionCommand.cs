using MediatR;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;

namespace TemporalStudio.Application.Commands.WorkflowDefinitions;

public record UpdateWorkflowDefinitionCommand(Guid Id, UpdateWorkflowDefinitionRequest Request) : IRequest<WorkflowDefinitionDto?>;

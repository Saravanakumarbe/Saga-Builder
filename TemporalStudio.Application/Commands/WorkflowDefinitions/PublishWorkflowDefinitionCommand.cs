using MediatR;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;

namespace TemporalStudio.Application.Commands.WorkflowDefinitions;

public record PublishWorkflowDefinitionCommand(Guid Id, PublishWorkflowDefinitionRequest Request) : IRequest<WorkflowDefinitionDto?>;

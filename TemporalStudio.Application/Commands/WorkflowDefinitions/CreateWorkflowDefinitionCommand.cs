using MediatR;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;

namespace TemporalStudio.Application.Commands.WorkflowDefinitions;

public record CreateWorkflowDefinitionCommand(CreateWorkflowDefinitionRequest Request) : IRequest<WorkflowDefinitionDto>;

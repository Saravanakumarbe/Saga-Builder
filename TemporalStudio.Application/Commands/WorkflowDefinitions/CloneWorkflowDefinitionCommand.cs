using MediatR;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;

namespace TemporalStudio.Application.Commands.WorkflowDefinitions;

public record CloneWorkflowDefinitionCommand(Guid Id) : IRequest<WorkflowDefinitionDto?>;

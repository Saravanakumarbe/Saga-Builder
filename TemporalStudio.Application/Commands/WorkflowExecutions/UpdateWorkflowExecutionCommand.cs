using MediatR;
using TemporalStudio.Application.DTOs.WorkflowExecutions;

namespace TemporalStudio.Application.Commands.WorkflowExecutions;

public record UpdateWorkflowExecutionCommand(Guid Id, string Status) : IRequest<WorkflowExecutionDto?>;

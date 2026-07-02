using MediatR;
using TemporalStudio.Application.DTOs.WorkflowExecutions;

namespace TemporalStudio.Application.Commands.WorkflowExecutions;

public record StartWorkflowExecutionCommand(StartExecutionRequest Request) : IRequest<WorkflowExecutionDto>;

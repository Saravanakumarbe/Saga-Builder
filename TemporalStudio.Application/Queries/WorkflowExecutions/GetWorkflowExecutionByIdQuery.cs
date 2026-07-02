using MediatR;
using TemporalStudio.Application.DTOs.WorkflowExecutions;

namespace TemporalStudio.Application.Queries.WorkflowExecutions;

public record GetWorkflowExecutionByIdQuery(Guid Id) : IRequest<WorkflowExecutionDto?>;

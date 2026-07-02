using MediatR;
using TemporalStudio.Application.DTOs.WorkflowExecutions;

namespace TemporalStudio.Application.Queries.WorkflowExecutions;

public record GetWorkflowExecutionsQuery(Guid? WorkflowDefinitionId, string? Status) : IRequest<IReadOnlyList<WorkflowExecutionDto>>;

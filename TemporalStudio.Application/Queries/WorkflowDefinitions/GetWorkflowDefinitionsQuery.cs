using MediatR;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;

namespace TemporalStudio.Application.Queries.WorkflowDefinitions;

public record GetWorkflowDefinitionsQuery(string? Search) : IRequest<IReadOnlyList<WorkflowDefinitionDto>>;

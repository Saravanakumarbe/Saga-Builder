using MediatR;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;

namespace TemporalStudio.Application.Queries.WorkflowDefinitions;

public record GetWorkflowDefinitionByIdQuery(Guid Id) : IRequest<WorkflowDefinitionDto?>;

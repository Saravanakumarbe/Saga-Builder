using MediatR;
using Microsoft.AspNetCore.Mvc;
using TemporalStudio.Application.Commands.WorkflowExecutions;
using TemporalStudio.Application.DTOs.WorkflowExecutions;
using TemporalStudio.Application.Queries.WorkflowExecutions;

namespace TemporalStudio.Api.Controllers;

[ApiController]
[Route("api/workflow-executions")]
public class WorkflowExecutionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public WorkflowExecutionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WorkflowExecutionDto>>> Get([FromQuery] Guid? workflowDefinitionId, [FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWorkflowExecutionsQuery(workflowDefinitionId, status), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WorkflowExecutionDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWorkflowExecutionByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("start")]
    public async Task<ActionResult<WorkflowExecutionDto>> Start([FromBody] StartExecutionRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new StartWorkflowExecutionCommand(request), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<WorkflowExecutionDto>> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UpdateWorkflowExecutionCommand(id, "Canceled"), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{id:guid}/terminate")]
    public async Task<ActionResult<WorkflowExecutionDto>> Terminate(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UpdateWorkflowExecutionCommand(id, "Terminated"), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{id:guid}/suspend")]
    public async Task<ActionResult<WorkflowExecutionDto>> Suspend(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UpdateWorkflowExecutionCommand(id, "Suspended"), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{id:guid}/resume")]
    public async Task<ActionResult<WorkflowExecutionDto>> Resume(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UpdateWorkflowExecutionCommand(id, "Started"), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{id:guid}/history")]
    public async Task<ActionResult<object>> History(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWorkflowExecutionByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(new { execution = result, history = new[] { result.Status } });
    }
}

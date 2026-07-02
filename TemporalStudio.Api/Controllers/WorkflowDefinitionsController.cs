using MediatR;
using Microsoft.AspNetCore.Mvc;
using TemporalStudio.Application.Commands.WorkflowDefinitions;
using TemporalStudio.Application.DTOs.WorkflowDefinitions;
using TemporalStudio.Application.Queries.WorkflowDefinitions;

namespace TemporalStudio.Api.Controllers;

[ApiController]
[Route("api/workflow-definitions")]
public class WorkflowDefinitionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public WorkflowDefinitionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WorkflowDefinitionDto>>> Get([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWorkflowDefinitionsQuery(search), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WorkflowDefinitionDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWorkflowDefinitionByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<WorkflowDefinitionDto>> Create([FromBody] CreateWorkflowDefinitionRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreateWorkflowDefinitionCommand(request), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<WorkflowDefinitionDto>> Update(Guid id, [FromBody] UpdateWorkflowDefinitionRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UpdateWorkflowDefinitionCommand(id, request), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{id:guid}/publish")]
    public async Task<ActionResult<WorkflowDefinitionDto>> Publish(Guid id, [FromBody] PublishWorkflowDefinitionRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new PublishWorkflowDefinitionCommand(id, request), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{id:guid}/clone")]
    public async Task<ActionResult<WorkflowDefinitionDto>> Clone(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CloneWorkflowDefinitionCommand(id), cancellationToken);
        return result is null ? NotFound() : CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(new DeleteWorkflowDefinitionCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

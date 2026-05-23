using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Common.Models;
using ProjectManagement.Application.Features.Tasks.Commands;
using ProjectManagement.Application.Features.Tasks.DTOs;
using ProjectManagement.Application.Features.Tasks.Queries;

namespace ProjectManagement.API.Controllers;

[ApiController]
[Authorize]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator) => _mediator = mediator;

    /// <summary>Get all tasks for a project.</summary>
    [HttpGet("api/v1/projects/{projectId:guid}/tasks")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByProject(Guid projectId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetTasksByProjectQuery(projectId), ct);
        return Ok(ApiResponse<IEnumerable<TaskDto>>.Ok(result));
    }

    /// <summary>Create a task in a project.</summary>
    [HttpPost("api/v1/projects/{projectId:guid}/tasks")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(Guid projectId, [FromBody] CreateTaskDto dto, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new CreateTaskCommand(projectId, dto.Title, dto.Description, dto.Priority, dto.DueDate), ct);
        return CreatedAtAction(nameof(GetByProject), new { projectId }, ApiResponse<TaskDto>.Ok(result, "Task created."));
    }

    /// <summary>Update a task's full details.</summary>
    [HttpPut("api/v1/tasks/{taskId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid taskId, [FromBody] UpdateTaskDto dto, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new UpdateTaskCommand(taskId, dto.Title, dto.Description, dto.Status, dto.Priority, dto.DueDate), ct);
        return Ok(ApiResponse<TaskDto>.Ok(result, "Task updated."));
    }

    /// <summary>Update only the status of a task.</summary>
    [HttpPatch("api/v1/tasks/{taskId:guid}/status")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(Guid taskId, [FromBody] UpdateTaskStatusDto dto, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdateTaskStatusCommand(taskId, dto.Status), ct);
        return Ok(ApiResponse<TaskDto>.Ok(result, "Task status updated."));
    }

    /// <summary>Delete a task.</summary>
    [HttpDelete("api/v1/tasks/{taskId:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid taskId, CancellationToken ct)
    {
        await _mediator.Send(new DeleteTaskCommand(taskId), ct);
        return Ok(ApiResponse.Ok("Task deleted."));
    }
}

using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Dtos;
using TaskTracker.Api.Services;

namespace TaskTracker.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskItemService _taskItemService;
    private readonly ICommentService _commentService;

    public TasksController(ITaskItemService taskItemService, ICommentService commentService)
    {
        _taskItemService = taskItemService;
        _commentService = commentService;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskItemDto>> GetById(int id)
    {
        return Ok(await _taskItemService.GetByIdAsync(id));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TaskItemUpdateDto dto)
    {
        await _taskItemService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _taskItemService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id:int}/comments")]
    public async Task<ActionResult<List<CommentDto>>> GetComments(int id)
    {
        return Ok(await _commentService.GetByTaskItemIdAsync(id));
    }

    [HttpPost("{id:int}/comments")]
    public async Task<ActionResult<CommentDto>> AddComment(int id, CommentCreateDto dto)
    {
        var created = await _commentService.CreateAsync(id, dto);
        return CreatedAtAction(nameof(GetComments), new { id }, created);
    }
}

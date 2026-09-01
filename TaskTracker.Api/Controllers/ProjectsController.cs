using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Dtos;
using TaskTracker.Api.Models;
using TaskTracker.Api.Services;

namespace TaskTracker.Api.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly ITaskItemService _taskItemService;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(IProjectService projectService, ITaskItemService taskItemService, ILogger<ProjectsController> logger)
    {
        _projectService = projectService;
        _taskItemService = taskItemService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetAll()
    {
        _logger.LogInformation("Listing all projects");
        return Ok(await _projectService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectDto>> GetById(int id)
    {
        return Ok(await _projectService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create(ProjectCreateDto dto)
    {
        var created = await _projectService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProjectUpdateDto dto)
    {
        await _projectService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _projectService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{projectId:int}/tasks")]
    public async Task<ActionResult<List<TaskItemDto>>> GetTasks(int projectId, [FromQuery] TaskItemStatus? status)
    {
        return Ok(await _taskItemService.GetByProjectIdAsync(projectId, status));
    }

    [HttpPost("{projectId:int}/tasks")]
    public async Task<ActionResult<TaskItemDto>> CreateTask(int projectId, TaskItemCreateDto dto)
    {
        var created = await _taskItemService.CreateAsync(projectId, dto);
        return CreatedAtAction("GetById", "Tasks", new { id = created.Id }, created);
    }
}

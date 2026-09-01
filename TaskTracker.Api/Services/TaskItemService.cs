using TaskTracker.Api.Dtos;
using TaskTracker.Api.Exceptions;
using TaskTracker.Api.Models;
using TaskTracker.Api.Repositories;

namespace TaskTracker.Api.Services;

public class TaskItemService : ITaskItemService
{
    private readonly ITaskItemRepository _repository;
    private readonly ILogger<TaskItemService> _logger;

    public TaskItemService(ITaskItemRepository repository, ILogger<TaskItemService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<TaskItemDto>> GetByProjectIdAsync(int projectId, TaskItemStatus? status)
    {
        if (!await _repository.ProjectExistsAsync(projectId))
        {
            throw new NotFoundException($"Project {projectId} not found");
        }

        var tasks = await _repository.GetByProjectIdAsync(projectId, status);
        return tasks.Select(ToDto).ToList();
    }

    public async Task<TaskItemDto> GetByIdAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Task {id} not found");
        return ToDto(task);
    }

    public async Task<TaskItemDto> CreateAsync(int projectId, TaskItemCreateDto dto)
    {
        if (!await _repository.ProjectExistsAsync(projectId))
        {
            throw new NotFoundException($"Project {projectId} not found");
        }

        var task = new TaskItem
        {
            ProjectId = projectId,
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            Status = TaskItemStatus.Todo.ToString()
        };

        var created = await _repository.AddAsync(task);
        _logger.LogInformation("Created task {TaskId} in project {ProjectId}", created.Id, projectId);
        return ToDto(created);
    }

    public async Task UpdateAsync(int id, TaskItemUpdateDto dto)
    {
        var task = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Task {id} not found");

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.Status = dto.Status.ToString();
        task.DueDate = dto.DueDate;

        await _repository.UpdateAsync(task);
        _logger.LogInformation("Updated task {TaskId}", id);
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Task {id} not found");

        await _repository.DeleteAsync(task);
        _logger.LogInformation("Deleted task {TaskId}", id);
    }

    private static TaskItemDto ToDto(TaskItem task) =>
        new(task.Id, task.Title, task.Description, Enum.Parse<TaskItemStatus>(task.Status), task.DueDate, task.ProjectId);
}

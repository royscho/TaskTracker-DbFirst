using TaskTracker.Api.Models;

namespace TaskTracker.Api.Repositories;

public interface ITaskItemRepository
{
    Task<List<TaskItem>> GetByProjectIdAsync(int projectId, TaskItemStatus? status);
    Task<TaskItem?> GetByIdAsync(int id);
    Task<bool> ProjectExistsAsync(int projectId);
    Task<TaskItem> AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(TaskItem task);
}

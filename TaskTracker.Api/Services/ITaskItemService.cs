using TaskTracker.Api.Dtos;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Services;

public interface ITaskItemService
{
    Task<List<TaskItemDto>> GetByProjectIdAsync(int projectId, TaskItemStatus? status);
    Task<TaskItemDto> GetByIdAsync(int id);
    Task<TaskItemDto> CreateAsync(int projectId, TaskItemCreateDto dto);
    Task UpdateAsync(int id, TaskItemUpdateDto dto);
    Task DeleteAsync(int id);
}

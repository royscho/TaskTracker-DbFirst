using TaskTracker.Api.Dtos;

namespace TaskTracker.Api.Services;

public interface IProjectService
{
    Task<List<ProjectDto>> GetAllAsync();
    Task<ProjectDto> GetByIdAsync(int id);
    Task<ProjectDto> CreateAsync(ProjectCreateDto dto);
    Task UpdateAsync(int id, ProjectUpdateDto dto);
    Task DeleteAsync(int id);
}

using TaskTracker.Api.Dtos;
using TaskTracker.Api.Exceptions;
using TaskTracker.Api.Models;
using TaskTracker.Api.Repositories;

namespace TaskTracker.Api.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _repository;
    private readonly ILogger<ProjectService> _logger;

    public ProjectService(IProjectRepository repository, ILogger<ProjectService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<ProjectDto>> GetAllAsync()
    {
        var projects = await _repository.GetAllAsync();
        return projects.Select(ToDto).ToList();
    }

    public async Task<ProjectDto> GetByIdAsync(int id)
    {
        var project = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Project {id} not found");
        return ToDto(project);
    }

    public async Task<ProjectDto> CreateAsync(ProjectCreateDto dto)
    {
        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(project);
        _logger.LogInformation("Created project {ProjectId}", created.Id);
        return ToDto(created);
    }

    public async Task UpdateAsync(int id, ProjectUpdateDto dto)
    {
        var project = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Project {id} not found");

        project.Name = dto.Name;
        project.Description = dto.Description;

        await _repository.UpdateAsync(project);
        _logger.LogInformation("Updated project {ProjectId}", id);
    }

    public async Task DeleteAsync(int id)
    {
        var project = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Project {id} not found");

        await _repository.DeleteAsync(project);
        _logger.LogInformation("Deleted project {ProjectId}", id);
    }

    private static ProjectDto ToDto(Project project) =>
        new(project.Id, project.Name, project.Description, project.CreatedAt, project.TaskItems.Count);
}

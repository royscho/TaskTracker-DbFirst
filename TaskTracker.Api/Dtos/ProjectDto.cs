using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Api.Dtos;

public record ProjectDto(int Id, string Name, string? Description, DateTime CreatedAt, int TaskCount);

public class ProjectCreateDto
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }
}

public class ProjectUpdateDto
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Api.Dtos;

public record CommentDto(int Id, string Text, DateTime CreatedAt, int TaskItemId);

public class CommentCreateDto
{
    [Required, MaxLength(1000)]
    public string Text { get; set; } = string.Empty;
}

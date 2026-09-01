using TaskTracker.Api.Dtos;

namespace TaskTracker.Api.Services;

public interface ICommentService
{
    Task<List<CommentDto>> GetByTaskItemIdAsync(int taskItemId);
    Task<CommentDto> CreateAsync(int taskItemId, CommentCreateDto dto);
}

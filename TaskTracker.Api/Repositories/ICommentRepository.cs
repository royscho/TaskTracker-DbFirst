using TaskTracker.Api.Models;

namespace TaskTracker.Api.Repositories;

public interface ICommentRepository
{
    Task<List<Comment>> GetByTaskItemIdAsync(int taskItemId);
    Task<bool> TaskItemExistsAsync(int taskItemId);
    Task<Comment> AddAsync(Comment comment);
}

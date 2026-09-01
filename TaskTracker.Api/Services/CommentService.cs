using TaskTracker.Api.Dtos;
using TaskTracker.Api.Exceptions;
using TaskTracker.Api.Models;
using TaskTracker.Api.Repositories;

namespace TaskTracker.Api.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _repository;
    private readonly ILogger<CommentService> _logger;

    public CommentService(ICommentRepository repository, ILogger<CommentService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<CommentDto>> GetByTaskItemIdAsync(int taskItemId)
    {
        if (!await _repository.TaskItemExistsAsync(taskItemId))
        {
            throw new NotFoundException($"Task {taskItemId} not found");
        }

        var comments = await _repository.GetByTaskItemIdAsync(taskItemId);
        return comments.Select(ToDto).ToList();
    }

    public async Task<CommentDto> CreateAsync(int taskItemId, CommentCreateDto dto)
    {
        if (!await _repository.TaskItemExistsAsync(taskItemId))
        {
            throw new NotFoundException($"Task {taskItemId} not found");
        }

        var comment = new Comment
        {
            TaskItemId = taskItemId,
            Text = dto.Text,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(comment);
        _logger.LogInformation("Added comment {CommentId} to task {TaskId}", created.Id, taskItemId);
        return ToDto(created);
    }

    private static CommentDto ToDto(Comment comment) =>
        new(comment.Id, comment.Text, comment.CreatedAt, comment.TaskItemId);
}

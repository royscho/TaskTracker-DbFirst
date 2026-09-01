using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Data;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly AppDbContext _context;

    public CommentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Comment>> GetByTaskItemIdAsync(int taskItemId)
    {
        return await _context.Comments
            .Where(c => c.TaskItemId == taskItemId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> TaskItemExistsAsync(int taskItemId)
    {
        return await _context.TaskItems.AnyAsync(t => t.Id == taskItemId);
    }

    public async Task<Comment> AddAsync(Comment comment)
    {
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return comment;
    }
}

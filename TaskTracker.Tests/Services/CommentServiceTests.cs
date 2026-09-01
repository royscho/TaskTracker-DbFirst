using Microsoft.Extensions.Logging;
using Moq;
using TaskTracker.Api.Dtos;
using TaskTracker.Api.Exceptions;
using TaskTracker.Api.Models;
using TaskTracker.Api.Repositories;
using TaskTracker.Api.Services;
using Xunit;

namespace TaskTracker.Tests.Services;

public class CommentServiceTests
{
    private readonly Mock<ICommentRepository> _repoMock = new();
    private readonly CommentService _sut;

    public CommentServiceTests()
    {
        _sut = new CommentService(_repoMock.Object, Mock.Of<ILogger<CommentService>>());
    }

    [Fact]
    public async Task CreateAsync_Throws_WhenTaskMissing()
    {
        _repoMock.Setup(r => r.TaskItemExistsAsync(1)).ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _sut.CreateAsync(1, new CommentCreateDto { Text = "hi" }));
    }

    [Fact]
    public async Task GetByTaskItemIdAsync_Throws_WhenTaskMissing()
    {
        _repoMock.Setup(r => r.TaskItemExistsAsync(2)).ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _sut.GetByTaskItemIdAsync(2));
    }

    [Fact]
    public async Task CreateAsync_AddsComment_AndReturnsDto()
    {
        _repoMock.Setup(r => r.TaskItemExistsAsync(3)).ReturnsAsync(true);
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Comment>()))
            .ReturnsAsync((Comment c) => { c.Id = 9; return c; });

        var result = await _sut.CreateAsync(3, new CommentCreateDto { Text = "hi" });

        Assert.Equal(9, result.Id);
        Assert.Equal("hi", result.Text);
        Assert.NotEqual(default, result.CreatedAt);
    }
}

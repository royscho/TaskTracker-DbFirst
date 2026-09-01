using Microsoft.Extensions.Logging;
using Moq;
using TaskTracker.Api.Dtos;
using TaskTracker.Api.Exceptions;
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
}

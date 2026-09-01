using Microsoft.Extensions.Logging;
using Moq;
using TaskTracker.Api.Dtos;
using TaskTracker.Api.Exceptions;
using TaskTracker.Api.Models;
using TaskTracker.Api.Repositories;
using TaskTracker.Api.Services;
using Xunit;

namespace TaskTracker.Tests.Services;

public class TaskItemServiceTests
{
    private readonly Mock<ITaskItemRepository> _repoMock = new();
    private readonly TaskItemService _sut;

    public TaskItemServiceTests()
    {
        _sut = new TaskItemService(_repoMock.Object, Mock.Of<ILogger<TaskItemService>>());
    }

    [Fact]
    public async Task CreateAsync_Throws_WhenProjectMissing()
    {
        _repoMock.Setup(r => r.ProjectExistsAsync(1)).ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _sut.CreateAsync(1, new TaskItemCreateDto { Title = "T" }));
    }

    [Fact]
    public async Task CreateAsync_ReturnsDto_WithTodoStatus()
    {
        _repoMock.Setup(r => r.ProjectExistsAsync(1)).ReturnsAsync(true);
        _repoMock.Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => { t.Id = 10; return t; });

        var result = await _sut.CreateAsync(1, new TaskItemCreateDto { Title = "Do thing" });

        Assert.Equal(10, result.Id);
        Assert.Equal(TaskItemStatus.Todo, result.Status);
    }

    [Fact]
    public async Task GetByProjectIdAsync_Throws_WhenProjectMissing()
    {
        _repoMock.Setup(r => r.ProjectExistsAsync(2)).ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _sut.GetByProjectIdAsync(2, null));
    }

    [Fact]
    public async Task UpdateAsync_Throws_WhenTaskMissing()
    {
        _repoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync((TaskItem?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _sut.UpdateAsync(5, new TaskItemUpdateDto { Title = "x", Status = TaskItemStatus.Done }));
    }
}

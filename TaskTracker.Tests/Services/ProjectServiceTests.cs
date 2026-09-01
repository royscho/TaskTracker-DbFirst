using Microsoft.Extensions.Logging;
using Moq;
using TaskTracker.Api.Dtos;
using TaskTracker.Api.Exceptions;
using TaskTracker.Api.Models;
using TaskTracker.Api.Repositories;
using TaskTracker.Api.Services;
using Xunit;

namespace TaskTracker.Tests.Services;

public class ProjectServiceTests
{
    private readonly Mock<IProjectRepository> _repoMock = new();
    private readonly ProjectService _sut;

    public ProjectServiceTests()
    {
        _sut = new ProjectService(_repoMock.Object, Mock.Of<ILogger<ProjectService>>());
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsDto_WhenProjectExists()
    {
        var project = new Project { Id = 1, Name = "Demo", Description = "desc" };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);

        var result = await _sut.GetByIdAsync(1);

        Assert.Equal(1, result.Id);
        Assert.Equal("Demo", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_Throws_WhenProjectMissing()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Project?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetByIdAsync(99));
    }

    [Fact]
    public async Task CreateAsync_AddsProject_AndReturnsDto()
    {
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Project>()))
            .ReturnsAsync((Project p) => { p.Id = 5; return p; });

        var result = await _sut.CreateAsync(new ProjectCreateDto { Name = "New", Description = "d" });

        Assert.Equal(5, result.Id);
        Assert.Equal("New", result.Name);
        Assert.NotEqual(default, result.CreatedAt);
        _repoMock.Verify(r => r.AddAsync(It.Is<Project>(p => p.Name == "New")), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Throws_WhenProjectMissing()
    {
        _repoMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync((Project?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeleteAsync(7));
    }
}

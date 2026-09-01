using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TaskTracker.Api.Data;
using TaskTracker.Api.Dtos;
using Xunit;

namespace TaskTracker.Tests.Integration;

public class ProjectsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProjectsApiTests(WebApplicationFactory<Program> factory)
    {
        var customizedFactory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // EF Core 10's AddDbContext registers its configuration as
                // IDbContextOptionsConfiguration<T> and stacks multiple calls'
                // delegates rather than replacing them. Removing only
                // DbContextOptions<AppDbContext> leaves the app's SqlServer
                // configuration active alongside this InMemory one, so both
                // registrations must go or EF sees two providers and throws.
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase("ProjectsApiTests"));
            });
        });

        _client = customizedFactory.CreateClient();
    }

    [Fact]
    public async Task CreateThenGet_ReturnsCreatedProject()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/projects", new
        {
            name = "Integration Project",
            description = "created by test"
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<ProjectDto>();
        Assert.NotNull(created);

        var getResponse = await _client.GetAsync($"/api/projects/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_ForMissingProject()
    {
        var response = await _client.GetAsync("/api/projects/99999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

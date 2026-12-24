using System.Net;
using System.Net.Http.Json;
using EditorialApi.Api.Data;
using EditorialApi.Api.Dtos;
using Microsoft.Extensions.DependencyInjection;

namespace EditorialApi.Tests;

public class ArticleEndpointTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public ArticleEndpointTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
    }

    [Fact]
    public async Task Create_then_get_returns_the_article()
    {
        var created = await _client.PostAsJsonAsync("/articles", new CreateArticleRequest("Title", "Body"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var article = await created.Content.ReadFromJsonAsync<ArticleResponse>();
        var fetched = await _client.GetFromJsonAsync<ArticleResponse>($"/articles/{article!.Id}");
        Assert.Equal("Title", fetched!.Title);
    }

    [Fact]
    public async Task Create_with_blank_title_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/articles", new CreateArticleRequest("", "Body"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_removes_the_article()
    {
        var created = await _client.PostAsJsonAsync("/articles", new CreateArticleRequest("T", "B"));
        var article = await created.Content.ReadFromJsonAsync<ArticleResponse>();

        var deleted = await _client.DeleteAsync($"/articles/{article!.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);

        var after = await _client.GetAsync($"/articles/{article.Id}");
        Assert.Equal(HttpStatusCode.NotFound, after.StatusCode);
    }
}
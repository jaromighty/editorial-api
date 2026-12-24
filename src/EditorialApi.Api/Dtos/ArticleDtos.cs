using EditorialApi.Api.Models;

namespace EditorialApi.Api.Dtos;

public record CreateArticleRequest(string Title, string Body);

public record ArticleResponse(
    int Id, string Title, string Body, ArticleStatus Status, DateTime CreatedAtUtc)
{
    public static ArticleResponse From(Article a) =>
        new(a.Id, a.Title, a.Body, a.Status, a.CreatedAtUtc);
}
using EditorialApi.Api.Models;

namespace EditorialApi.Api.Dtos;

public record CreateArticleRequest(string? Title, string? Body)
{
    public Dictionary<string, string[]> Validate() => ArticleValidator.Check(Title, Body);
}

public record UpdateArticleRequest(string? Title, string? Body, ArticleStatus Status)
{
    public Dictionary<string, string[]> Validate() => ArticleValidator.Check(Title, Body);
}

internal static class ArticleValidator
{
    public static Dictionary<string, string[]> Check(string? title, string? body)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(title)) errors["title"] = ["Title is required."];
        if (string.IsNullOrWhiteSpace(body)) errors["body"] = ["Body is required."];
        return errors;
    }
}

public record ArticleResponse(
    int Id, string Title, string Body, ArticleStatus Status, DateTime CreatedAtUtc)
{
    public static ArticleResponse From(Article a) =>
        new(a.Id, a.Title, a.Body, a.Status, a.CreatedAtUtc);
}
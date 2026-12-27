namespace EditorialApi.Api.Models;

using System.ComponentModel.DataAnnotations;

public enum ArticleStatus { Draft, Published }

public class Article
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Body { get; set; }
    public ArticleStatus Status { get; set; } = ArticleStatus.Draft;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [ConcurrencyCheck]
    public Guid RowVersion { get; set; } = Guid.NewGuid();
}
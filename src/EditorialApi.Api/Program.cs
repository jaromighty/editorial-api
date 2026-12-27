using EditorialApi.Api.Data;
using EditorialApi.Api.Dtos;
using EditorialApi.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost("/articles", async (CreateArticleRequest request, AppDbContext db) =>
{
    if (request.Validate() is { Count: > 0 } errors)
        return Results.ValidationProblem(errors);

    var article = new Article { Title = request.Title!, Body = request.Body! };
    db.Articles.Add(article);
    await db.SaveChangesAsync();
    return Results.Created($"/articles/{article.Id}", ArticleResponse.From(article));
});

app.MapGet("/articles/{id:int}", async (int id, AppDbContext db) =>
    await db.Articles.FindAsync(id) is { } article
        ? Results.Ok(ArticleResponse.From(article))
        : Results.NotFound());

app.MapGet("/articles", async (AppDbContext db) =>
{
    var articles = await db.Articles.OrderByDescending(a => a.CreatedAtUtc).ToListAsync();
    return Results.Ok(articles.Select(ArticleResponse.From));
});

app.MapPut("/articles/{id:int}", async (int id, UpdateArticleRequest request, AppDbContext db) =>
{
    if (request.Validate() is { Count: > 0 } errors)
        return Results.ValidationProblem(errors);

    var article = await db.Articles.FindAsync(id);
    if (article is null) return Results.NotFound();

    // Tell EF which version the client believes it is editing
    db.Entry(article).Property(a => a.RowVersion).OriginalValue = request.RowVersion;

    article.Title = request.Title!;
    article.Body = request.Body!;
    article.Status = request.Status;
    article.RowVersion = Guid.NewGuid();

    try
    {
        await db.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        return Results.Problem(
            title: "The article was modified by someone else.",
            detail: "Reload the article and reapply your changes.",
            statusCode: StatusCodes.Status409Conflict);
    }

    return Results.Ok(ArticleResponse.From(article));
});

app.MapDelete("/articles/{id:int}", async (int id, AppDbContext db) =>
{
    var article = await db.Articles.FindAsync(id);
    if (article is null) return Results.NotFound();

    db.Articles.Remove(article);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

public partial class Program;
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

    article.Title = request.Title!;
    article.Body = request.Body!;
    article.Status = request.Status;
    await db.SaveChangesAsync();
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
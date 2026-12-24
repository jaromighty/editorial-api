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
    var article = new Article { Title = request.Title, Body = request.Body };
    db.Articles.Add(article);
    await db.SaveChangesAsync();
    return Results.Created($"/articles/{article.Id}", ArticleResponse.From(article));
});

app.MapGet("/articles/{id:int}", async (int id, AppDbContext db) =>
    await db.Articles.FindAsync(id) is { } article
        ? Results.Ok(ArticleResponse.From(article))
        : Results.NotFound());

app.Run();
using EditorialApi.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EditorialApi.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();
}
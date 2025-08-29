using Microsoft.EntityFrameworkCore;
using MyFirstBlazorApp.Models;

namespace MyFirstBlazorApp.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Car> Cars => Set<Car>();
}

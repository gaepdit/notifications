using Microsoft.EntityFrameworkCore;
using WebApp.DataModels;

namespace WebApp.Database;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Notification> Notifications { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Notification>().HasKey(e => e.Id);
}

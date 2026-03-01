using Microsoft.EntityFrameworkCore;
using XPOutside.Domain.Entities;

namespace XPOutside.Infrastructure;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<TaskLog> TaskLogs => Set<TaskLog>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}

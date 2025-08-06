using Microsoft.EntityFrameworkCore;
using Self.Upgrade._3point.Models;

namespace Self.Upgrade._3point.Persistence;

public class AppContext : DbContext
{
    public DbSet<User> Users { get; set; }

    public AppContext(DbContextOptions<AppContext> options) : base(options)
    {
    }
}

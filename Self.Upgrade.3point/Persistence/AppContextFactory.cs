using Microsoft.EntityFrameworkCore;
using Self.Upgrade._3point.Interfaces;

namespace Self.Upgrade._3point.Persistence;

public class AppContextFactory : IDbContextFactory<AppContext>
{
    private readonly IShardSelector _shardSelector;
    private readonly Guid _userId;

    public AppContextFactory(IShardSelector shardSelector, Guid userId)
    {
        _shardSelector = shardSelector;
        _userId = userId;
    }

    public AppContext CreateDbContext()
    {
        var connectionString = _shardSelector.GetShardConnectionString(_userId);
        var optionsBuilder = new DbContextOptionsBuilder<AppContext>();
        optionsBuilder.UseNpgsql(connectionString);
        return new AppContext(optionsBuilder.Options);
    }
}

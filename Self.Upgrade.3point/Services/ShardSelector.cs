using Self.Upgrade._3point.Interfaces;

namespace Self.Upgrade._3point.Services;

public class ShardSelector : IShardSelector
{
    private readonly IConfiguration _configuration;

    public ShardSelector(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GetShardConnectionString(Guid userId)
    {
        var shardConnections = _configuration.GetSection("ShardConnectionStrings").Get<Dictionary<string, string>>();
        var shardCount = shardConnections.Count;

        // Хэшируем UserId и выбираем шард
        var hash = Math.Abs(userId.GetHashCode()) % shardCount;
        var shardKey = $"Shard{hash}";

        return shardConnections[shardKey];
    }
}

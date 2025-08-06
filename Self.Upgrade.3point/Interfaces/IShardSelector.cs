namespace Self.Upgrade._3point.Interfaces;

public interface IShardSelector
{
    string GetShardConnectionString(Guid userId);
}

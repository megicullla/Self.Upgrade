using Microsoft.EntityFrameworkCore;
using Self.Upgrade._3point.Interfaces;
using Self.Upgrade._3point.Models;
using Self.Upgrade._3point.Persistence;

namespace Self.Upgrade._3point.Services;

public class UserService : IUserService
{
    private readonly IShardSelector _shardSelector;

    public UserService(IShardSelector shardSelector)
    {
        _shardSelector = shardSelector;
    }

    public async Task AddUserAsync(User user)
    {
        using var dbContext = new AppContextFactory(_shardSelector, user.UserId).CreateDbContext();
        await dbContext.Users.AddAsync(user);
        await dbContext.SaveChangesAsync();
    }

    public async Task<User> GetUserAsync(Guid userId)
    {
        using var dbContext = new AppContextFactory(_shardSelector, userId).CreateDbContext();
        return await dbContext.Users.FirstAsync(u => u.UserId == userId);
    }
}

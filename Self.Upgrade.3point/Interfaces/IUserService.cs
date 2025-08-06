using Self.Upgrade._3point.Models;

namespace Self.Upgrade._3point.Interfaces;

public interface IUserService
{
    Task AddUserAsync(User user);
    Task<User> GetUserAsync(Guid userId);
}

using Microsoft.AspNetCore.Mvc;
using Self.Upgrade._3point.Interfaces;
using Self.Upgrade._3point.Models;

namespace Self.Upgrade._3point.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    public async Task<IActionResult> AddUser([FromBody] User user)
    {
        await _userService.AddUserAsync(user);
        return Ok();
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetUser(Guid userId)
    {
        var user = await _userService.GetUserAsync(userId);
        if (user == null) return NotFound();
        return Ok(user);
    }
}

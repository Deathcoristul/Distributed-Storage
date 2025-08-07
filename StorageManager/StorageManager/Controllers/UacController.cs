using Microsoft.AspNetCore.Mvc;
using StorageManager.Models;
using StorageManager.Models.Helpers;
using StorageManager.Services;
using System.Security.Claims;

namespace StorageManager.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UacController : ControllerBase
{
    private readonly IUacService _service;

    public UacController(IUacService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        Response response = _service.Register(request);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        Response response = _service.Login(request);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [HttpPut("profile")]
    public IActionResult Update([FromBody] UpdateRequest request)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }
        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.Update(userId, request);

        return StatusCode((int)response.StatusCode, response.Data);
    }
}

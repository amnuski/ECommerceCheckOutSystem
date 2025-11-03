using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceCheckOut.MVC.Data;
using EcommerceCheckOut.MVC.Models;
using EcommerceCheckOut.MVC.Models.DTOs;
using EcommerceCheckOut.MVC.Services;
using Microsoft.Extensions.Logging;

namespace EcommerceCheckOut.MVC.Controllers;


[Area("Api")]
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AppDbContext context, IJwtService jwtService, ILogger<AuthController> logger)
    {
        _context = context;
        _jwtService = jwtService;
        _logger = logger;
    }

    // POST: api/auth/register
    [HttpPost("register")]
    public async Task<ActionResult<LoginResponse>> Register([FromBody] RegisterRequest request)
    {
        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
        {
            return BadRequest("Email already exists");
        }

        var user = new User
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName,
            Role = request.Role ?? "User" // default role
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User registered: {Email} with role {Role}", user.Email, user.Role);

        var token = _jwtService.GenerateToken(user.Id, user.Email, user.Role);

        return new LoginResponse(token, user.Email, user.FullName, user.Role);
    }

    // POST: api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            _logger.LogWarning("Failed login attempt for: {Email}", request.Email);
            return Unauthorized("Invalid email or password");
        }

        var token = _jwtService.GenerateToken(user.Id, user.Email, user.Role);

        _logger.LogInformation("User logged in: {Email}", user.Email);

        return new LoginResponse(token, user.Email, user.FullName, user.Role);
    }
}

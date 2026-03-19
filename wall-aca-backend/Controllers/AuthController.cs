using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wall_aca_backend.Data;
using wall_aca_backend.Dtos.Auth;
using wall_aca_backend.Entities;
using wall_aca_backend.Models;
using wall_aca_backend.Services.Password;
using wall_aca_backend.Services.Token;
using wall_aca_backend.Utilities;

namespace wall_aca_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthController(AppDbContext dbContext, IPasswordHasher passwordHasher,ITokenService tokenService)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto dto, CancellationToken cancellationToken)
    {
        var normalizedUsername = dto.Username.NormalizeUsername();
        if (await _dbContext.Users.AnyAsync(u => u.Username == normalizedUsername,
                cancellationToken: cancellationToken))
        {
            return BadRequest(ApiResponse<UserDto>.Fail("Username already taken."));
        }

        var hash = _passwordHasher.Hash(dto.Password);
        var userCount = await _dbContext.Users.CountAsync(cancellationToken);
        var baseRole = userCount == 0 ? RoleFlags.Admin : RoleFlags.User;
        var roleFlags = (int)baseRole.GetExpandedFlags();

        var user = Entities.User.Create(normalizedUsername, hash, roleFlags);
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(ApiResponse<UserDto>.Ok(null, "User registered successfully."));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto dto,CancellationToken cancellationToken)
    {
        var normalizedUsername = dto.Username.NormalizeUsername();
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Username == normalizedUsername, cancellationToken);
        if (user == null || !_passwordHasher.Verify(dto.Password, user.PasswordHash))
            return Unauthorized("Invalid credentials.");

        var result = await _tokenService.GenerateTokenAsync(user, cancellationToken);
        var response = new AuthResponseDto
        {
            Token = result.Token,
            Expires = result.Expiration
        };
        
        return Ok(response);
    }
}
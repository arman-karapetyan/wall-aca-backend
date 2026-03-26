using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wall_aca_backend.Data;
using wall_aca_backend.Dtos.Auth;
using wall_aca_backend.Dtos.Users;
using wall_aca_backend.Entities;
using wall_aca_backend.Filters;
using wall_aca_backend.Models;
using wall_aca_backend.Utilities;

namespace wall_aca_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[TokenAuthorize]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly IMapper _mapper;

    public UsersController(AppDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    [HttpGet]
    [RoleAuthorize(RoleFlags.Admin, RoleFlags.Moderator)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDto>>),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var currentUserId = User.GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(ApiResponse.Fail("Invalid user."));
        }
        var users = await _dbContext.Users
            .AsNoTracking()
            .OrderBy(u => u.CreateAt)
            .ToListAsync(cancellationToken);
        var mappedUsers = _mapper.Map<IEnumerable<UserDto>>(users);
        return Ok(ApiResponse<IEnumerable<UserDto>>.Ok(mappedUsers, "Users retrieved successfully."));
    }

    [HttpPut("{id:guid}/role")]
    [RoleAuthorize(RoleFlags.Admin, RoleFlags.Moderator)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetRole(Guid id, [FromBody] SetUserRoleRequestDto dto,
        CancellationToken cancellationToken)
    {
        var currentUserId = User.GetCurrentUserId();
        if (currentUserId == null)
        {
            return Unauthorized(ApiResponse.Fail("Invalid user."));
        }

        if (id.Equals(currentUserId))
        {
            return BadRequest(ApiResponse.Fail("You cannot change your own role."));
        }

        var baseRole = dto.Role;
        var allowed = new[] { RoleFlags.User, RoleFlags.Moderator, RoleFlags.Admin };

        if (baseRole == RoleFlags.None || !allowed.Contains(baseRole))
        {
            return BadRequest(ApiResponse.Fail("Invalid role. Use: User, Moderator, Admin."));
        }

        var currentIsAdmin = User.IsInRole(nameof(RoleFlags.Admin));
        if (baseRole == RoleFlags.Admin && !currentIsAdmin)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail("Only Admin can assign Admin role."));
        }

        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id.Equals(id), cancellationToken);
        if (user == null)
        {
            return NotFound(ApiResponse.Fail($"User: {id} not found."));
        }

        user.RoleFlags = baseRole.GetExpandedFlags().ToRoleFlagsInt();
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(ApiResponse.Ok("Role updated successfully."));
    }
}
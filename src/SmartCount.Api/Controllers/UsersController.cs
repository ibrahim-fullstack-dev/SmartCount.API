
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCount.Api.Authorization;
using SmartCount.Application.Features.Users.DTOs;
using SmartCount.Application.Features.Users.Interfaces;
using SmartCount.Domain.Constants;

namespace SmartCount.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // POST: api/Users
    [HttpPost]
    [HasPermission(Permissions.Identity.Users.Create)]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto request,CancellationToken cancellationToken)
    {
        var user = await _userService.CreateUserAsync(request,cancellationToken);

        return CreatedAtAction(nameof(GetUserById),new { userId = user.Id },user);
    }

    // PUT: api/Users/{userId}
    [HttpPut("{userId:int}")]
    [HasPermission(Permissions.Identity.Users.Update)]
    public async Task<IActionResult> UpdateUser(int userId,[FromBody] UpdateUserDto request,CancellationToken cancellationToken)
    {
        var user = await _userService.UpdateUserAsync(userId,request,cancellationToken);

        return Ok(user);
    }

    // GET: api/Users
    [HttpGet]
    [HasPermission(Permissions.Identity.Users.View)]
    public async Task<IActionResult> GetUsers(CancellationToken cancellationToken)
    {
        var users = await _userService.GetUsersAsync(cancellationToken);

        return Ok(users);
    }

    // GET: api/Users/{userId}
    [HttpGet("{userId:int}")]
    [HasPermission(Permissions.Identity.Users.View)]
    public async Task<IActionResult> GetUserById(int userId,CancellationToken cancellationToken)
    {
        var user = await _userService.GetUserByIdAsync(userId,cancellationToken);

        return Ok(user);
    }

    // PATCH: api/Users/{userId}/activate
    [HttpPatch("{userId:int}/activate")]
    [HasPermission(Permissions.Identity.Users.Activate)]
    public async Task<IActionResult> ActivateUser(int userId,CancellationToken cancellationToken)
    {
        await _userService.ActivateUserAsync(userId,cancellationToken);

        return NoContent();
    }

    // PATCH: api/Users/{userId}/deactivate
    [HttpPatch("{userId:int}/deactivate")]
    [HasPermission(Permissions.Identity.Users.Deactivate)]
    public async Task<IActionResult> DeactivateUser(int userId,CancellationToken cancellationToken)
    {
        await _userService.DeactivateUserAsync(userId,cancellationToken);

        return NoContent();
    }

    // DELETE: api/Users/{userId}
    [HttpDelete("{userId:int}")]
    [HasPermission(Permissions.Identity.Users.Delete)]
    public async Task<IActionResult> DeleteUser(int userId,CancellationToken cancellationToken)
    {
        await _userService.DeleteUserAsync(userId,cancellationToken);

        return NoContent();
    }

    // POST: api/Users/{userId}/roles
    [HttpPost("{userId:int}/roles")]
    [HasPermission(Permissions.Identity.Users.ManageRoles)]
    public async Task<IActionResult> AssignRoles(int userId,[FromBody] AssignRolesDto request,CancellationToken cancellationToken)
    {
        await _userService.AssignRolesAsync(userId,request,cancellationToken);

        return NoContent();
    }

    // DELETE: api/Users/{userId}/roles
    [HttpDelete("{userId:int}/roles")]
    [HasPermission(Permissions.Identity.Users.ManageRoles)]
    public async Task<IActionResult> RemoveRoles(int userId,[FromBody] RemoveRolesDto request,CancellationToken cancellationToken)
    {
        await _userService.RemoveRolesAsync(userId,request,cancellationToken);

        return NoContent();
    }
}

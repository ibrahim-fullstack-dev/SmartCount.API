
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCount.Api.Authorization;
using SmartCount.Application.Features.Roles.DTOs;
using SmartCount.Application.Features.Roles.Interfaces;
using SmartCount.Domain.Constants;

namespace SmartCount.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    // POST: api/Roles
    [HttpPost]
    [HasPermission(Permissions.Identity.Roles.Create)]
    public async Task<ActionResult<RoleDto>> CreateRole([FromBody] CreateRoleDto request,CancellationToken cancellationToken)
    {
        var role = await _roleService.CreateRoleAsync(request,cancellationToken);

        return CreatedAtAction(nameof(GetRoleById),new { roleId = role.Id },role);
    }

    // PUT: api/Roles/{roleId}
    [HttpPut("{roleId:int}")]
    [HasPermission(Permissions.Identity.Roles.Update)]
    public async Task<ActionResult<RoleDto>> UpdateRole(int roleId,[FromBody] UpdateRoleDto request,CancellationToken cancellationToken)
    {
        var role = await _roleService.UpdateRoleAsync(roleId,request,cancellationToken);

        return Ok(role);
    }

    // GET: api/Roles
    [HttpGet]
    [HasPermission(Permissions.Identity.Roles.View)]
    public async Task<ActionResult<IReadOnlyCollection<RoleDto>>> GetRoles(CancellationToken cancellationToken)
    {
        var roles = await _roleService.GetRolesAsync(cancellationToken);

        return Ok(roles);
    }

    // GET: api/Roles/{roleId}
    [HttpGet("{roleId:int}")]
    [HasPermission(Permissions.Identity.Roles.View)]
    public async Task<ActionResult<RoleDto>> GetRoleById(int roleId,CancellationToken cancellationToken)
    {
        var role = await _roleService.GetRoleByIdAsync(roleId,cancellationToken);

        return Ok(role);
    }

    // DELETE: api/Roles/{roleId}
    [HttpDelete("{roleId:int}")]
    [HasPermission(Permissions.Identity.Roles.Delete)]
    public async Task<IActionResult> DeleteRole(int roleId,CancellationToken cancellationToken)
    {
        await _roleService.DeleteRoleAsync(roleId,cancellationToken);

        return NoContent();
    }

    // POST: api/Roles/{roleId}/permissions
    [HttpPost("{roleId:int}/permissions")]
    [HasPermission(Permissions.Identity.Roles.AssignPermissions)]
    public async Task<IActionResult> AssignPermissions(int roleId,[FromBody] AssignPermissionsDto request,CancellationToken cancellationToken)
    {
        await _roleService.AssignPermissionsAsync(roleId,request,cancellationToken);

        return NoContent();
    }

    // DELETE: api/Roles/{roleId}/permissions
    [HttpDelete("{roleId:int}/permissions")]
    [HasPermission(Permissions.Identity.Roles.RemovePermissions)]
    public async Task<IActionResult> RemovePermissions(int roleId,[FromBody] RemovePermissionsDto request,CancellationToken cancellationToken)
    {
        await _roleService.RemovePermissionsAsync(roleId,request,cancellationToken);

        return NoContent();
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCount.Api.Authorization;
using SmartCount.Application.Common.Interfaces;
using SmartCount.Domain.Constants;

namespace SmartCount.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly ICurrentUser _currentUser;

    public TestController(ICurrentUser currentUser)
    {
        _currentUser = currentUser;
    }

    [HttpGet("me")]
    [Authorize]

    public IActionResult Me()
    {
        return Ok(new
        {
            UserId = _currentUser.UserId,
            TenantId = _currentUser.TenantId,
            IsAuthenticated = _currentUser.IsAuthenticated
        });
    }

    [HttpGet("GetAll")]
    [HasPermission(Permissions.Platform.Tenants.View)]
    public IActionResult GetAll()
    {
        return Ok();
    }

    [HttpPost("Create")]
    [HasPermission(Permissions.Platform.Tenants.Create)]
    public IActionResult Create()
    {
        return Ok();
    }

}
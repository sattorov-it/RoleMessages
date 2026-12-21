using Application.Common;
using Application.DTOs.Users;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

public class UsersController(IUserService users) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetUsers([FromQuery] PageQuery query, CancellationToken ct) => Result(await users.GetUsersAsync(query, true, ct));
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id, CancellationToken ct) => Result(await users.GetUserByIdAsync(id, ct));
    
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto, CancellationToken ct) => Result(await users.UpdateProfileAsync(UserId, dto, ct));
}

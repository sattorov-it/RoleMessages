using Application.DTOs;
using Domain.Entities;

namespace Application.Mappers;

public static class UserMapper
{
    public static UserDto ToDto(AppUser user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email ?? "",
        Phone = user.PhoneNumber ?? "",
        UserName = user.UserName ?? "",
        Role = user.Role,
        IsBlocked = user.IsBlocked,
        CreatedAt = user.CreatedAt
    };
}

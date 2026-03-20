using System;
using DatingApp_be.DTOs;
using DatingApp_be.Entities;
using DatingApp_be.Services;

namespace DatingApp_be.Extensions;

public static class AppUserExtensions
{
    public static UserDto ToDto(this AppUser user, ITokenService tokenService)
    {
        return new UserDto
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email,
            Token = tokenService.CreateToken(user)
        };
    }
}

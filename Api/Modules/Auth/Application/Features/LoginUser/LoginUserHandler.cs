
using Api.Modules.Auth.Application.Dtos;
using Api.Modules.Auth.Application.Helpers;
using Api.Modules.Auth.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Api.Modules.Auth.Application.Features.LoginUser;


public class LoginUserHandler(
    UserManager<AppUser> _userManager,
    IConfiguration _configuration
) : IRequestHandler<LoginUserCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(
        LoginUserCommand command, 
        CancellationToken ct
    )
    {
        var user = await _userManager.FindByEmailAsync(command.Email) 
            ?? throw new UnauthorizedAccessException("Credenciales invalidas");


        var passwordValid = await _userManager.CheckPasswordAsync(
            user, 
            command.Password
        );

        if(!passwordValid)
            throw new UnauthorizedAccessException("Credenciales invalidas");
        
        return await TokenHelper.GenerateToken(user, _userManager, _configuration);
    }
}
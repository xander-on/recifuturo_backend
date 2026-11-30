using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Api.Modules.Auth.Application.Dtos;
using Api.Modules.Auth.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Api.Modules.Auth.Application.Helpers;


public static class TokenHelper
{
    public static async Task<AuthResponse> GenerateToken(
        AppUser user,
        UserManager<AppUser> userManager,
        IConfiguration configuration
    )
    {
        var issuer   = configuration["Jwt:Issuer"];
        var audience = configuration["Jwt:Audience"];
        var expiresInMinutes = int.Parse(
            configuration["Jwt:ExpiresInMinutes"] ?? "60"
        );

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var keyValue = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Falta Jwt:Key");

        var key     = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyValue));
        
        var roles   = await userManager.GetRolesAsync(user);
        var expires = DateTime.UtcNow.AddMinutes(expiresInMinutes);
        var payload = new JwtPayload(issuer, audience, claims, null, expires);
        payload["roles"] = roles.ToArray();
        
        var token = new JwtSecurityToken(
            new JwtHeader(new SigningCredentials(key, SecurityAlgorithms.HmacSha256)),
            payload
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);;

        return new(tokenString, expires);
    }
}
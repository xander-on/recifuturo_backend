using System.Text;
using Api.Modules.Auth.Application.Features.CreateUser;
using Api.Modules.Auth.Application.Features.LoginUser;
using Api.Modules.Auth.Domain;
using Api.Modules.Shared.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Api.Modules.Auth;

public static class AuthModule
{
    public static void AuthServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    { 
        services.AddIdentityCore<AppUser>(options => {
            options.Password.RequireDigit     = true;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 8;
            options.User.RequireUniqueEmail = true;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<AppDbContext>();

        var keyValue = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Falta Jwt:Key");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(keyValue)
        );

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration["Jwt:Issuer"],

                    ValidateAudience = true,
                    ValidAudience = configuration["Jwt:Audience"],

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = key,

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,

                    RoleClaimType = "roles",
                    NameClaimType = JwtRegisteredClaimNames.Sub
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy("IsAdmin",  policy => policy.RequireRole("admin"))
            .AddPolicy("CanWrite", policy => policy.RequireRole("admin", "user"))
            .AddPolicy("CanRead",  policy => policy.RequireRole("admin", "user", "viewer"));
    }



    public static IEndpointRouteBuilder AuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("api/v1/auth")
            .WithTags("Auth");

        group.MapLoginUser();
        group.MapCreateUser().RequireAuthorization("IsAdmin");

        return group;
    }



    public static async Task SeedAuthAsync(IServiceProvider services)
    {
        var roles  = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var users  = services.GetRequiredService<UserManager<AppUser>>();
        var config = services.GetRequiredService<IConfiguration>();

        foreach (var role in new[] { "admin", "user", "viewer" })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole<Guid>(role));

        var email    = config["Identity:Admin:Email"];
        var password = config["Identity:Admin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        var admin = await users.FindByEmailAsync(email);

        if (admin is null)
        {
            admin = new AppUser
            {
                UserName       = email,
                Email          = email,
                EmailConfirmed = true
            };

            var created = await users.CreateAsync(admin, password);
            if (!created.Succeeded) return;
        }

        if (!await users.IsInRoleAsync(admin, "admin"))
            await users.AddToRoleAsync(admin, "admin");
    }
}
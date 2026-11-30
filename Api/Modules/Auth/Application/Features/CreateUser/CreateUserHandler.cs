
using Api.Modules.Auth.Domain;
using Api.Modules.Shared.Application.Exceptions;
using Api.Modules.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Api.Modules.Auth.Application.Features.CreateUser;


public class CreateUserHandler(
    UserManager<AppUser> userManager,
    AppDbContext context
) : IRequestHandler<CreateUserCommand, CreateUserResponse>
{
    private static readonly string[] AllowedRoles = ["admin", "user", "viewer"];

    public async Task<CreateUserResponse> Handle(
        CreateUserCommand command, 
        CancellationToken ct
    )
    {
        var role = command.Role.ToLowerInvariant();
        if (!AllowedRoles.Contains(role))
            throw new BadRequestException("Rol inválido");

        var existing = await userManager.FindByEmailAsync(command.Email);

        if (existing is not null)
            throw new ConflictException("El email ya está registrado");

        await using var tx = await context.Database.BeginTransactionAsync(ct);

        var user = new AppUser
        {
            UserName       = command.Email,
            Email          = command.Email,
            EmailConfirmed = true
        };

        var create = await userManager.CreateAsync(user, command.Password);
        if (!create.Succeeded)
            throw new ConflictException(string.Join("; ", create.Errors.Select(e => e.Description)));

        var addRole = await userManager.AddToRoleAsync(user, role);
        if (!addRole.Succeeded)
        {
            await tx.RollbackAsync(ct);
            throw new ConflictException(string.Join("; ", addRole.Errors.Select(e => e.Description)));
        }

        await tx.CommitAsync(ct);

        var roles = await userManager.GetRolesAsync(user);
        return new CreateUserResponse(user.Id, user.Email!, roles.ToList());
    }
}
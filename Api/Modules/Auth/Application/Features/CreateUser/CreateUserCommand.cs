using MediatR;

namespace Api.Modules.Auth.Application.Features.CreateUser;

public record CreateUserResponse(
    Guid Id, 
    string Email, 
    IReadOnlyList<string> Roles
);

public record CreateUserCommand(
    string Email,
    string Password,
    string Role = "user"
) : IRequest<CreateUserResponse>;



using Api.Modules.Auth.Application.Dtos;
using FluentValidation;
using MediatR;

namespace Api.Modules.Auth.Application.Features.LoginUser;

public record LoginUserCommand(
    string Email,
    string Password
) : IRequest<AuthResponse>;


public class LoginCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}
using MediatR;

namespace Api.Modules.Auth.Application.Features.LoginUser;



public static class LoginEndpoint
{
    public static void MapLoginUser(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPost("/login", LoginUser);


    private static async Task<IResult> LoginUser(
        ISender sender,
        LoginUserCommand command
    )
    {
        var result = await sender.Send(command);
        return Results.Ok(result);
    }
}
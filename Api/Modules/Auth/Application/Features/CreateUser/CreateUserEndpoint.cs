namespace Api.Modules.Auth.Application.Features.CreateUser;

using MediatR;

public static class CreateUserEndpoint
{
    public static RouteHandlerBuilder MapCreateUser(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPost("/users", CreateUser);

    private static async Task<IResult> CreateUser(
        ISender sender, 
        CreateUserCommand command
    )
    {
        var result = await sender.Send(command);
        return Results.Created($"/api/v1/auth/users/{result.Id}", result);
    }
}
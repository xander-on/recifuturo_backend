using Api.Modules.Recyclers.Application.Contracts;
using Api.Modules.Recyclers.Application.Features.CreateRecycler;
using Api.Modules.Recyclers.Application.Features.DeleteRecycler;
using Api.Modules.Recyclers.Application.Features.GetRecyclers;
using Api.Modules.Recyclers.Application.Features.UpdateRecycler;
using Api.Modules.Recyclers.Infrastructure.Repositories;

namespace Api.Modules.Recyclers;

public static class RecyclerModule
{
    public static IServiceCollection RecyclerServices(this IServiceCollection services)
    {
        services.AddScoped<IRecyclerRepository, RecyclerRepository>();
        return services;
    }

    public static IEndpointRouteBuilder RecyclerEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("api/v1/recyclers")
            .WithTags("Recyclers");

        group.MapGetRecyclers();
        group.MapCreateRecycler();
        group.MapUpdateRecycler();
        group.MapDeleteRecycler();

        return group;
    }
}

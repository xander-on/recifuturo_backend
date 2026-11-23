using Api.Modules.UnitMeasures.Application.Contracts;
using Api.Modules.UnitMeasures.Application.Features.CreateUnitMeasure;
using Api.Modules.UnitMeasures.Application.Features.GetUnitMeasures;
using Api.Modules.UnitMeasures.Infrastructure.Readers;
using Api.Modules.UnitMeasures.Infrastructure.Repositories;

namespace Api.Modules.UnitMeasures;

public static class UnitMeasureModule
{
    public static IServiceCollection UnitMeasureServices(
        this IServiceCollection services
    )
    {
        services.AddScoped<IUnitMeasureRepository, UnitMeasureRepository>();
        services.AddScoped<IUnitMeasureReader, UnitMeasureReader>();
        return services;
    }
    

    public static IEndpointRouteBuilder UnitMeasureEndpoints(
        this IEndpointRouteBuilder endpoints
    )
    {
        var group = endpoints
            .MapGroup("api/v1/unit-measures")
            .WithTags("UnitMeasures");

        group.MapGetUnitMeasures();
        group.MapCreateUnitMeasure();

        return group;
    }
}

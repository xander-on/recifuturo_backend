using Api.Modules.UnitMeasures.Application.Contracts;
using Api.Modules.UnitMeasures.Application.Features.CreateUnitMeasure;
using Api.Modules.UnitMeasures.Application.Features.DeleteUnitMeasure;
using Api.Modules.UnitMeasures.Application.Features.GetUnitMeasures;
using Api.Modules.UnitMeasures.Application.Features.GetUnitMeasuresByIds;
using Api.Modules.UnitMeasures.Application.Features.UpdateUnitMeasure;
using Api.Modules.UnitMeasures.Infrastructure.Repositories;

namespace Api.Modules.UnitMeasures;

public static class UnitMeasureModule
{
    public static IServiceCollection UnitMeasureServices(
        this IServiceCollection services
    )
    {
        services.AddScoped<IUnitMeasureRepository, UnitMeasureRepository>();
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
        group.MapGetUnitMeasuresByIds();
        group.MapCreateUnitMeasure();
        group.MapUpdateUnitMeasure();
        group.MapDeleteUnitMeasure();

        return group;
    }
}

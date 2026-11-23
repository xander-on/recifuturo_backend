
using Api.Features.UnitMeasures.GetAll;
using Api.UnitMeasures.Features.Create;
// using Microsoft.Extensions.DependencyInjection;

namespace Api.UnitMeasures;

public static class UnitMeasuresModule
{
    public static IServiceCollection AddUnitMeasures(this IServiceCollection services)
    {
        services.AddScoped<CreateUnitMeasureHandler>();
        services.AddScoped<GetAllUnitMeasuresHandler>();
        // services.AddValidatorsFromAssemblyContaining<CreateUnitMeasureValidator>();
        return services;
    }


    public static IEndpointRouteBuilder MapUnitMeasures(this IEndpointRouteBuilder app)
    {
        app.MapCreateUnitMeasure();
        app.MapGetAllUnitMeasures();
        return app;
    }
}
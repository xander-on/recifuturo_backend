using Api.Modules.Auth;
using Api.Modules.Products;
using Api.Modules.Recyclers;
using Api.Modules.Shared;
using Api.Modules.UnitMeasures;

var builder = WebApplication.CreateBuilder(args);

builder.Services.UnitMeasureServices();
builder.Services.RecyclerServices();
builder.Services.ProductServices(builder.Configuration);
builder.Services.SharedServices(builder.Configuration);
builder.Services.AuthServices(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    var allowedOrigins = builder.Configuration
        .GetSection("Cors:AllowedOrigins")
        .Get<string[]>() ?? [];

    options.AddPolicy("Frontend", policy =>
    {
        if (allowedOrigins.Length == 0)
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        else
            policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await AuthModule.SeedAuthAsync(scope.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

app.UseExceptionHandler();

app.SharedEndpoints();
app.ProductEndpoints();
app.UnitMeasureEndpoints();
app.RecyclerEndpoints();
app.AuthEndpoints();

app.Run();

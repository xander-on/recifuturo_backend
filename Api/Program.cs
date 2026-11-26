using Api.Modules.Products;
using Api.Modules.Recyclers;
using Api.Modules.Shared;
using Api.Modules.UnitMeasures;

var builder = WebApplication.CreateBuilder(args);

builder.Services.SharedServices(builder.Configuration);
builder.Services.ProductServices(builder.Configuration);
builder.Services.UnitMeasureServices();
builder.Services.RecyclerServices();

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

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.SharedEndpoints();
app.ProductEndpoints();
app.UnitMeasureEndpoints();
app.RecyclerEndpoints();

app.UseExceptionHandler();
app.Run();

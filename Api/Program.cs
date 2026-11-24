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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.SharedEndpoints();
app.ProductEndpoints();
app.UnitMeasureEndpoints();
app.RecyclerEndpoints();

app.UseExceptionHandler();
app.Run();

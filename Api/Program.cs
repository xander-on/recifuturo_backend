using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence;
using FluentValidation;
using Api.UnitMeasures;
using Api.Products;
using Api.Products.Features.Create;
using Api.Shared.Middlewares;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("SqlServer");
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);

// modulos
builder.Services.AddUnitMeasures();
builder.Services.AddProducts();
builder.Services.AddRecyclers();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();

app.MapUnitMeasures();
app.MapProducts();
app.MapRecyclers();
// app.MapGetAllProducts();


app.Run();

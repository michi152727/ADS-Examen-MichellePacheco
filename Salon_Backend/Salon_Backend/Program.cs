using Salon_Backend.Datos;
using Salon_Backend.Infrastructure;
using Salon_Backend.Logica;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = ValidationResponse.Create);
builder.Services.AddApiConfiguration();

// Registra el DbContext (cadena DefaultConnection de appsettings.json)
builder.Services.AddDatos(builder.Configuration);
builder.Services.AddLogica();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseApiConfiguration();
app.UseCors(ApiConfiguration.CorsPolicy);
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
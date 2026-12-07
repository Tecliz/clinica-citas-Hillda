using ClinicaElBuenPastor.Api.Middleware;
using ClinicaElBuenPastor.Api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Una sola instancia del almacén durante la ejecución de la API.
builder.Services.AddSingleton<AlmacenEnMemoria>();
builder.Services.AddSingleton<IPacienteService, PacienteService>();
builder.Services.AddSingleton<IMedicoService, MedicoService>();
builder.Services.AddSingleton<ICitaService, CitaService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Scalar y OpenAPI solo están disponibles en desarrollo.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();

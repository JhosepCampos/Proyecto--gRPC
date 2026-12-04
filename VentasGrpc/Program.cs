using VentasGrpc.Data;
using VentasGrpc.Repositories;
using VentasGrpc.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ConexionBD>();
builder.Services.AddScoped<IVentaRepository, VentaRepository>();
builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<VentasGrpcService>();
app.MapGet("/", () => "Servidor gRPC de Ventas corriendo...");

app.Run();

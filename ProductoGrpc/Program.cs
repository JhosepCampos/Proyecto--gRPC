using ProductoGrpc.Data;
using ProductoGrpc.Repositories;
using ProductoGrpc.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ConexionBD>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
// Add services to the container.
builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<ProductoGrpcService>();
app.MapGet("/", () => "Servidor gRPC de Producto corriendo...");

app.Run();

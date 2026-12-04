using ProductoGrpc.GrpcServicio;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirReact", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000") // Puertos típicos de React (Vite / CRA)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();

builder.Services.AddGrpcClient<ProductoGrpc.GrpcServicio.ProductoGrpc.ProductoGrpcClient>(options =>
{
    options.Address = new Uri("https://localhost:7008");
})
.ConfigureChannel(o =>
{
    // Amplía el límite de recepción de 4 MB a 20 MB
    o.MaxReceiveMessageSize = 20 * 1024 * 1024;
});

builder.Services.AddGrpcClient<VentasGrpc.GrpcServicio.VentasGrpc.VentasGrpcClient>(options =>
{
    options.Address = new Uri("https://localhost:7116");
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("PermitirReact");

app.UseAuthorization();

app.MapControllers();

app.Run();

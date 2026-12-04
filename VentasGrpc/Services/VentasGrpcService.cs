using Grpc.Core;
using VentasGrpc.Data;
using VentasGrpc.GrpcServicio;
using VentasGrpc.Repositories;

namespace VentasGrpc.Services
{
    public class VentasGrpcService : GrpcServicio.VentasGrpc.VentasGrpcBase
    {
        private readonly IVentaRepository _repo;
        public VentasGrpcService(IVentaRepository repo) => _repo = repo;

        public override Task<VentaResultadoReply> RegistrarVenta(CrearVentaRequest request, ServerCallContext context)
        {
            decimal precio = (decimal)request.PrecioUnitario;
            decimal total = precio * request.Cantidad;

            _repo.Registrar(new VentaEntity
            {
                ProductoId = request.ProductoId,
                NombreProducto = request.NombreProducto,
                Cantidad = request.Cantidad,
                PrecioUnitario = precio,
                Total = total
            });

            return Task.FromResult(new VentaResultadoReply
            {
                Exito = true,
                Mensaje = "Venta registrada exitosamente.",
                TotalPagado = (double)total
            });
        }

        public override Task<ListaVentasReply> ListarVentas(VacioVentaRequest request, ServerCallContext context)
        {
            var reply = new ListaVentasReply();
            foreach (var v in _repo.Listar())
            {
                reply.Ventas.Add(new VentaReply
                {
                    Id = v.Id,
                    ProductoId = v.ProductoId,
                    NombreProducto = v.NombreProducto,
                    Cantidad = v.Cantidad,
                    PrecioUnitario = (double)v.PrecioUnitario,
                    Total = (double)v.Total,
                    Fecha = v.Fecha.ToString("yyyy-MM-dd HH:mm:ss")
                });
            }
            return Task.FromResult(reply);
        }
    }
}

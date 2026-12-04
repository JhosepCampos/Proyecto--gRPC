using Grpc.Core;
using ProductoGrpc.Data;
using ProductoGrpc.GrpcServicio;
using ProductoGrpc.Repositories;  // namespace generado desde el .proto


namespace ProductoGrpc.Services
{
    // Heredamos de la clase base generada automáticamente por gRPC
    public class ProductoGrpcService : GrpcServicio.ProductoGrpc.ProductoGrpcBase
    {
        private readonly IProductoRepository _iProductoRepository;   // ¡misma DI de siempre!

        public ProductoGrpcService(IProductoRepository iProductoRepository) => _iProductoRepository = iProductoRepository;

        // rpc Listar
        public override Task<ListaProductosReply> Listar(
            VacioRequest request, ServerCallContext context)
        {
            var reply = new ListaProductosReply();
            foreach (var p in _iProductoRepository.Listar())
                reply.Productos.Add(new ProductoReply
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Precio = (double)p.Precio
                });
            return Task.FromResult(reply);
        }

        // rpc ObtenerPorId
        public override Task<ProductoReply> ObtenerPorId(
            ProductoIdRequest request, ServerCallContext context)
        {
            var p = _iProductoRepository.ObtenerPorId(request.Id);
            if (p is null)
                throw new RpcException(new Status(StatusCode.NotFound, "Producto no encontrado"));

            return Task.FromResult(new ProductoReply
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = (double)p.Precio
            });
        }

        public override Task<ResultadoReply> Insertar(CrearProductoRequest request, ServerCallContext context)
        {
            var entidad = new ProductoEntity
            {
                Nombre = request.Nombre,
                Precio = (decimal)request.Precio // De double (gRPC) a decimal (BD)
            };

            _iProductoRepository.Insertar(entidad);

            return Task.FromResult(new ResultadoReply
            {
                Exito = true,
                Mensaje = "Producto registrado correctamente."
            });
        }      
        public override Task<ResultadoReply> Actualizar(ProductoReply request, ServerCallContext context)
        {
            var existente = _iProductoRepository.ObtenerPorId(request.Id);
            if (existente is null)
                throw new RpcException(new Status(StatusCode.NotFound, "No se encontró el producto a actualizar"));

            var entidad = new ProductoEntity
            {
                Id = request.Id,
                Nombre = request.Nombre,
                Precio = (decimal)request.Precio
            };

            _iProductoRepository.Actualizar(entidad);

            return Task.FromResult(new ResultadoReply
            {
                Exito = true,
                Mensaje = "Producto actualizado correctamente."
            });
        }      
        public override Task<ResultadoReply> Eliminar(ProductoIdRequest request, ServerCallContext context)
        {
            var existente = _iProductoRepository.ObtenerPorId(request.Id);
            if (existente is null)
                throw new RpcException(new Status(StatusCode.NotFound, "No se encontró el producto a eliminar"));

            _iProductoRepository.Eliminar(request.Id);

            return Task.FromResult(new ResultadoReply
            {
                Exito = true,
                Mensaje = "Producto eliminado correctamente."
            });
        }
    }

}

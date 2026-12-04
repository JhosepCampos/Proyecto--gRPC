using Grpc.Core;
using Microsoft.AspNetCore.Mvc;
using ProductoGrpc.GrpcServicio;
using TiendaWebApi.Dto;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TiendaWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosApiController : ControllerBase
    {
        private readonly ProductoGrpc.GrpcServicio.ProductoGrpc.ProductoGrpcClient _grpcClient;

        // Visual Studio inyecta el cliente gRPC automáticamente
        public ProductosApiController(ProductoGrpc.GrpcServicio.ProductoGrpc.ProductoGrpcClient grpcClient)
        {
            _grpcClient = grpcClient;
        }

        // GET: api/productos
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var respuesta = await _grpcClient.ListarAsync(new VacioRequest());
            return Ok(respuesta.Productos);
        }

        // GET: api/productos/13
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            try
            {
                var producto = await _grpcClient.ObtenerPorIdAsync(new ProductoIdRequest { Id = id });
                return Ok(producto);
            }
            catch (RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
            {
                return NotFound(new { mensaje = ex.Status.Detail });
            }
        }

        [HttpGet("paginado")]
        public async Task<IActionResult> ListarPaginado([FromQuery] int pagina = 1)
        {
            if (pagina < 1) pagina = 1;
            int registrosPorPagina = 10;

            var respuesta = await _grpcClient.ListarAsync(new VacioRequest());
            var listaCompleta = respuesta.Productos.ToList();

            int totalRegistros = listaCompleta.Count;
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

            var itemsPaginados = listaCompleta
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToList();

            var modelo = new PaginacionDto<ProductoReply>
            {
                Items = itemsPaginados,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros
            };

            return Ok(modelo);
        }

        // POST: api/productos
        [HttpPost]
        public async Task<IActionResult> Insertar([FromBody] CrearProductoRequest request)
        {
            var respuesta = await _grpcClient.InsertarAsync(request);
            return StatusCode(201, respuesta);
        }

        // PUT: api/productos/13
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CrearProductoRequest request)
        {
            try
            {
                var respuesta = await _grpcClient.ActualizarAsync(new ProductoReply
                {
                    Id = id,
                    Nombre = request.Nombre,
                    Precio = request.Precio
                });
                return Ok(respuesta);
            }
            catch (RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
            {
                return NotFound(new { mensaje = ex.Status.Detail });
            }
        }

        // DELETE: api/productos/13
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var respuesta = await _grpcClient.EliminarAsync(new ProductoIdRequest { Id = id });
                return Ok(respuesta);
            }
            catch (RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
            {
                return NotFound(new { mensaje = ex.Status.Detail });
            }
        }
    }
}

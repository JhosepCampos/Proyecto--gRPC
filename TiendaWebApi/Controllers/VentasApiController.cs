using Grpc.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductoGrpc.GrpcServicio;
using TiendaWebApi.Dto;
using VentasGrpc.GrpcServicio;

namespace TiendaWebApi.Controllers
{
    public record CompraDto(int ProductoId, int Cantidad);

    [Route("api/[controller]")]
    [ApiController]
    public class VentasApiController : ControllerBase
    {
        private readonly ProductoGrpc.GrpcServicio.ProductoGrpc.ProductoGrpcClient _productoClient;
        private readonly VentasGrpc.GrpcServicio.VentasGrpc.VentasGrpcClient _ventasClient;

        public VentasApiController(
            ProductoGrpc.GrpcServicio.ProductoGrpc.ProductoGrpcClient productoClient,
            VentasGrpc.GrpcServicio.VentasGrpc.VentasGrpcClient ventasClient)
        {
            _productoClient = productoClient;
            _ventasClient = ventasClient;
        }

        // POST: api/Ventas -> Orquesta ProductoGrpc + VentasGrpc
        [HttpPost]
        public async Task<IActionResult> Comprar([FromBody] CompraDto dto)
        {
            try
            {
                // 1. Consulta el precio oficial y nombre en ProductoGrpc
                var prod = await _productoClient.ObtenerPorIdAsync(new ProductoIdRequest { Id = dto.ProductoId });

                // 2. Registra la venta en VentasGrpc
                var resultado = await _ventasClient.RegistrarVentaAsync(new CrearVentaRequest
                {
                    ProductoId = prod.Id,
                    NombreProducto = prod.Nombre,
                    Cantidad = dto.Cantidad,
                    PrecioUnitario = prod.Precio
                });

                return StatusCode(201, resultado);
            }
            catch (RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
            {
                return NotFound(new { mensaje = "El producto seleccionado no existe." });
            }
        }

        // GET: api/Ventas
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var res = await _ventasClient.ListarVentasAsync(new VacioVentaRequest());
            return Ok(res.Ventas);
        }

        [HttpGet("paginado")]
        public async Task<IActionResult> ListarPaginado([FromQuery] int pagina = 1)
        {
            if (pagina < 1) pagina = 1;
            int registrosPorPagina = 10;

            var res = await _ventasClient.ListarVentasAsync(new VacioVentaRequest());
            var listaCompleta = res.Ventas.ToList();

            int totalRegistros = listaCompleta.Count;
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

            var itemsPaginados = listaCompleta
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToList();

            var modelo = new PaginacionDto<VentaReply>
            {
                Items = itemsPaginados,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros
            };

            return Ok(modelo);
        }
    }
}

using ProductoGrpc.Data;

namespace ProductoGrpc.Repositories
{
    public interface IProductoRepository
    {
        List<ProductoEntity> Listar(string? buscar = null);
        List<ProductoEntity> ListarPaginado(int pagina, int tamano, out int total);
        ProductoEntity? ObtenerPorId(int id);
        void Insertar(ProductoEntity p);
        void Actualizar(ProductoEntity p);
        void Eliminar(int id);
        void RegistrarVarios(IEnumerable<ProductoEntity> productos);
    }
}

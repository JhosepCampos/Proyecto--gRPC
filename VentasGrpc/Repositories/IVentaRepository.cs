using VentasGrpc.Data;

namespace VentasGrpc.Repositories
{
    public interface IVentaRepository
    {
        void Registrar(VentaEntity v);
        List<VentaEntity> Listar();
    }
}

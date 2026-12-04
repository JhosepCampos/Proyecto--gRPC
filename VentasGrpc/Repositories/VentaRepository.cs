using Microsoft.Data.SqlClient;
using VentasGrpc.Data;

namespace VentasGrpc.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly ConexionBD _bd;

        public VentaRepository(ConexionBD bd) => _bd = bd;

        public void Registrar(VentaEntity v)
        {
            using var cn = _bd.ObtenerConexion();
            cn.Open();

            const string sql = @"INSERT INTO dbo.Ventas (ProductoId, NombreProducto, Cantidad, PrecioUnitario, Total) 
                                 VALUES (@prodId, @nombre, @cant, @precio, @total)";

            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@prodId", v.ProductoId);
            cmd.Parameters.AddWithValue("@nombre", v.NombreProducto);
            cmd.Parameters.AddWithValue("@cant", v.Cantidad);
            cmd.Parameters.AddWithValue("@precio", v.PrecioUnitario);
            cmd.Parameters.AddWithValue("@total", v.Total);
            cmd.ExecuteNonQuery();
        }

        public List<VentaEntity> Listar()
        {
            var lista = new List<VentaEntity>();

            using var cn = _bd.ObtenerConexion();
            cn.Open();

            const string sql = "SELECT Id, ProductoId, NombreProducto, Cantidad, PrecioUnitario, Total, Fecha FROM dbo.Ventas ORDER BY Id DESC";
            using var cmd = new SqlCommand(sql, cn);
            using var dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new VentaEntity
                {
                    Id = dr.GetInt32(0),
                    ProductoId = dr.GetInt32(1),
                    NombreProducto = dr.GetString(2),
                    Cantidad = dr.GetInt32(3),
                    PrecioUnitario = dr.GetDecimal(4),
                    Total = dr.GetDecimal(5),
                    Fecha = dr.GetDateTime(6)
                });
            }
            return lista;
        }
    }
}

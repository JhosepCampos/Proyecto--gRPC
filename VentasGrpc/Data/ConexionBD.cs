using Microsoft.Data.SqlClient;

namespace VentasGrpc.Data
{
    public class ConexionBD
    {
        private readonly string _cadena;

        public ConexionBD(IConfiguration config)
        {
            _cadena = config.GetConnectionString("VentasBD")!;
        }

        public SqlConnection ObtenerConexion() => new SqlConnection(_cadena);
    }
}
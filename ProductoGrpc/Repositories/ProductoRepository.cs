using Microsoft.Data.SqlClient;
using ProductoGrpc.Data;

namespace ProductoGrpc.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly ConexionBD _bd;

        public ProductoRepository(ConexionBD bd) => _bd = bd;

        // ---------- LEER: DataReader ----------
        public List<ProductoEntity> Listar(string? buscar = null)
        {
            var lista = new List<ProductoEntity>();

            using var cn = _bd.ObtenerConexion();
            cn.Open();

            var sql = "SELECT Id, Nombre, Precio FROM dbo.Productos";
            if (!string.IsNullOrWhiteSpace(buscar))
                sql += " WHERE Nombre LIKE @buscar";
            sql += " ORDER BY Id";

            using var cmd = new SqlCommand(sql, cn);
            if (!string.IsNullOrWhiteSpace(buscar))
                cmd.Parameters.AddWithValue("@buscar", $"%{buscar}%");

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())                         // avanza fila por fila
            {
                lista.Add(new ProductoEntity
                {
                    Id = dr.GetInt32(0),          // columna 0
                    Nombre = dr.GetString(1),         // columna 1
                    Precio = dr.GetDecimal(2)         // columna 2
                });
            }
            return lista;
        }

        // ---------- LEER con PAGINACIÓN ----------
        public List<ProductoEntity> ListarPaginado(int pagina, int tamano, out int total)
        {
            var lista = new List<ProductoEntity>();

            using var cn = _bd.ObtenerConexion();
            cn.Open();

            // 1) total de registros (para calcular las páginas)
            using (var cmdTotal = new SqlCommand("SELECT COUNT(*) FROM dbo.Productos", cn))
                total = (int)cmdTotal.ExecuteScalar();

            // 2) solo la página pedida con OFFSET/FETCH
            const string sql = @"SELECT Id, Nombre, Precio FROM dbo.Productos
                             ORDER BY Id
                             OFFSET @salto ROWS FETCH NEXT @tamano ROWS ONLY";
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@salto", (pagina - 1) * tamano);
            cmd.Parameters.AddWithValue("@tamano", tamano);

            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                lista.Add(new ProductoEntity
                {
                    Id = dr.GetInt32(0),
                    Nombre = dr.GetString(1),
                    Precio = dr.GetDecimal(2)
                });

            return lista;
        }

        public ProductoEntity? ObtenerPorId(int id)
        {
            using var cn = _bd.ObtenerConexion();
            cn.Open();
            using var cmd = new SqlCommand(
                "SELECT Id, Nombre, Precio FROM dbo.Productos WHERE Id = @id", cn);
            cmd.Parameters.AddWithValue("@id", id);

            using var dr = cmd.ExecuteReader();
            if (dr.Read())
                return new ProductoEntity
                {
                    Id = dr.GetInt32(0),
                    Nombre = dr.GetString(1),
                    Precio = dr.GetDecimal(2)
                };
            return null;
        }

        // ---------- ESCRIBIR: Command ----------
        public void Insertar(ProductoEntity p)
        {
            using var cn = _bd.ObtenerConexion();
            cn.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.Productos (Nombre, Precio) VALUES (@nombre, @precio)", cn);
            cmd.Parameters.AddWithValue("@nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@precio", p.Precio);
            cmd.ExecuteNonQuery();                    // para INSERT/UPDATE/DELETE
        }

        public void Actualizar(ProductoEntity p)
        {
            using var cn = _bd.ObtenerConexion();
            cn.Open();
            using var cmd = new SqlCommand(
                "UPDATE dbo.Productos SET Nombre = @nombre, Precio = @precio WHERE Id = @id", cn);
            cmd.Parameters.AddWithValue("@nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@precio", p.Precio);
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var cn = _bd.ObtenerConexion();
            cn.Open();
            using var cmd = new SqlCommand("DELETE FROM dbo.Productos WHERE Id = @id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ---------- TRANSACCIÓN: todo o nada ----------
        public void RegistrarVarios(IEnumerable<ProductoEntity> productos)
        {
            using var cn = _bd.ObtenerConexion();
            cn.Open();
            using SqlTransaction tran = cn.BeginTransaction();
            try
            {
                foreach (var p in productos)
                {
                    using var cmd = new SqlCommand(
                        "INSERT INTO dbo.Productos (Nombre, Precio) VALUES (@n, @p)", cn, tran);
                    cmd.Parameters.AddWithValue("@n", p.Nombre);
                    cmd.Parameters.AddWithValue("@p", p.Precio);
                    cmd.ExecuteNonQuery();
                }
                tran.Commit();     // si todos pasan, se confirman juntos
            }
            catch
            {
                tran.Rollback();   // si uno falla, se deshacen TODOS
                throw;
            }
        }
    }
}
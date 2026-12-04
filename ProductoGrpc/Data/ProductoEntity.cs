using System.ComponentModel.DataAnnotations;

namespace ProductoGrpc.Data
{
    public class ProductoEntity
    {
        public int Id { get; set; }     
        public string Nombre { get; set; } = string.Empty;        
        public decimal Precio { get; set; }
    }
}

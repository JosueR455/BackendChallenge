using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    public class Productos
    {
        [Key]
        public int IdProducto { get; set; }
        public required string NombreProducto { get; set; }
        public decimal PrecioProducto { get; set; }
        public DateTime FechaVencimiento { get;set; }
        public string? Comentario { get; set; }
    }
}

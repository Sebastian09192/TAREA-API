using System.ComponentModel.DataAnnotations;

namespace MiApiSwagger.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Relación uno a muchos
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
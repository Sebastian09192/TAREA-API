using System.ComponentModel.DataAnnotations;

namespace MiApiSwagger.Models.DTOs
{
    public class ProductoUpdateDto
    {
        [Required]
        [StringLength(200)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Descripcion { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Precio { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public bool Activo { get; set; }

        [Required]
        public int CategoriaId { get; set; }
    }
}
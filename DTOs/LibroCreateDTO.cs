using System.ComponentModel.DataAnnotations;

namespace BackendLibrosApi.DTOs
{
    public class LibroCreateDTO
    {
        [Required(ErrorMessage = "El nombre del libro es obligatorio")]
        [StringLength(200)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Autor { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Editorial { get; set; } = string.Empty;

        public int Anio { get; set; }

        [Required]
        [StringLength(50)]
        public string Genero { get; set; } = string.Empty;

        public int CantidadPaginas { get; set; }
    }
}

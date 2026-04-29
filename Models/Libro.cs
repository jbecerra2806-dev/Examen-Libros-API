using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendLibrosApi.Models
{
    [Table("libros")]
    public class Libro
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del libro es obligatorio")]
        [StringLength(200)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("autor")]
        public string Autor { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("editorial")]
        public string Editorial { get; set; } = string.Empty;

        [Column("anio")]
        public int Anio { get; set; }

        [Required]
        [StringLength(50)]
        [Column("genero")]
        public string Genero { get; set; } = string.Empty;

        [Column("cantidadpaginas")]
        public int CantidadPaginas { get; set; }
    }
}

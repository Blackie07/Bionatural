using System.ComponentModel.DataAnnotations;

namespace BioNatural.Models
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        public ICollection<Producto> Productos { get; set; }
    }
}
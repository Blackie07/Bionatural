using System.ComponentModel.DataAnnotations;

namespace BioNatural.Models
{
    public class Proveedor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "El teléfono es requerido")]
        [Phone]
        public string Telefono { get; set; }

        [StringLength(200)]
        public string Direccion { get; set; }

        public ICollection<Producto> Productos { get; set; }
    }
}
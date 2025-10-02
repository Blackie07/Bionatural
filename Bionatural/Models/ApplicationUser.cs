using Microsoft.AspNetCore.Identity;

namespace BioNatural.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string NombreCompleto { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
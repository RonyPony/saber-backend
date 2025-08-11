using System.ComponentModel.DataAnnotations;

namespace saberMas.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        
        [Required]
        [EmailAddress]
        public string CorreoElectronico { get; set; } = string.Empty;
        
        [Required]
        [Phone]
        public string NumeroTelefonico { get; set; } = string.Empty;
        
        [Required]
        public string Clave { get; set; } = string.Empty;
        
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        
        public bool Activo { get; set; } = true;
    }
}

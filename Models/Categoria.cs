using System.ComponentModel.DataAnnotations;

namespace saberMas.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;
        
        [Required]
        public string ImagenBase64 { get; set; } = string.Empty;
        
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        
        public bool Activa { get; set; } = true;
        
        // Relación con preguntas
        public virtual ICollection<Pregunta> Preguntas { get; set; } = new List<Pregunta>();
    }
}

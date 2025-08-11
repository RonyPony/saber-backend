using System.ComponentModel.DataAnnotations;

namespace saberMas.Models
{
    public class Pregunta
    {
        public int Id { get; set; }
        
        [Required]
        public string TextoPregunta { get; set; } = string.Empty;
        
        public int CategoriaId { get; set; }
        public virtual Categoria Categoria { get; set; } = null!;
        
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        
        public bool Activa { get; set; } = true;
        
        // Relación con respuestas
        public virtual ICollection<Respuesta> Respuestas { get; set; } = new List<Respuesta>();
    }
}

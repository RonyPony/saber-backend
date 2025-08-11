using System.ComponentModel.DataAnnotations;

namespace saberMas.Models
{
    public class Respuesta
    {
        public int Id { get; set; }
        
        [Required]
        public string TextoRespuesta { get; set; } = string.Empty;
        
        public int PreguntaId { get; set; }
        public virtual Pregunta Pregunta { get; set; } = null!;
        
        [Required]
        public bool EsCorrecta { get; set; }
        
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        
        public bool Activa { get; set; } = true;
    }
}

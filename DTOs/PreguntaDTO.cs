namespace saberMas.DTOs
{
    public class RespuestaDTO
    {
        public int Id { get; set; }
        public string TextoRespuesta { get; set; } = string.Empty;
        public bool EsCorrecta { get; set; }
    }

    public class PreguntaDTO
    {
        public int Id { get; set; }
        public string TextoPregunta { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public string NombreCategoria { get; set; } = string.Empty;
        public List<RespuestaDTO> Respuestas { get; set; } = new();
    }

    public class PreguntaCrearDTO
    {
        public string TextoPregunta { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public List<RespuestaCrearDTO> Respuestas { get; set; } = new();
    }

    public class RespuestaCrearDTO
    {
        public string TextoRespuesta { get; set; } = string.Empty;
        public bool EsCorrecta { get; set; }
    }
}

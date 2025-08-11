namespace saberMas.DTOs
{
    public class UsuarioRegistroDTO
    {
        public string CorreoElectronico { get; set; } = string.Empty;
        public string NumeroTelefonico { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
    }

    public class UsuarioLoginDTO
    {
        public string CorreoElectronico { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
    }

    public class UsuarioResponseDTO
    {
        public int Id { get; set; }
        public string CorreoElectronico { get; set; } = string.Empty;
        public string NumeroTelefonico { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
    }

    public class LoginResponseDTO
    {
        public string Token { get; set; } = string.Empty;
        public UsuarioResponseDTO Usuario { get; set; } = new();
    }
}

using saberMas.DTOs;

namespace saberMas.Services
{
    public interface IUsuarioService
    {
        Task<LoginResponseDTO> LoginAsync(UsuarioLoginDTO loginDTO);
        Task<UsuarioResponseDTO> RegistrarAsync(UsuarioRegistroDTO registroDTO);
        Task<bool> ExisteUsuarioAsync(string correoElectronico);
    }
}

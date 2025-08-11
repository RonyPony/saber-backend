using saberMas.DTOs;

namespace saberMas.Services
{
    public interface IPreguntaService
    {
        Task<PreguntaDTO?> ObtenerPorIdAsync(int id);
        Task<List<PreguntaDTO>> ObtenerPorCategoriaAsync(int categoriaId);
        Task<PreguntaDTO?> ObtenerAleatoriaPorCategoriaAsync(int categoriaId);
        Task<PreguntaDTO> CrearAsync(PreguntaCrearDTO preguntaDTO);
    }
}

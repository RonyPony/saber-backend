using saberMas.DTOs;

namespace saberMas.Services
{
    public interface ICategoriaService
    {
        Task<List<CategoriaDTO>> ObtenerTodasAsync();
        Task<CategoriaDTO?> ObtenerPorIdAsync(int id);
        Task<CategoriaDTO> CrearAsync(CategoriaCrearDTO categoriaDTO);
    }
}

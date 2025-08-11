using Microsoft.EntityFrameworkCore;
using saberMas.Data;
using saberMas.DTOs;
using saberMas.Models;

namespace saberMas.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ApplicationDbContext _context;

        public CategoriaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CategoriaDTO>> ObtenerTodasAsync()
        {
            var categorias = await _context.Categorias
                .Where(c => c.Activa)
                .Select(c => new CategoriaDTO
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    ImagenBase64 = c.ImagenBase64
                })
                .ToListAsync();

            return categorias;
        }

        public async Task<CategoriaDTO?> ObtenerPorIdAsync(int id)
        {
            var categoria = await _context.Categorias
                .Where(c => c.Id == id && c.Activa)
                .Select(c => new CategoriaDTO
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    ImagenBase64 = c.ImagenBase64
                })
                .FirstOrDefaultAsync();

            return categoria;
        }

        public async Task<CategoriaDTO> CrearAsync(CategoriaCrearDTO categoriaDTO)
        {
            var categoria = new Categoria
            {
                Nombre = categoriaDTO.Nombre,
                ImagenBase64 = categoriaDTO.ImagenBase64,
                FechaCreacion = DateTime.UtcNow,
                Activa = true
            };

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return new CategoriaDTO
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                ImagenBase64 = categoria.ImagenBase64
            };
        }
    }
}

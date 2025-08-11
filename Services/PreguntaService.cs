using Microsoft.EntityFrameworkCore;
using saberMas.Data;
using saberMas.DTOs;
using saberMas.Models;

namespace saberMas.Services
{
    public class PreguntaService : IPreguntaService
    {
        private readonly ApplicationDbContext _context;

        public PreguntaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PreguntaDTO?> ObtenerPorIdAsync(int id)
        {
            var pregunta = await _context.Preguntas
                .Include(p => p.Categoria)
                .Include(p => p.Respuestas.Where(r => r.Activa))
                .Where(p => p.Id == id && p.Activa)
                .Select(p => new PreguntaDTO
                {
                    Id = p.Id,
                    TextoPregunta = p.TextoPregunta,
                    CategoriaId = p.CategoriaId,
                    NombreCategoria = p.Categoria.Nombre,
                    Respuestas = p.Respuestas.Select(r => new RespuestaDTO
                    {
                        Id = r.Id,
                        TextoRespuesta = r.TextoRespuesta,
                        EsCorrecta = r.EsCorrecta
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return pregunta;
        }

        public async Task<List<PreguntaDTO>> ObtenerPorCategoriaAsync(int categoriaId)
        {
            var preguntas = await _context.Preguntas
                .Include(p => p.Categoria)
                .Include(p => p.Respuestas.Where(r => r.Activa))
                .Where(p => p.CategoriaId == categoriaId && p.Activa)
                .Select(p => new PreguntaDTO
                {
                    Id = p.Id,
                    TextoPregunta = p.TextoPregunta,
                    CategoriaId = p.CategoriaId,
                    NombreCategoria = p.Categoria.Nombre,
                    Respuestas = p.Respuestas.Select(r => new RespuestaDTO
                    {
                        Id = r.Id,
                        TextoRespuesta = r.TextoRespuesta,
                        EsCorrecta = r.EsCorrecta
                    }).ToList()
                })
                .ToListAsync();

            return preguntas;
        }

        public async Task<PreguntaDTO?> ObtenerAleatoriaPorCategoriaAsync(int categoriaId)
        {
            var pregunta = await _context.Preguntas
                .Include(p => p.Categoria)
                .Include(p => p.Respuestas.Where(r => r.Activa))
                .Where(p => p.CategoriaId == categoriaId && p.Activa)
                .OrderBy(r => Guid.NewGuid()) // Ordenar aleatoriamente
                .Select(p => new PreguntaDTO
                {
                    Id = p.Id,
                    TextoPregunta = p.TextoPregunta,
                    CategoriaId = p.CategoriaId,
                    NombreCategoria = p.Categoria.Nombre,
                    Respuestas = p.Respuestas.Select(r => new RespuestaDTO
                    {
                        Id = r.Id,
                        TextoRespuesta = r.TextoRespuesta,
                        EsCorrecta = r.EsCorrecta
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return pregunta;
        }

        public async Task<PreguntaDTO> CrearAsync(PreguntaCrearDTO preguntaDTO)
        {
            // Validar que la categoría existe
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == preguntaDTO.CategoriaId && c.Activa);

            if (categoria == null)
            {
                throw new InvalidOperationException("La categoría especificada no existe");
            }

            // Validar que solo haya una respuesta correcta
            if (preguntaDTO.Respuestas.Count(r => r.EsCorrecta) != 1)
            {
                throw new InvalidOperationException("Debe haber exactamente una respuesta correcta");
            }

            var pregunta = new Pregunta
            {
                TextoPregunta = preguntaDTO.TextoPregunta,
                CategoriaId = preguntaDTO.CategoriaId,
                FechaCreacion = DateTime.UtcNow,
                Activa = true
            };

            _context.Preguntas.Add(pregunta);
            await _context.SaveChangesAsync();

            // Crear las respuestas
            var respuestas = preguntaDTO.Respuestas.Select(r => new Respuesta
            {
                TextoRespuesta = r.TextoRespuesta,
                EsCorrecta = r.EsCorrecta,
                PreguntaId = pregunta.Id,
                FechaCreacion = DateTime.UtcNow,
                Activa = true
            }).ToList();

            _context.Respuestas.AddRange(respuestas);
            await _context.SaveChangesAsync();

            return await ObtenerPorIdAsync(pregunta.Id) ?? throw new InvalidOperationException("Error al crear la pregunta");
        }
    }
}

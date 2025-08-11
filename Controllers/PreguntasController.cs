using Microsoft.AspNetCore.Mvc;
using saberMas.DTOs;
using saberMas.Services;

namespace saberMas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PreguntasController : ControllerBase
    {
        private readonly IPreguntaService _preguntaService;

        public PreguntasController(IPreguntaService preguntaService)
        {
            _preguntaService = preguntaService;
        }

        [HttpGet("aleatoria/{categoriaId}")]
        public async Task<ActionResult<PreguntaDTO>> ObtenerAleatoriaPorCategoria(int categoriaId)
        {
            try
            {
                var pregunta = await _preguntaService.ObtenerAleatoriaPorCategoriaAsync(categoriaId);
                if (pregunta == null)
                {
                    return NotFound(new { mensaje = "No se encontraron preguntas para la categoría especificada" });
                }
                return Ok(pregunta);
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PreguntaDTO>> ObtenerPorId(int id)
        {
            try
            {
                var pregunta = await _preguntaService.ObtenerPorIdAsync(id);
                if (pregunta == null)
                {
                    return NotFound(new { mensaje = "pregunta no encontrada" });
                }
                return Ok(pregunta);
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        [HttpGet("categoria/{categoriaId}")]
        public async Task<ActionResult<List<PreguntaDTO>>> ObtenerPorCategoria(int categoriaId)
        {
            try
            {
                var preguntas = await _preguntaService.ObtenerPorCategoriaAsync(categoriaId);
                return Ok(preguntas);
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        [HttpPost]
        public async Task<ActionResult<PreguntaDTO>> Crear(PreguntaCrearDTO preguntaDTO)
        {
            try
            {
                var pregunta = await _preguntaService.CrearAsync(preguntaDTO);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = pregunta.Id }, pregunta);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }
    }
}

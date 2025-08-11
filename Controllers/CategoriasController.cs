using Microsoft.AspNetCore.Mvc;
using saberMas.DTOs;
using saberMas.Services;

namespace saberMas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoriaDTO>>> ObtenerTodas()
        {
            try
            {
                var categorias = await _categoriaService.ObtenerTodasAsync();
                return Ok(categorias);
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaDTO>> ObtenerPorId(int id)
        {
            try
            {
                var categoria = await _categoriaService.ObtenerPorIdAsync(id);
                if (categoria == null)
                {
                    return NotFound(new { mensaje = "Categoría no encontrada" });
                }
                return Ok(categoria);
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        [HttpPost]
        public async Task<ActionResult<CategoriaDTO>> Crear(CategoriaCrearDTO categoriaDTO)
        {
            try
            {
                var categoria = await _categoriaService.CrearAsync(categoriaDTO);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = categoria.Id }, categoria);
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

using Microsoft.AspNetCore.Mvc;
using saberMas.DTOs;
using saberMas.Services;

namespace saberMas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public AuthController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDTO>> Login([FromBody] UsuarioLoginDTO loginDTO)
        {
            try
            {
                var resultado = await _usuarioService.LoginAsync(loginDTO);
                return Ok(resultado);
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

        [HttpPost("registro")]
        public async Task<ActionResult<UsuarioResponseDTO>> Registro([FromBody] UsuarioRegistroDTO registroDTO)
        {
            try
            {
                var resultado = await _usuarioService.RegistrarAsync(registroDTO);
                return CreatedAtAction(nameof(Registro), resultado);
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

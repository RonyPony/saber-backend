using Microsoft.EntityFrameworkCore;
using saberMas.Data;
using saberMas.DTOs;
using saberMas.Helpers;
using saberMas.Models;
using BCrypt.Net;

namespace saberMas.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtHelper _jwtHelper;

        public UsuarioService(ApplicationDbContext context, JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        public async Task<LoginResponseDTO> LoginAsync(UsuarioLoginDTO loginDTO)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.CorreoElectronico == loginDTO.CorreoElectronico && u.Activo);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(loginDTO.Clave, usuario.Clave))
            {
                throw new InvalidOperationException("Credenciales inválidas");
            }

            var token = _jwtHelper.GenerateToken(usuario);

            return new LoginResponseDTO
            {
                Token = token,
                Usuario = new UsuarioResponseDTO
                {
                    Id = usuario.Id,
                    CorreoElectronico = usuario.CorreoElectronico,
                    NumeroTelefonico = usuario.NumeroTelefonico,
                    FechaCreacion = usuario.FechaCreacion
                }
            };
        }

        public async Task<UsuarioResponseDTO> RegistrarAsync(UsuarioRegistroDTO registroDTO)
        {
            if (await ExisteUsuarioAsync(registroDTO.CorreoElectronico))
            {
                throw new InvalidOperationException("El correo electrónico ya está registrado");
            }

            var usuario = new Usuario
            {
                CorreoElectronico = registroDTO.CorreoElectronico,
                NumeroTelefonico = registroDTO.NumeroTelefonico,
                Clave = BCrypt.Net.BCrypt.HashPassword(registroDTO.Clave),
                FechaCreacion = DateTime.UtcNow,
                Activo = true
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return new UsuarioResponseDTO
            {
                Id = usuario.Id,
                CorreoElectronico = usuario.CorreoElectronico,
                NumeroTelefonico = usuario.NumeroTelefonico,
                FechaCreacion = usuario.FechaCreacion
            };
        }

        public async Task<bool> ExisteUsuarioAsync(string correoElectronico)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.CorreoElectronico == correoElectronico);
        }
    }
}

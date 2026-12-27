
using Microsoft.AspNetCore.Mvc;
using SeguridadApi.DTOs;
using SeguridadApi.Services;
using SeguridadApi.Interfaces;

namespace SeguridadApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AuthController:ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("registro")]
        public async Task<IActionResult> Registrar([FromBody] RegistroUsuarioDTO solicitud)
        {
            try
            {
                var idUsuario = await _authService.RegistrarAsync(solicitud);
                return Ok(new { IdUsuario = idUsuario });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] LoginDTO solicitud)
        {
            var resultado = await _authService.LoginAsync(solicitud);
            if (resultado == null)
            {
                return Unauthorized(new { mensaje = "usuario o contraseña invalido revise nuevamente" });
            }
            return Ok(new
            {
                mensaje="autenticacion exitosa!!!",
                resultado.IdUsuario,
                resultado.Nombre,
                resultado.NombreUsuario,
                resultado.Roles,

            });
        }

    }
}

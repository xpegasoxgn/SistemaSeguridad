
using Microsoft.AspNetCore.Mvc;
using SeguridadApi.DTOs;
using SeguridadApi.Services;
using SeguridadApi.Interfaces;
using Microsoft.AspNetCore.Authorization;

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
        [Authorize(Roles ="ADMINISTRADOR")]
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
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] LoginDTO solicitud)
        {
            var resultado = await _authService.LoginAsync(solicitud);
            if (resultado == null)
            {
                return Unauthorized(new { mensaje = "usuario o contraseña invalido revise nuevamente" });
            }
            return Ok(resultado);
        }

    }
}

using Microsoft.IdentityModel.Tokens;
using SeguridadApi.Interfaces;
using SeguridadApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
namespace SeguridadApi.Services
{
    public class JwtService:IJwtService
    {
        private readonly IConfiguration _configuration;
        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public (string Token, DateTime FechaExpiracion) GenerarToken(Usuario usuario, List<string> roles)
        {
            //paso 1 recuperar la clave secreta desde la configuración
            var clave = _configuration["Jwt:Key"]?? throw new ArgumentNullException("No existe la clave secreta ");

            // 2 recuperar configuración de emisor y audiencia
            
            var issuer = _configuration["Jwt:Issuer"] ?? throw new ArgumentNullException("No existe el emisor");
            var audience = _configuration["Jwt:Audience"] ?? throw new ArgumentNullException("No existe la audiencia");
            var minutos = _configuration.GetValue<int>("Jwt:DuracionMinutos");
            // 3 crear la fecha de expiració
            var ahora = DateTime.UtcNow;
            var fechaExpiracion = ahora.AddMinutes(minutos);
            //4 crear los claims del token
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.IdUsuario.ToString()),
                new Claim("name", usuario.NombreUsuario),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
            };
            //5 agregar los rols del usuario como claims
            foreach (var rol in roles)
            {
                claims.Add(new Claim("role", rol));
            }
            //6 crear la llave de seguridad a partir de la clave secreta
            var key= new SymmetricSecurityKey(Convert.FromBase64String(clave));
            //7 configurar la firma digital del token
            var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            //8 contruir el token JWT
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: ahora,
                expires: fechaExpiracion,
                signingCredentials: credenciales
                );
            //9 convertir el jwt a texto
            var tokenGenerado = new JwtSecurityTokenHandler().WriteToken(token);
            //10 retornar los resultados
            return (tokenGenerado, fechaExpiracion);
        }
    }
}

using SeguridadApi.Models;

namespace SeguridadApi.Interfaces
{
    public interface IJwtService
    {
        (string Token,DateTime FechaExpiracion) GenerarToken(Usuario usuario,List<string> roles);
    }
}

using SeguridadApi.DTOs;
namespace SeguridadApi.Interfaces
{
    public interface IAuthService
    {
        Task<int> RegistrarAsync(RegistroUsuarioDTO solicitud);
        Task<LoginResponseDTO?> LoginAsync(LoginDTO solicitud);
    }
}

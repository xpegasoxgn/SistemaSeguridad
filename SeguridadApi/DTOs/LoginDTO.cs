using System.ComponentModel.DataAnnotations;
namespace SeguridadApi.DTOs
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "El usuario es obligatorio")]
        [MaxLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string contraseña { get; set; } = string.Empty;
    }
}

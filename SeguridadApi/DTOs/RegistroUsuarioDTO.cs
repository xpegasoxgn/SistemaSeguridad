using System.ComponentModel.DataAnnotations;

namespace SeguridadApi.DTOs
{
    public class RegistroUsuarioDTO
    {
        [Required(ErrorMessage ="el nombre es obligatorio")]
        [MaxLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "el correo es obligatorio")]
        [EmailAddress(ErrorMessage ="El correo no es válido")]
        [MaxLength(150)]
        public string Correo { get; set; } = string.Empty;




        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [MinLength(12, ErrorMessage = "Mínimo 12 caracteres")]
        [MaxLength(128)]
        public string Contraseña { get; set; } = string.Empty;




    }
}

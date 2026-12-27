namespace SeguridadApi.DTOs
{
    public class LoginResponseDTO
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string NombreUsuario { get; set; }
        public List<string> Roles { get; set; }
        public string Token { get; set; }
        public DateTime FechaExpiracion { get; set; }
    }
}

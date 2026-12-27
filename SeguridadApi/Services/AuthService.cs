using Microsoft.AspNetCore.Identity;
using SeguridadApi.Data;
using SeguridadApi.DTOs;
using SeguridadApi.Interfaces;
using SeguridadApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;


namespace SeguridadApi.Services
{
    public class AuthService:IAuthService
    {
        private readonly SeguridadDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly IJwtService _jwtService;

        public AuthService(SeguridadDbContext context, IPasswordHasher<Usuario> passwordHasher, IJwtService jwtService)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
        }
        public async Task<int> RegistrarAsync(RegistroUsuarioDTO solicitud)
        {
            var nombreUsuario = solicitud.NombreUsuario.Trim();
            var correo = solicitud.Correo.Trim();
            // 1 verificar usuario
            bool existeUsuario= await _context.Set<Usuario>().AnyAsync(u => u.NombreUsuario == nombreUsuario);
            if (existeUsuario)
            {
                throw new Exception("El nombre de usuario ya existe");
            }
            // 2 verificar correo
            bool existeCorreo= await _context.Set<Usuario>().AnyAsync(u => u.Correo == correo);
            if (existeCorreo)
            {
                throw new Exception("El correo ya está registrado");
            }

            // 3 obtener rol inicial
            var rol = await _context.Set<Rol>().FirstOrDefaultAsync(r => r.Nombre == "Estudiante"&& r.Activo);
            if(rol == null)
            {
                throw new Exception("No se encontró el rol Estudiante inicial");
            }
            // 4 contruir la entidad
            var usuario = new Usuario
            {
                Nombre = solicitud.Nombre.Trim(),
                NombreUsuario = nombreUsuario,
                Correo = correo,
                Activo = true,
                FechaRegistro = DateTime.UtcNow
            };
            //5 generar hash de contraseñas
            usuario.PasswordHash = _passwordHasher.HashPassword(usuario, solicitud.Contraseña);
            //6 iniciar transacción
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try { 
                //guardar usuario
                _context.Set<Usuario>().Add(usuario);
                await _context.SaveChangesAsync();
                //asignar rol
                var usuarioRol = new UsuarioRol
                {
                    IdUsuario = usuario.IdUsuario,
                    IdRol = rol.IdRol,
                    FechaAsignacion = DateTime.UtcNow
                };
                _context.Set<UsuarioRol>().Add(usuarioRol);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return  usuario.IdUsuario;
            }
            catch (DbUpdateException ex )
            {
                await transaction.RollbackAsync();

                throw;
            }


        }

        public async Task<LoginResponseDTO?> LoginAsync(LoginDTO solicitud)
        {
            // 1 buscar el usuario
            var usuario = await _context.Set<Usuario>().FirstOrDefaultAsync(u => u.NombreUsuario == solicitud.NombreUsuario.Trim() && u.Activo);

            if (usuario == null)
            {
                return null;
            }
            //2 verificar la contraseña
            var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.PasswordHash, solicitud.contraseña);
            if (resultado == PasswordVerificationResult.Failed)
            {
                return null;
            }
            //3 obtener los roles del usuario
            var roles = await (
                from ur in _context.Set<UsuarioRol>()
                join r in _context.Set<Rol>()
                on ur.IdRol equals r.IdRol
                where ur.IdUsuario==usuario.IdUsuario
                && r.Activo
                select r.Nombre

                ).ToListAsync();

            //3.1 
            var jwt = _jwtService.GenerarToken(usuario, roles);

            //4 contruir respuesta

            return new LoginResponseDTO
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                NombreUsuario = usuario.NombreUsuario,

                Roles = roles,
                Token = jwt.Token,
                FechaExpiracion = jwt.FechaExpiracion

            };







        }



    }
}

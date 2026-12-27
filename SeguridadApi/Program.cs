using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using SeguridadApi.Data;
using SeguridadApi.Models;
using SeguridadApi.Interfaces;
using SeguridadApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);


//registrar controladores
builder.Services.AddControllers();

// Add services to the container.

;
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<SeguridadDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("ConexionSQL"))) ;
//registrar el hash
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<IAuthService,AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();


// recuperar la clave secreta desde la configuración
var clave = builder.Configuration["Jwt:Key"]?? throw new InvalidOperationException("no existe la autenticacion");

//configrar la autenticación JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(option =>
    {
        option.MapInboundClaims = false;
        option.TokenValidationParameters = new TokenValidationParameters
        {
            //validar el emisor
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],//quien emitio el token
            //validar el destinatario
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],//para quien fue generado
            //validar el tiempo de vida
            ValidateLifetime = true,// verifica vigencia
            RequireExpirationTime = true,
            //validar la firma digital
            ValidateIssuerSigningKey=true,// valida la firma digital
            IssuerSigningKey =new SymmetricSecurityKey(Convert.FromBase64String(clave)), 
            //algoritmo permitido para la firma digital
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },//retringe los algoritmos permitidos
            //sin toleracia adicional de expiracion
            ClockSkew = TimeSpan.Zero,// controla la toleracia de tiempos

            //identificar los claims del usuario
            NameClaimType = "name",// identificador del usuario
            RoleClaimType = "role",// identificador del rol
        };
    });
//guarddar la autorizacion
builder.Services.AddAuthorization();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

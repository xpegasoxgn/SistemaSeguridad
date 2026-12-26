using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using SeguridadApi.Data;
using SeguridadApi.Models;
using SeguridadApi.Interfaces;
using SeguridadApi.Services;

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

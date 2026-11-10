using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tickets.Api.Dtos;
using Tickets.Api.Services;
using Tickets.Data.Entities;

namespace Tickets.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    TicketsDbContext db,
    IPasswordHasher<Usuario> hasher,
    TokenService tokens) : ControllerBase
{
    [HttpPost("registro")]
    public async Task<ActionResult> Registro(RegistroDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await db.Usuarios.AnyAsync(u => u.Email == email))
            return Conflict("Ya existe un usuario con ese email.");

        var usuario = new Usuario
        {
            Nombre = dto.Nombre.Trim(),
            Email = email,
            RolId = 1, // Solicitante
            Activo = true,
            PasswordHash = ""
        };
        usuario.PasswordHash = hasher.HashPassword(usuario, dto.Password);

        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, new { usuario.Id });
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginRespuestaDto>> Login(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var usuario = await db.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Email == email);

        var passwordOk = usuario is not null &&
            hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, dto.Password)
                != PasswordVerificationResult.Failed;

        if (usuario is null || !usuario.Activo || !passwordOk)
            return Unauthorized("Email o contraseña incorrectos.");

        var (token, expira) = tokens.Crear(usuario.Id, usuario.Nombre, usuario.Rol.Nombre);
        return new LoginRespuestaDto(token, expira, usuario.Nombre, usuario.Rol.Nombre);
    }
}
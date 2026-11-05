using System.ComponentModel.DataAnnotations;

namespace Tickets.Api.Dtos;

public class RegistroDto
{
    [Required, StringLength(100)] public string Nombre { get; set; } = "";
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    [Required, MinLength(8)] public string Password { get; set; } = "";
}

public class LoginDto
{
    [Required] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public record LoginRespuestaDto(string Token, DateTime Expira, string Nombre, string Rol);
using System.ComponentModel.DataAnnotations;

namespace Tickets.Api.Dtos;

public record TicketListItemDto(
    int Id, string Titulo, string Estado, string Prioridad,
    string Categoria, string Solicitante, string? Tecnico, DateTime FechaCreacion);

public class CrearTicketDto
{
    [Required, StringLength(200)] public string Titulo { get; set; } = "";
    [Required] public string Descripcion { get; set; } = "";
    public int SolicitanteId { get; set; }   // temporal, hasta tener login
    public int CategoriaId { get; set; }
    public byte PrioridadId { get; set; }
}

public record TicketDetalleDto(
    int Id, string Titulo, string Descripcion, string Estado, string Prioridad,
    string Categoria, string Solicitante, string? Tecnico,
    DateTime FechaCreacion, DateTime? FechaCierre);

public class CambiarEstadoDto
{
    public byte EstadoId { get; set; }
}
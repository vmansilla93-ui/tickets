using System.ComponentModel.DataAnnotations;

namespace Tickets.Api.Dtos;

public record TicketListItemDto(
    int Id, string Titulo, string Estado, string Prioridad,
    string Categoria, string Solicitante, string? Tecnico, DateTime FechaCreacion);

public class CrearTicketDto
{
    [Required, StringLength(200)] public string Titulo { get; set; } = "";
    [Required] public string Descripcion { get; set; } = "";
    //public int SolicitanteId { get; set; }   // temporal, hasta tener login - 10/11 dejo comentado porque ya estamos en login y no se va a usar, pero lo dejo por si acaso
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

public record ComentarioDto(
    int Id, string Usuario, string Texto, bool EsInterno, DateTime Fecha);

public class CrearComentarioDto
{
    // public int UsuarioId { get; set; }   // temporal, hasta tener login  - 10/11 dejo comentado porque ya estamos en login y no se va a usar, pero lo dejo por si acaso
    [Required] public string Texto { get; set; } = "";
    public bool EsInterno { get; set; }
}

public class AsignarTecnicoDto
{
    public int TecnicoId { get; set; }
}
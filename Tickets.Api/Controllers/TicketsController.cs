using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tickets.Api.Dtos;
using Tickets.Data.Entities;

namespace Tickets.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController(TicketsDbContext db) : ControllerBase
{
    private int UsuarioActualId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool EsPersonalDeSoporte =>
        User.IsInRole("Tecnico") || User.IsInRole("Admin");

    [HttpGet]
    public async Task<ActionResult<List<TicketListItemDto>>> Listar()
    {
        var usuarioId = UsuarioActualId;
        var verTodos = EsPersonalDeSoporte;

        return await db.Tickets
            .AsNoTracking()
            .Where(t => verTodos || t.SolicitanteId == usuarioId)
            .OrderByDescending(t => t.FechaCreacion)
            .Select(t => new TicketListItemDto(
                t.Id, t.Titulo, t.Estado.Nombre, t.Prioridad.Nombre,
                t.Categoria.Nombre, t.Solicitante.Nombre,
                t.Tecnico != null ? t.Tecnico.Nombre : null,
                t.FechaCreacion))
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult> Crear(CrearTicketDto dto)
    {
        var ticket = new Ticket
        {
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            SolicitanteId = UsuarioActualId,
            CategoriaId = dto.CategoriaId,
            PrioridadId = dto.PrioridadId,
            EstadoId = 1 // Abierto
        };

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();

        return Created($"/api/tickets/{ticket.Id}", new { ticket.Id });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketDetalleDto>> Obtener(int id)
    {
        var usuarioId = UsuarioActualId;
        var verTodos = EsPersonalDeSoporte;

        var ticket = await db.Tickets
            .AsNoTracking()
            .Where(t => t.Id == id && (verTodos || t.SolicitanteId == usuarioId))
            .Select(t => new TicketDetalleDto(
                t.Id, t.Titulo, t.Descripcion, t.Estado.Nombre, t.Prioridad.Nombre,
                t.Categoria.Nombre, t.Solicitante.Nombre,
                t.Tecnico != null ? t.Tecnico.Nombre : null,
                t.FechaCreacion, t.FechaCierre))
            .FirstOrDefaultAsync();

        if (ticket is null)
            return NotFound();

        return ticket;
    }

    [Authorize(Roles = "Tecnico,Admin")]
    [HttpPatch("{id:int}/estado")]
    public async Task<ActionResult> CambiarEstado(int id, CambiarEstadoDto dto)
    {
        var estadoExiste = await db.Estados.AnyAsync(e => e.Id == dto.EstadoId);
        if (!estadoExiste)
            return BadRequest("El estado indicado no existe.");

        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null)
            return NotFound();

        ticket.EstadoId = dto.EstadoId;
        ticket.FechaCierre = dto.EstadoId == 4 ? DateTime.UtcNow : null;

        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("{id:int}/comentarios")]
    public async Task<ActionResult<List<ComentarioDto>>> ListarComentarios(int id)
    {
        var usuarioId = UsuarioActualId;
        var verTodos = EsPersonalDeSoporte;

        var ticketVisible = await db.Tickets
            .AnyAsync(t => t.Id == id && (verTodos || t.SolicitanteId == usuarioId));
        if (!ticketVisible)
            return NotFound();

        return await db.Comentarios
            .AsNoTracking()
            .Where(c => c.TicketId == id && (verTodos || !c.EsInterno))
            .OrderBy(c => c.Fecha)
            .Select(c => new ComentarioDto(
                c.Id, c.Usuario.Nombre, c.Texto, c.EsInterno, c.Fecha))
            .ToListAsync();
    }

    [HttpPost("{id:int}/comentarios")]
    public async Task<ActionResult> AgregarComentario(int id, CrearComentarioDto dto)
    {
        var usuarioId = UsuarioActualId;
        var verTodos = EsPersonalDeSoporte;

        if (dto.EsInterno && !verTodos)
            return Forbid();

        var ticketVisible = await db.Tickets
            .AnyAsync(t => t.Id == id && (verTodos || t.SolicitanteId == usuarioId));
        if (!ticketVisible)
            return NotFound();

        var comentario = new Comentario
        {
            TicketId = id,
            UsuarioId = usuarioId,
            Texto = dto.Texto,
            EsInterno = dto.EsInterno
        };

        db.Comentarios.Add(comentario);
        await db.SaveChangesAsync();

        return Created($"/api/tickets/{id}/comentarios", new { comentario.Id });
    }

    [Authorize(Roles = "Tecnico,Admin")]
    [HttpPatch("{id:int}/tecnico")]
    public async Task<ActionResult> AsignarTecnico(int id, AsignarTecnicoDto dto)
    {
        var tecnico = await db.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == dto.TecnicoId);

        if (tecnico is null || tecnico.RolId != 2 || !tecnico.Activo)
            return BadRequest("El usuario indicado no es un técnico activo.");

        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null)
            return NotFound();

        ticket.TecnicoId = dto.TecnicoId;
        await db.SaveChangesAsync();

        return NoContent();
    }
}
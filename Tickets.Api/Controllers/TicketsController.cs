using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tickets.Api.Dtos;
using Tickets.Data.Entities;

namespace Tickets.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController(TicketsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TicketListItemDto>>> Listar()
    {
        return await db.Tickets
            .AsNoTracking()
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
            SolicitanteId = dto.SolicitanteId,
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
        var ticket = await db.Tickets
            .AsNoTracking()
            .Where(t => t.Id == id)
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
}
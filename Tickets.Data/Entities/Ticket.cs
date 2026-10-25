using System;
using System.Collections.Generic;

namespace Tickets.Data.Entities;

public partial class Ticket
{
    public int Id { get; set; }

    public string Titulo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int SolicitanteId { get; set; }

    public int? TecnicoId { get; set; }

    public int CategoriaId { get; set; }

    public byte PrioridadId { get; set; }

    public byte EstadoId { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaCierre { get; set; }

    public virtual Categoria Categoria { get; set; } = null!;

    public virtual ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();

    public virtual Estado Estado { get; set; } = null!;

    public virtual Prioridade Prioridad { get; set; } = null!;

    public virtual Usuario Solicitante { get; set; } = null!;

    public virtual Usuario? Tecnico { get; set; }
}

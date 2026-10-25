using System;
using System.Collections.Generic;

namespace Tickets.Data.Entities;

public partial class Usuario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public byte RolId { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaAlta { get; set; }

    public virtual ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();

    public virtual Role Rol { get; set; } = null!;

    public virtual ICollection<Ticket> TicketSolicitantes { get; set; } = new List<Ticket>();

    public virtual ICollection<Ticket> TicketTecnicos { get; set; } = new List<Ticket>();
}

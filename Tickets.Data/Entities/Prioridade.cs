using System;
using System.Collections.Generic;

namespace Tickets.Data.Entities;

public partial class Prioridade
{
    public byte Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}

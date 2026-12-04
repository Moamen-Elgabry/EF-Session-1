using System;
using System.Collections.Generic;

namespace EF_Event_Management_System_Data.Models;

public partial class Attendee
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}

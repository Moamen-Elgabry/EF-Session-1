using System;
using System.Collections.Generic;

namespace EF_Event_Management_System_Data.Models;

public partial class Ticket
{
    public int Id { get; set; }

    public decimal? Price { get; set; }

    public int? EventId { get; set; }

    public int? AttendeeId { get; set; }

    public DateTime? CheckedIn { get; set; }

    public string? IsSold { get; set; }

    public virtual Attendee? Attendee { get; set; }

    public virtual Event? Event { get; set; }
}

using System;
using System.Collections.Generic;

namespace EF_Event_Management_System_Data.Models;

public partial class Event
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public DateTime? EventDate { get; set; }

    public int? OrganizerId { get; set; }

    public int? VenuesId { get; set; }

    public virtual Organizer? Organizer { get; set; }

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public virtual Venue? Venues { get; set; }
}

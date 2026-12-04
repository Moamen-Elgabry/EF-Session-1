using System;
using System.Collections.Generic;

namespace EF_Event_Management_System_Data.Models;

public partial class Organizer
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string ContactEmail { get; set; } = null!;

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();
}

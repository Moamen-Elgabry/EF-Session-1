using System;
using System.Collections.Generic;

namespace EF_Event_Management_System_Data.Models;

public partial class Venue
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Location { get; set; } = null!;

    public int? Capacity { get; set; }

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();
}

using EF_Event_Management_System_Data.Models;

namespace EF_Event_Management_System_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int organizerId = 1;
            int eventId = 1;

            using (var context = new EventManagementSystemContext())
            {
                var events = context.Organizers.Where(o => o.Id == organizerId).Select(o => o.Events);

                var attendees = context.Tickets.Where(t=> t.AttendeeId == eventId ).Select(t => t.Attendee);

                var totalRevenuePerEvent = context.Events.Select(e => new
                {
                    Event = e,
                   TotalRevenue = e.Tickets.Sum(t => t.Price)
                });

                var attendeesNumPerEvent = context.Events.Select(e => new
                {
                    Event = e,
                    TotalAttendeesNum = e.Tickets.Count(t => t.CheckedIn != null)
                });

                var upcomingEvents = context.Events.Where(e => e.EventDate > DateTime.Now).OrderBy(e => e.EventDate);


                var notCheckedInAttendees = context.Attendees.Where(a => a.Tickets.Any(t => t.CheckedIn != null));

                var mostAttendedEvents = context.Events.OrderByDescending(e => e.Tickets.Count(t => t.CheckedIn != null)).ThenBy(e => e.Id).Take(3);

                var eventsFullInfo = context.Events.Join(
                    context.Organizers,
                    e => e.OrganizerId,
                    o => o.Id,
                    (e, o) => new
                    {
                        e, o
                    }
                    ).Join(
                    context.Venues,
                    x => x.e.VenuesId,
                    v => v.Id,
                    (x, v) => new
                    {
                        x.e,
                        x.o,
                        v
                    }
                    );


                var attendeesWithMultipleEvents = context.Attendees.Where(a => a.Tickets.Select(t => t.EventId).Distinct().Count() > 1);



                var fullyBookedEvents = context.Events.Where(e => e.Tickets.Count(t => t.IsSold == "Y") == 0);
                    

            }
        

        }
    }
}

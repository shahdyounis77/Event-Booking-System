using ProjectEventBooking.Models;

namespace ProjectEventBooking.ViewModels
{
    public class EventDetailsVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string OrganizerName { get; set; } = string.Empty;
        public bool UserHasBooked { get; set; }
    }
}
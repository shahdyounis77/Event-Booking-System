using System.ComponentModel.DataAnnotations;

namespace ProjectEventBooking.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required, DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required, StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string OrganizerName { get; set; } = string.Empty;

        public ICollection<Booking>? Bookings { get; set; }
    }
}
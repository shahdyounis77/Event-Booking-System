using System.ComponentModel.DataAnnotations;

namespace ProjectEventBooking.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Password { get; set; } = string.Empty;
    }
}
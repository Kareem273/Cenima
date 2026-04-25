using System.ComponentModel.DataAnnotations;

namespace Cenima.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Name { get; set; }
        [MaxLength(11),MinLength(11)]
        public string Phone { get; set; }
        public List<Booking> ?Bookings { get; set; }
    }
}

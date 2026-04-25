using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cenima.Models
{
    public class Booking
    {
        [Key]
        public int BookId { get; set; }

        public DateTime DOB { get; set; }

        public int NOS { get; set; }

        [ForeignKey("UserId")]

        public int? UserId { get; set; }

        public User ?User { get; set; }
        [ForeignKey("ShowTimeId")]
        public int ?ShowTimeId { get; set; }
        public ShowTime ?Showtime { get; set; }

    }
}

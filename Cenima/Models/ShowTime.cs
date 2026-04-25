using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cenima.Models
{
    public class ShowTime
    {
        [Key]
        public int ShowTimeId { get; set; }
        public DateTime StartTime { get; set; }

        [ForeignKey("MovieId")]
        public int? MovieId { get; set; }

        public Movie? Movie { get; set; }
        [ForeignKey("HallId")]
        public int ?HallId { get; set; }
        public Hall ? Hall { get; set; }

        public List<Booking>?Books { get; set; }

    }
}

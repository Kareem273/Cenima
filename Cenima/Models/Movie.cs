using System.ComponentModel.DataAnnotations;

namespace Cenima.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        public string Title { get; set; }

        public string Genre { get; set; }

        public double Duration { get; set; }
        public DateOnly YOR { get; set; }

        public List<ShowTime> ?ShowTimes { get; set; }  
    }
}

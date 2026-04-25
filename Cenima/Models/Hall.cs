using System.ComponentModel.DataAnnotations;

namespace Cenima.Models
{
    public class Hall
    {
        [Key]
        public int HAllId { get; set; }

        public string Name { get; set; }

        public int Capacity { get; set; }
        public List<ShowTime>? ShowTimes { get; set; }
    }
}

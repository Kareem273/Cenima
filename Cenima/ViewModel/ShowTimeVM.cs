using System.ComponentModel.DataAnnotations.Schema;
using Cenima.Models;

namespace Cenima.ViewModel
{
    public class ShowTimeVM
    {
        public int ShowTimeId { get; set; }
        public DateTime StartTime { get; set; }

        public int? MovieId { get; set; }

        public List<Movie> ?Movies { get; set; }
        public int? HallId { get; set; }
        public List<Hall> ?Halls { get; set; }
    }
}

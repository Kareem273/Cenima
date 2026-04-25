using System.ComponentModel.DataAnnotations.Schema;
using Cenima.Models;

namespace Cenima.ViewModel
{
    public class BookingVM
    {
        public int BookId { get; set; }

        public DateTime DOB { get; set; }

        public int NOS { get; set; }

       

        public int? UserId { get; set; }

        public List<User>?Users { get; set; }
       
        public int? ShowTimeId { get; set; }
        public List<ShowTime> shows { get; set; }
    }
}

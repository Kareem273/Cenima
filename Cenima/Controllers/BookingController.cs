using Cenima.Models;
using Cenima.Repo.Interface;
using Cenima.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Cenima.Controllers
{
    public class BookingController : Controller
    {
        readonly IUser user;
        readonly IBooking booking;
        readonly IShowTime showTime;

        public BookingController(IUser user, IBooking booking, IShowTime showTime)
        {
            this.user = user;
            this.booking = booking;
            this.showTime = showTime;
        }
        public IActionResult Index()
        {
            var r=booking.GetAll();
            return View(r);
        }

        public IActionResult Add()
        {
            var vm = new BookingVM()
            {
                Users= user.GetAll(),
                shows=showTime.GetAll(),
            };
            return View(vm);
        }

        [HttpPost]

        public IActionResult Add(BookingVM vm)
        {
            var book = new Booking()
            {
                NOS = vm.NOS,
                DOB = vm.DOB,
                UserId = vm.UserId,
                ShowTimeId=vm.ShowTimeId,

            };
            booking.Add(book);
            booking.SaveChanges();
            return RedirectToAction("Index");
        }


        public IActionResult Edit(int id)
        {
            var b = booking.GetById(id);

            var vm = new BookingVM()
            {
                BookId=b.BookId,
                NOS=b.NOS,
                DOB=b.DOB,
                UserId=b.UserId,
                ShowTimeId=b.ShowTimeId,

                Users = user.GetAll(),
                shows = showTime.GetAll(),
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Edit(BookingVM b)
        {


            var vm = new Booking()
            {
                BookId = b.BookId,
                NOS = b.NOS,
                DOB = b.DOB,
                UserId = b.UserId,
                ShowTimeId = b.ShowTimeId,


            };
            booking.Update(vm);
            booking.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            booking.Delete(id);
            booking.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

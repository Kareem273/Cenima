using Cenima.Models;
using Cenima.Repo.Interface;
using Cenima.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Cenima.Controllers
{
    public class ShowTimeController : Controller
    {
        readonly IShowTime repo;
        readonly IMovie movie;
        readonly IHall hall;
        public IActionResult Index()
        {
            var r  = repo .GetAll();
            return View(r);
        }

        public IActionResult Add()
        {
            var r = new ShowTimeVM()
            {
                Halls = hall.GetAll(),
                Movies = movie.GetAll("")
            };

            return View(r);
        }

        [HttpPost]
        public IActionResult Add(ShowTimeVM mv)
        {
            var r = new ShowTime()
            {
                ShowTimeId = mv.ShowTimeId,
                StartTime = mv.StartTime,
                HallId = mv.HallId,
                MovieId = mv.MovieId,
            };

            repo .Add(r);
            repo.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var r  = repo.GetById(id);

            var s = new ShowTimeVM()
            {
                ShowTimeId = r.ShowTimeId,
                StartTime = r.StartTime,
                HallId = r.HallId,
                MovieId = r.MovieId,
                Halls = hall.GetAll(),
                Movies = movie.GetAll("")
            };
            return View(s);
        }

        [HttpPost]
        public IActionResult Edit(ShowTimeVM mv)
        {
            var r = new ShowTime()
            {
                ShowTimeId = mv.ShowTimeId,
                StartTime = mv.StartTime,
                HallId = mv.HallId,
                MovieId = mv.MovieId,
            };
            repo .Update(r);
            repo.SaveChanges();
            return RedirectToRoute("Index");

        }


    }
}

using Cenima.Models;
using Cenima.Repo.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Identity.Client;

namespace Cenima.Controllers
{
    public class MovieController : Controller
    {
        readonly IMovie repo;
        public MovieController(IMovie repo) 
        {
            this.repo = repo;
        }
        public IActionResult Index(string ? name)
        {
            var movie = repo.GetAll(name);
            return View(movie);
        }

        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Movie movie)
        {
            repo.Add(movie);
            repo.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int Id)
        {
            var r = repo.GetById(Id);
            return View(r);
        }

        [HttpPost]
        public IActionResult Edit(Movie user)
        {
            repo.Update(user);
            repo.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int Id)
        {
            repo.Delete(Id);
            repo.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}

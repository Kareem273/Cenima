using Cenima.Models;
using Cenima.Repo.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Cenima.Controllers
{
    public class UserController : Controller
    {
        readonly IUser userr;
        public UserController(IUser userr)
        {
            this.userr = userr;
        }
        public IActionResult Index()
        {
            var data = userr.GetAll();
            return View(data);
        }


        public IActionResult Add()
        {

            return View();
        }

        [HttpPost]

        public IActionResult Add(User user)
        {
            userr.Add(user);
            userr.SaveChanges();
            return RedirectToAction("Index");

        }


        public IActionResult Edit(int id)
        {
            var r = userr.GetById(id);
            return View(r);
        }
        [HttpPost]
        public IActionResult Edit(User user)
        {
            userr.Update(user);
            userr.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            userr.Delete(id);
            userr.SaveChanges();
            return RedirectToAction("Index");


        }
    }
}

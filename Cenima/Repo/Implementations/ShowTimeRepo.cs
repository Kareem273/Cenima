using Cenima.Models;
using Cenima.Repo.Interface;

namespace Cenima.Repo.Implementations
{
    public class ShowTimeRepo:IShowTime
    {
        readonly AppDbContext db;
        public ShowTimeRepo(AppDbContext db)
        {
         this .db = db;   
        }

        public void Add(ShowTime show)
        {
            db.Shows.Add(show);
        }

        public void Delete(int id)
        {
            var r = GetById(id);
        }

        public List<ShowTime> GetAll()
        {
            return db.Shows.ToList();
        }

        public ShowTime GetById(int id)
        {
            return db.Shows.Find(id);
        }

        public void SaveChanges()
        {
            db.SaveChanges();
        }

        public void Update(ShowTime show)
        {
            db.Shows.Update(show);
        }
    }
}

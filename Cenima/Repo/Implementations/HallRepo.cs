using Cenima.Models;
using Cenima.Repo.Interface;

namespace Cenima.Repo.Implementations
{
    public class HallRepo:IHall
    {
        readonly AppDbContext db;
        public HallRepo(AppDbContext db)
        {
            this.db = db;
        }

        public void Add(Hall user)
        {
           db.Halls.Add(user);
        }

        public void Delete(int id)
        {
            var r= GetById(id);
            db.Halls.Remove(r);
        }

        public List<Hall> GetAll()
        {
            return db.Halls.ToList ();
        }

        public Hall GetById(int id)
        {
            return db.Halls.Find(id);
        }

        public void SaveChanges()
        {
            db.SaveChanges();
        }

        public void Update(Hall user)
        {
            db.Halls.Update(user);
        }
    }
}

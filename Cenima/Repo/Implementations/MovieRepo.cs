using Cenima.Models;
using Cenima.Repo.Interface;

namespace Cenima.Repo.Implementations
{
    public class MovieRepo:IMovie
    {
        readonly AppDbContext db;
        public MovieRepo(AppDbContext db)
        {
            this.db = db;
        }

        public void Add(Movie user)
        {
            db.Movies.Add(user);
        }

        public void Delete(int id)
        {
            var r= GetById(id);
            db.Movies.Remove(r);
        }

        public List<Movie> GetAll(string ?name)
        {
            var list = db.Movies.AsQueryable();
            if(string.IsNullOrEmpty(name))
            {
                list  = db.Movies.Where(a=>a.Title.Contains(name));
            }
            return list.ToList();


        }

        public Movie GetById(int id)
        {
            return db.Movies.Find(id);
        }

        public void SaveChanges()
        {
            db.SaveChanges();
        }

        public void Update(Movie user)
        {
            db.Movies.Update(user);
        }
    }
}

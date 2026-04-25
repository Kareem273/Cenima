using Cenima.Models;

namespace Cenima.Repo.Interface
{
    public interface IMovie
    {
        public List<Movie> GetAll(string ? name);

        public Movie GetById(int id);

        public void Add(Movie user);

        public void Update(Movie user);

        public void Delete(int id);

        public void SaveChanges();
    }
}

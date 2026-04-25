using Cenima.Models;

namespace Cenima.Repo.Interface
{
    public interface IShowTime
    {
        public List<ShowTime> GetAll();

        public ShowTime GetById(int id);

        public void Add(ShowTime show);

        public void Update(ShowTime show);

        public void Delete(int id);

        public void SaveChanges();
    }
}

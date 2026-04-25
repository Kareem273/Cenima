using Cenima.Models;

namespace Cenima.Repo.Interface
{
    public interface IHall
    {
        public List<Hall> GetAll();

        public Hall GetById(int id);

        public void Add(Hall user);

        public void Update(Hall user);

        public void Delete(int id);

        public void SaveChanges();
    }
}

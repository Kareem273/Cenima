using Cenima.Models;

namespace Cenima.Repo.Interface
{
    public interface IBooking
    {
        public List<Booking> GetAll();

        public Booking GetById(int id);

        public void Add(Booking user);

        public void Update(Booking user);

        public void Delete(int id);

        public void SaveChanges();
    }
}

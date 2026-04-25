using Cenima.Models;
using Cenima.Repo.Interface;

namespace Cenima.Repo.Implementations
{
    public class BookingRepo:IBooking
    {
        readonly AppDbContext db;
        public BookingRepo(AppDbContext db)
        {
            this.db = db;
        }

        public void Add(Booking user)
        {
            db.Bookings.Add(user);
        }

        public void Delete(int id)
        {
            var r = GetById(id);
            db.Bookings.Remove(r);
        }

        public List<Booking> GetAll()
        {
            return db.Bookings.ToList();
        }

        public Booking GetById(int id)
        {
            return db.Bookings.Find(id);
        }

        public void SaveChanges()
        {
            db.SaveChanges();
        }

        public void Update(Booking user)
        {
            db.Bookings.Update(user);
        }
    }
}

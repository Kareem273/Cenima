using Cenima.Models;
using Cenima.Repo.Interface;

namespace Cenima.Repo.Implementations
{
    public class UserRepo:IUser
    {
        readonly AppDbContext db;

        public UserRepo(AppDbContext db)
        {
            this.db = db;
        }

        public void Add(User user)
        {
            db.Users.Add(user);
        }

        public void Delete(int id)
        {
            var u = GetById(id);
        }

        public List<User> GetAll()
        {
            return db.Users.ToList();
        }

        public User GetById(int id)
        {
            return db.Users.Find(id);
        }

        public void SaveChanges()
        {
            db.SaveChanges();
        }

        public void Update(User user)
        {
            db.Users.Update(user);
        }
    }
}

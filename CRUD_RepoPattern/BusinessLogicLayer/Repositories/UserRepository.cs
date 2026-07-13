using BusinessLogicLayer.Models;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDb _context;

        public UserRepository(AppDb context)
        {
            _context = context;
        }

        public IEnumerable<Users> GetAllUsers() => _context.Users.ToList();

        public Users GetUserById(int id) => _context.Users.Find(id);

        public void AddUser(Users user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void UpdateUser(Users user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }

        public void DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }
    }
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DAL
{
    public class UserDAL
    {
        private readonly Exer2DbContext _context;
        public UserDAL()
        {
            _context = new Exer2DbContext();
        }

        public Boolean isValidUser(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            return user != null;
        }
    }
}
using System;
using System.Data;
using DAL;

namespace BLL
{
    public class UserBLL
    {
        private readonly UserDAL _userDal;
        public UserBLL()
        {
            _userDal = new UserDAL();
        }

        public Boolean isValidUser(string username, string password)
        {
            return _userDal.isValidUser(username, password);
        }
    }
}
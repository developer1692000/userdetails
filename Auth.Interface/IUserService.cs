using Auth.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auth.Interface
{
    public interface IUserService
    {
        bool Register(User user);
        User Login(string email, string password);
        List<UserDetails> GetUserDetails(int? id);
    }
}

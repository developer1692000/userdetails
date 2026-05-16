using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Auth.Models;

namespace Auth.Interface
{
    public interface IUserRepository
    {
        bool Register(User user);

        User Login(string email, string password);
        List<UserDetails> GetUserDetails(int? id);
    }
}

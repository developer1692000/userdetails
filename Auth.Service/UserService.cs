using Auth.Interface;
using Auth.Models;

namespace Auth.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public bool Register(User user)
        {
            return _repository.Register(user);
        }

        public User Login(string email, string password)
        {
            return _repository.Login(email, password);
        }
        public List<UserDetails> GetUserDetails(int? id)
        {
            return _repository.GetUserDetails(id);
        }
    }
}
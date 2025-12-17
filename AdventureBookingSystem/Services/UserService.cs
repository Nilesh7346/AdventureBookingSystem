using AdventureBookingSystem.Services.IServices;
using Domain.Models;
using Infrastructure.Interfaces;

namespace AdventureBookingSystem.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Guid> RegisterAsync(string name, string email)
        {
            var user = new User(name, email);
            await _userRepository.AddAsync(user);
            return user.Id;
        }
    }

}

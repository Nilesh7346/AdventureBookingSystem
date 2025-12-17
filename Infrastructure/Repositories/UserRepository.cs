using Domain.Models;
using Infrastructure.Entities;
using Infrastructure.Interfaces;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AdventureDbContext _context;

        public UserRepository(AdventureDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(User user)
        {
            var entity = new UserEntity
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };

            _context.Users.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            var entity = await _context.Users.FindAsync(id);
            if (entity == null) return null;

            return new User(entity.Name, entity.Email);
        }
    }

}

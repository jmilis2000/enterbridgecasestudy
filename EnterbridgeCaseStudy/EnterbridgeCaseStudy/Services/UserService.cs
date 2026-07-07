using EnterbridgeCaseStudy.Data;
using Microsoft.EntityFrameworkCore;

namespace EnterbridgeCaseStudy.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetUser(string name)
        {
            var attempt = await _context.Users
                .FirstOrDefaultAsync(f => f.Name == name);

            if (attempt == null)
            {
                throw new Exception("User not found.");
            }

            return attempt;
        }

        public async Task<User> CreateUser(string name, int accessLevel)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(f => f.Name == name);

            if (existingUser != null)
            {
                throw new Exception("User already exists.");
            }
            var user = new User
            {
                Name = name,
                AccessLevel = accessLevel
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public bool CanRejectOrders(User user)
        {
            return user.AccessLevel == 0;
        }

    }
}


using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WorkSphere.API.Models;

namespace WorkSphere.API.Data
{
    public class DbInitializer
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public DbInitializer(
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task SeedAdminAsync()
        {
            bool adminExists = await _context.Users
                .AnyAsync(u => u.Role == "Administrator");

            if (adminExists)
                return;

            string? adminPassword =
                _configuration["Admin:Password"];

            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Admin password is not configured."
                );
            }

            var admin = new User
            {
                FullName = "System Administrator",
                Email = "admin@worksphere.com",
                Role = "Administrator",
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            admin.PasswordHash = _passwordHasher.HashPassword(
                admin,
                adminPassword
            );

            _context.Users.Add(admin);

            await _context.SaveChangesAsync();
        }
    }
}

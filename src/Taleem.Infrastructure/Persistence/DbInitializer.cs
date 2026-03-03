using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Taleem.Domain.Entities;
using Taleem.Domain.Entities.Common;

namespace Taleem.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaleemDbContext>();

        try
        {
            Console.WriteLine("--> [Taleem] Checking database seeding...");
            
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            var adminEmail = "admin@taleem.com";
            var existingAdmin = await context.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);

            if (existingAdmin == null)
            {
                Console.WriteLine($"--> [Taleem] Seeding NEW Admin user: {adminEmail}");
                var adminUser = CreateUser("Admin", "Admin", adminEmail, "AdminPassword123!", UserRole.Admin);
                
                context.Users.Add(adminUser);
                await context.SaveChangesAsync();
                Console.WriteLine("--> [Taleem] Admin user seeded successfully.");
            }
            else
            {
                Console.WriteLine($"--> [Taleem] Admin user '{adminEmail}' already exists. FORCING password reset to ensure correct hash.");
                
                using var hmac = new HMACSHA512();
                existingAdmin.PasswordHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes("AdminPassword123!")));
                existingAdmin.PasswordSalt = Convert.ToBase64String(hmac.Key);
                existingAdmin.Role = UserRole.Admin; // Ensure role is correct too
                existingAdmin.UpdatedAt = DateTime.UtcNow;

                await context.SaveChangesAsync();
                Console.WriteLine("--> [Taleem] Admin user password reset successfully.");
            }

            // Diagnostic: Count users
            var userCount = await context.Users.CountAsync();
            Console.WriteLine($"--> [Taleem] Total users in database: {userCount}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"--> [Taleem] ERROR during seeding: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"--> [Taleem] INNER ERROR: {ex.InnerException.Message}");
            }
        }
    }

    private static User CreateUser(string firstName, string lastName, string email, string password, UserRole role)
    {
        using var hmac = new HMACSHA512();
        
        return new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PasswordHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password))),
            PasswordSalt = Convert.ToBase64String(hmac.Key),
            Role = role,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}

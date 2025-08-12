using EventManagement.Models;

namespace EventManagement.Data
{
    public static class SeedData
    {
        public static void EnsureSeedData(AppDbContext db)
        {
            if (!db.Users.Any(u => u.Username == "admin"))
            {
                var admin = new User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = "Admin"
                };
                db.Users.Add(admin);
                db.SaveChanges();
            }
        }
    }
}
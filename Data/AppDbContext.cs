using Microsoft.EntityFrameworkCore;

namespace RegistrationAPI.Data
{
    public sealed class AppDbContext(DbContextOptions options) : DbContext(options)
    {
     
        public DbSet<UserRegistration> UserRegistration { get; set; }
    }
}

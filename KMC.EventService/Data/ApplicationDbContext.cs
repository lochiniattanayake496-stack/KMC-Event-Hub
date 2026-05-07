using Microsoft.EntityFrameworkCore;
using KMC.EventService.Model;

namespace KMC.EventService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        
        public DbSet<Event> Events { get; set; }

        public DbSet<Registration> Registrations { get; set; }
    }
}
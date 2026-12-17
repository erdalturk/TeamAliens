using Microsoft.EntityFrameworkCore;
using TeamAliens.Models;

namespace TeamAliens.Data
{
    public class SpaceContext :  DbContext
    {
        public SpaceContext(DbContextOptions<SpaceContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Profession> Professions { get; set; }
        public DbSet<Astronaut> Astronauts { get; set; }
        public DbSet<Mission> Missions { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Captain> Captains { get; set; }
        public DbSet<Team> Teams { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

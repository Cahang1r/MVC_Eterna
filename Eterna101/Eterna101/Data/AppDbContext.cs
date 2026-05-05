using Eterna101.Models;
using Microsoft.EntityFrameworkCore;

namespace Eterna101.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Service> Services { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<SocialMediaLink> SocialMediaLinks { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}

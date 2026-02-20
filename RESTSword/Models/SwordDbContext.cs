using Microsoft.EntityFrameworkCore;

namespace RESTSword.Models
{
    public class SwordDbContext : DbContext
    {
        public SwordDbContext(DbContextOptions<SwordDbContext> options) : base(options)
        {
        }
        public DbSet<Sword> Swords { get; set; }
    }
}

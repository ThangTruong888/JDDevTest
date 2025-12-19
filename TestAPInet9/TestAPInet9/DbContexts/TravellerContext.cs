using Microsoft.EntityFrameworkCore;
using TestAPInet9.Entity;

namespace TestAPInet9.DbContexts
{
    public class TravellerContext
        : DbContext
    {
        public TravellerContext(DbContextOptions<TravellerContext> options) : base(options)
        {
        }

        public virtual DbSet<Traveller> Travellers { get; set; }

        public virtual DbSet<Company> Companies { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

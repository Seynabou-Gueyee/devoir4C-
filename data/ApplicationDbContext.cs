using Microsoft.EntityFrameworkCore;
using devoir.Models;


namespace devoir.data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Compte> Comptes { get; set; }
        public DbSet<Titulaire> Titulaires { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Compte>()
                .HasIndex(c => c.NumeroCompte)
                .IsUnique();
        }
    }
}
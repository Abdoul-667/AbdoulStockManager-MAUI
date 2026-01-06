using Microsoft.EntityFrameworkCore;
using Abdoul_MauiAppUA3.Model;
using Abdoul_MauiAppUA3.Data; // pour DatabaseService
using System.IO;

namespace Abdoul_MauiAppUA3.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Utilisateur> Utilisateurs { get; set; } = null!;
        public DbSet<Produit> Produits { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // On passe par DatabaseService 
                var dbPath = DatabaseService.GetDatabasePath();
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Utilisateur>().ToTable("Utilisateur");
            modelBuilder.Entity<Produit>().ToTable("Produit");
        }
    }
}

using Microsoft.EntityFrameworkCore;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Data
{
    public class DataContext:DbContext
    {
        public DataContext(DbContextOptions<DataContext> options): base (options)
        {
            
        }
        public DbSet<Category> Categories    { get; set; }
        public DbSet<Country> Countries { get; set; }

        public DbSet<Owner> Owners { get; set; }
        public DbSet<Pokemon> Pokemons { get; set; }
        public DbSet<PokemonCategory> PokemonCategories { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Reviewer> Reviewers { get; set; }

        public DbSet<PokemonOwner> PokemonOwners { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PokemonCategory>()
                .HasKey(p => new { p.CategoryId, p.PokemonId });
            modelBuilder.Entity<PokemonCategory>()
                .HasOne(p => p.Category)
                .WithMany(p => p.PokemonCategories)
                .HasForeignKey(c => c.CategoryId);
            modelBuilder.Entity<PokemonCategory>()
               .HasOne(p => p.Pokemon)
               .WithMany(p => p.PokemonCategories)
               .HasForeignKey(c => c.PokemonId);

            //////////
            modelBuilder.Entity<PokemonOwner>()
              .HasKey(p => new { p.OwnerId, p.PokemonId });
            modelBuilder.Entity<PokemonOwner>()
                .HasOne(p => p.Owner)
                .WithMany(p => p.PokemonOwners)
                .HasForeignKey(c => c.OwnerId);
            modelBuilder.Entity<PokemonOwner>()
               .HasOne(p => p.Pokemon)
               .WithMany(p => p.PokemonOwners)
               .HasForeignKey(c => c.PokemonId);
        }



    }
}

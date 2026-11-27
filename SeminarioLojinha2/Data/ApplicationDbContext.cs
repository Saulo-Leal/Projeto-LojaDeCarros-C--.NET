using Microsoft.EntityFrameworkCore;
using SeminarioLojinha2.Models;

namespace SeminarioLojinha2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> option) : base(option) { }


        public DbSet<Fabricantes> Fabricantes { get; set; }

        public DbSet<Lojas> Lojas { get; set; } 

        public DbSet<Carros> Carros { get; set; }

        public DbSet<Funcionarios> Funcionarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Carros>()
                .HasOne(f => f.Fabricantes)
                .WithMany(c => c.Carros)
                .HasForeignKey(f => f.FabricaId)
                .OnDelete(DeleteBehavior.Cascade);
            
             modelBuilder.Entity<Funcionarios>()
                .HasOne(l => l.Lojas)
                .WithMany(e => e.Funcionarios)
                .HasForeignKey(l => l.LojaId)
                .OnDelete(DeleteBehavior.Cascade); 
        }


    }
            
        
}





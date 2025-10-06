using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using WpfUsuariosEF.Models;
namespace WpfUsuariosEF.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        protected override void OnConfiguring(DbContextOptionsBuilder
       optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {

                optionsBuilder.UseSqlServer(@"Server=DESKTOP-NFDMETJ\MSSQLSERVER26;Database=UsuariosDB;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Correo)
            .IsUnique();
        }
    }
}
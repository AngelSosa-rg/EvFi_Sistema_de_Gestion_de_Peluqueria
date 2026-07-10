using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EvFi_Sistema_de_Gestión_de_Peluquería.Models;

namespace EvFi_Sistema_de_Gestión_de_Peluquería.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ClientesModel> Clientes { get; set; }
        public DbSet<EstilistasModel> Estilistas { get; set; }
        public DbSet<ServiciosModel> Servicios { get; set; }
        public DbSet<CitasModel> Citas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ClientesModel>()
                .HasMany(c => c.Citas)
                .WithOne(c => c.Cliente)
                .HasForeignKey(c => c.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EstilistasModel>()
                .HasMany(e => e.Citas)
                .WithOne(c => c.Estilista)
                .HasForeignKey(c => c.EstilistaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiciosModel>()
                .HasMany(s => s.Citas)
                .WithOne(c => c.Servicio)
                .HasForeignKey(c => c.ServicioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiciosModel>()
                .Property(s => s.Precio)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<ClientesModel>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<CitasModel>()
                .HasIndex(c => new { c.EstilistaId, c.Fecha })
                .IsUnique();
        }
    }
}
using Microsoft.EntityFrameworkCore;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Contexto
{
    public class ParqueosDbContext : DbContext
    {
        public ParqueosDbContext(DbContextOptions<ParqueosDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<TipoVehiculo> TiposVehiculo { get; set; }
        public DbSet<Parqueo> Parqueos { get; set; }
        public DbSet<EspacioParqueo> EspaciosParqueo { get; set; }
        public DbSet<Tarifa> Tarifas { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<IngresoVehiculo> IngresosVehiculo { get; set; }
        public DbSet<Factura> Facturas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasIndex(e => e.Cedula).IsUnique();
            });

            modelBuilder.Entity<TipoVehiculo>(entity =>
            {
                entity.HasIndex(e => e.Descripcion).IsUnique();
            });

            modelBuilder.Entity<EspacioParqueo>(entity =>
            {
                entity.HasIndex(e => new { e.ParqueoId, e.NumeroEspacio }).IsUnique();
            });

            modelBuilder.Entity<Vehiculo>(entity =>
            {
                entity.HasIndex(e => e.Placa).IsUnique();
            });
        }
    }
}

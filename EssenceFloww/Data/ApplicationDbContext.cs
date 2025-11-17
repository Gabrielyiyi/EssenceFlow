using EssenceFloww.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EssenceFloww.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // Tus tablas de negocio
    public DbSet<Perfume> Perfumes { get; set; }
    public DbSet<PerfilOlfativo> PerfilesOlfativos { get; set; }
    public DbSet<HistorialEnvio> HistorialEnvios { get; set; }
    public DbSet<PedidoBotella> PedidosBotellas { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ESTA ES LA LÍNEA QUE SOLUCIONA LA ADVERTENCIA
        // Le decimos a SQL: "El precio tendrá máximo 18 números, 2 de ellos decimales"
        builder.Entity<PedidoBotella>()
            .Property(p => p.PrecioVenta)
            .HasColumnType("decimal(18,2)");
    }
}

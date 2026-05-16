using FACT.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace FACT.Infraestructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<DetalleFactura> DetallesFactura { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Producto>(static entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

                entity.Property(e => e.NombreProducto)
                .IsRequired()
                .HasMaxLength(40);

                entity.Property(e => e.Descripcion)
                .IsRequired()
                .HasMaxLength(500);

                entity.Property(e => e.Precio)
                .IsRequired()
                .HasColumnType("decimal(11,2)");

                entity.Property(e => e.Stock)
                .IsRequired();

                entity.Property(e => e.Estado)
                .IsRequired()
                .HasMaxLength(8);

                entity.Property(e => e.FechaRegistro)
                .IsRequired()
                .HasColumnType("date");

                entity.HasIndex(e => e.NombreProducto).IsUnique();

                entity.ToTable(table =>
                {
                    table.HasCheckConstraint("CK_Producto_Estado", "\"Estado\" IN('Activo', 'Inactivo')");
                    table.HasCheckConstraint("CK_Producto_Precio", "\"Precio\" >= 0");
                });
       
            });

            builder.Entity<ApplicationUser>(static entity =>
            {
                entity.Property(e => e.NombreCompleto)
                .IsRequired()
                .HasMaxLength(75);
            });

          
            builder.Entity<Factura>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).ValueGeneratedOnAdd();

                entity.Property(e => e.Codigo)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(e => e.FechaEmision)
                    .IsRequired()
                    .HasColumnType("date");

                entity.Property(e => e.Cliente)
                    .IsRequired()
                    .HasMaxLength(75);

                entity.Property(e => e.Total)
                .IsRequired()
                .HasColumnType("decimal(11,2)");

                entity.Property(e => e.Estado)
                    .IsRequired()
                    .HasMaxLength(9);

                entity.ToTable(table =>
                {
                    table.HasCheckConstraint("CK_Pedido_Estado", "\"Estado\" IN('Emitida', 'Anulada', 'Pagada')");
                });

                // Relación con el modelo ApplicationUser
                entity.HasOne(e => e.Usuario)
                .WithMany()
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            });

           
            builder.Entity<DetalleFactura>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();

                entity.Property(e => e.NombreProducto)
                .IsRequired()
                .HasMaxLength(40);

                entity.Property(e => e.Cantidad)
                    .IsRequired();

                entity.Property(e => e.PrecioUnitario)
                    .IsRequired()
                    .HasColumnType("decimal(11,2)");

                entity.Property(e => e.SubTotal)
               .IsRequired()
               .HasComputedColumnSql("\"Cantidad\" * \"PrecioUnitario\"", stored: true);

                // Relación con Factura
                entity.HasOne(df => df.Factura)
                .WithMany(f => f.Detalles)
                .HasForeignKey(e => e.FacturaId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

                // Relación con Producto
                entity.HasOne(dp => dp.Producto)
                .WithMany(p => p.Detalles)
                .HasForeignKey(dp => dp.ProductoId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            });

            builder.Entity<Pago>(static entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

                entity.Property(e => e.Monto)
                .IsRequired()
                .HasColumnType("decimal(11,2)");

                entity.Property(e => e.Moneda)
                .IsRequired()
                .HasMaxLength(3);

                entity.Property(e => e.Estado)
                .IsRequired()
                .HasMaxLength(20);

                entity.Property(e => e.FechaPago)
                .IsRequired()
                .HasColumnType("date");

                entity.ToTable(table =>
                {
                    table.HasCheckConstraint("CK_Pago_Estado", "\"Estado\" IN('Pendiente', 'Aprobado', 'Rechazado', 'Cancelado')");
                });

                // Relación con Factura
                entity.HasOne(p => p.Factura)
                .WithMany(f => f.Pagos)
                .HasForeignKey(p => p.FacturaId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();
            });



        }
    }
}

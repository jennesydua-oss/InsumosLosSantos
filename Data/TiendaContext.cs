
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TiendaMVC.Models;

namespace TiendaMVC.Data;

public partial class TiendaContext : IdentityDbContext<Usuario, Rol, int>
{
    public TiendaContext(DbContextOptions<TiendaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Estado> Estados { get; set; }
    public virtual DbSet<Categoria> Categorias { get; set; }
    public virtual DbSet<Producto> Productos { get; set; }
    public virtual DbSet<Descuento> Descuentos { get; set; }
    public virtual DbSet<Cliente> Clientes { get; set; }
    public virtual DbSet<Usuario> Usuarios { get; set; }
    public virtual DbSet<Pedido> Pedidos { get; set; }
    public virtual DbSet<DetallePedido> DetallePedidos { get; set; }
    public virtual DbSet<MovimientoInventario> MovimientosInventario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ESTADO
        modelBuilder.Entity<Estado>(entity =>
        {
            entity.ToTable("Estado");
            entity.HasKey(e => e.Estado_Id);
            entity.Property(e => e.Nombre).HasMaxLength(50);

            entity.HasData(
                new Estado { Estado_Id = 1, Nombre = "Activo" },
                new Estado { Estado_Id = 2, Nombre = "Archivado" }
            );
        });

        // CATEGORIA
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categorias");
            entity.HasKey(e => e.Categoria_Id);
            entity.Property(e => e.Nombre).HasMaxLength(100);

            entity.HasOne(d => d.Estado)
                .WithMany()
                .HasForeignKey(d => d.Estado_Id)
                .HasConstraintName("FK_Categorias_Estado");

            // Categorías de un negocio de insumos agrícolas (mismas del Figma).
            entity.HasData(
                new Categoria { Categoria_Id = 1, Nombre = "Abonos y fertilizantes", Estado_Id = 1 },
                new Categoria { Categoria_Id = 2, Nombre = "Agroquímicos", Estado_Id = 1 },
                new Categoria { Categoria_Id = 3, Nombre = "Cosecha", Estado_Id = 1 },
                new Categoria { Categoria_Id = 4, Nombre = "Herramientas", Estado_Id = 1 },
                new Categoria { Categoria_Id = 5, Nombre = "Alimento animal", Estado_Id = 1 },
                new Categoria { Categoria_Id = 6, Nombre = "Veterinaria", Estado_Id = 1 }
            );
        });

        // PRODUCTO
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");
            entity.HasKey(e => e.Producto_Id);

            entity.HasIndex(e => e.Codigo).IsUnique();

            entity.Property(e => e.Codigo).HasMaxLength(50);
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.Precio).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Impuesto).HasColumnType("decimal(5,2)");

            entity.HasOne(d => d.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(d => d.Categoria_Id)
                .HasConstraintName("FK_Productos_Categorias");

            entity.HasOne(d => d.Estado)
                .WithMany()
                .HasForeignKey(d => d.Estado_Id)
                .HasConstraintName("FK_Productos_Estado");
        });

        // DESCUENTO
        modelBuilder.Entity<Descuento>(entity =>
        {
            entity.ToTable("Descuento");
            entity.HasKey(e => e.Descuento_Id);

            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Porcentaje).HasColumnType("decimal(5,2)");

            entity.HasOne(d => d.Estado)
                .WithMany()
                .HasForeignKey(d => d.Estado_Id)
                .HasConstraintName("FK_Descuento_Estado");

            entity.HasData(
                new Descuento { Descuento_Id = 1, Nombre = "Sin descuento", Porcentaje = 0, Estado_Id = 1 },
                new Descuento { Descuento_Id = 2, Nombre = "Básico", Porcentaje = 5, Estado_Id = 1 },
                new Descuento { Descuento_Id = 3, Nombre = "Intermedio", Porcentaje = 10, Estado_Id = 1 },
                new Descuento { Descuento_Id = 4, Nombre = "Premium", Porcentaje = 15, Estado_Id = 1 }
            );
        });

        // CLIENTE
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Cliente");
            entity.HasKey(e => e.Cliente_Id);

            entity.HasIndex(e => e.Cedula).IsUnique();

            entity.Property(e => e.Cedula).HasMaxLength(20);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Zona).HasMaxLength(100);
            entity.Property(e => e.Direccion).HasMaxLength(250);
            entity.Property(e => e.Telefono).HasMaxLength(30);
            entity.Property(e => e.Contacto).HasMaxLength(100);
            entity.Property(e => e.Correo).HasMaxLength(100);
            entity.Property(e => e.Limite_Credito).HasColumnType("decimal(18,2)");

            entity.HasOne(d => d.Descuento)
                .WithMany()
                .HasForeignKey(d => d.Descuento_Id)
                .HasConstraintName("FK_Cliente_Descuento");

            entity.HasOne(d => d.Estado)
                .WithMany()
                .HasForeignKey(d => d.Estado_Id)
                .HasConstraintName("FK_Cliente_Estado");
        });

        // ROL - ASP.NET CORE IDENTITY
        modelBuilder.Entity<Rol>(entity =>
        {
            entity.ToTable("Rol");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("Rol_Id");
            entity.Property(e => e.Name).HasColumnName("Nombre").HasMaxLength(50);
            entity.Property(e => e.NormalizedName).HasMaxLength(50);

            entity.HasOne(d => d.Estado)
                .WithMany()
                .HasForeignKey(d => d.Estado_Id)
                .HasConstraintName("FK_Rol_Estado");

            entity.HasData(
                new Rol
                {
                    Id = 1,
                    Name = "Administrador",
                    NormalizedName = "ADMINISTRADOR",
                    Estado_Id = 1,
                    ConcurrencyStamp = "rol-admin"
                },
                new Rol
                {
                    Id = 2,
                    Name = "Ventas",
                    NormalizedName = "VENTAS",
                    Estado_Id = 1,
                    ConcurrencyStamp = "rol-ventas"
                },
                new Rol
                {
                    Id = 3,
                    Name = "Operaciones",
                    NormalizedName = "OPERACIONES",
                    Estado_Id = 1,
                    ConcurrencyStamp = "rol-operaciones"
                }
            );
        });

        // USUARIO - ASP.NET CORE IDENTITY
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("Usuario_Id");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.UserName).HasMaxLength(100);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(100);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(100);

            entity.HasIndex(e => e.NormalizedEmail).IsUnique();

            entity.HasOne(d => d.Estado)
                .WithMany()
                .HasForeignKey(d => d.Estado_Id)
                .HasConstraintName("FK_Usuarios_Estado");
        });

        // RELACION USUARIO - ROL DE IDENTITY
        modelBuilder.Entity<IdentityUserRole<int>>(entity =>
        {
            entity.ToTable("UsuarioRol");

            entity.Property(e => e.UserId).HasColumnName("Usuario_Id");
            entity.Property(e => e.RoleId).HasColumnName("Rol_Id");
        });

        // PEDIDO
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.ToTable("Pedido");
            entity.HasKey(e => e.Pedido_Id);

            entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Impuestos).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Total).HasColumnType("decimal(18,2)");

            entity.HasOne(d => d.Cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(d => d.Cliente_Id)
                .HasConstraintName("FK_Pedido_Cliente");

            entity.HasOne(d => d.Usuario)
                .WithMany(u => u.Pedidos)
                .HasForeignKey(d => d.Usuario_Id)
                .HasConstraintName("FK_Pedido_Usuarios");

            entity.HasOne(d => d.Estado)
                .WithMany()
                .HasForeignKey(d => d.Estado_Id)
                .HasConstraintName("FK_Pedido_Estado");
        });

        // DETALLE PEDIDO
        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.ToTable("Detalle_Pedido");
            entity.HasKey(e => e.Detalle_Pedido_Id);

            entity.Property(e => e.Precio_Unidad).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Porcentaje_Impuesto).HasColumnType("decimal(5,2)");
            entity.Property(e => e.Total).HasColumnType("decimal(18,2)");

            entity.HasOne(d => d.Pedido)
                .WithMany(p => p.Detalles)
                .HasForeignKey(d => d.Pedido_Id)
                .HasConstraintName("FK_Detalle_Pedido_Pedido");

            entity.HasOne(d => d.Producto)
                .WithMany(p => p.Detalles)
                .HasForeignKey(d => d.Producto_Id)
                .HasConstraintName("FK_Detalle_Pedido_Productos");

            entity.HasOne(d => d.Descuento)
                .WithMany()
                .HasForeignKey(d => d.Descuento_Id)
                .HasConstraintName("FK_Detalle_Pedido_Descuento");

            entity.HasOne(d => d.Estado)
                .WithMany()
                .HasForeignKey(d => d.Estado_Id)
                .HasConstraintName("FK_Detalle_Pedido_Estado");
        });

        // MOVIMIENTO DE INVENTARIO (bitácora de cambios de stock)
        modelBuilder.Entity<MovimientoInventario>(entity =>
        {
            entity.ToTable("Movimiento_Inventario", tabla =>
            {
                tabla.HasCheckConstraint("CK_Movimiento_Inventario_Cantidad", "[Cantidad] > 0");
                tabla.HasCheckConstraint("CK_Movimiento_Inventario_Stock", "[Stock_Nuevo] >= 0");
                tabla.HasCheckConstraint(
                    "CK_Movimiento_Inventario_Tipo",
                    "[Tipo] IN ('Entrada', 'Salida', 'Venta')");
            });

            entity.HasKey(e => e.Movimiento_Id);

            entity.Property(e => e.Tipo).HasMaxLength(20);
            entity.Property(e => e.Nota).HasMaxLength(200);
            entity.Property(e => e.Fecha).HasColumnType("datetime2");

            entity.HasIndex(e => new { e.Producto_Id, e.Fecha });

            entity.HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.Producto_Id)
                .HasConstraintName("FK_Movimiento_Inventario_Productos");

            entity.HasOne(d => d.Pedido)
                .WithMany()
                .HasForeignKey(d => d.Pedido_Id)
                .HasConstraintName("FK_Movimiento_Inventario_Pedido");

            entity.HasOne(d => d.Usuario)
                .WithMany()
                .HasForeignKey(d => d.Usuario_Id)
                .HasConstraintName("FK_Movimiento_Inventario_Usuarios");
        });

        // EVITAR ELIMINACIONES EN CASCADA
        foreach (var fk in modelBuilder.Model
            .GetEntityTypes()
            .SelectMany(t => t.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

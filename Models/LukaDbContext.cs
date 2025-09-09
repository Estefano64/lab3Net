using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Lab3UlisesSoto.Models;

public partial class LukaDbContext : DbContext
{
    public LukaDbContext()
    {
    }

    public LukaDbContext(DbContextOptions<LukaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Campana> Campanas { get; set; }

    public virtual DbSet<Cuenta> Cuentas { get; set; }

    public virtual DbSet<Cupone> Cupones { get; set; }

    public virtual DbSet<DetalleVenta> DetalleVentas { get; set; }

    public virtual DbSet<Logro> Logros { get; set; }

    public virtual DbSet<Misione> Misiones { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Proveedore> Proveedores { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<TiposProducto> TiposProductos { get; set; }

    public virtual DbSet<TiposProveedor> TiposProveedors { get; set; }

    public virtual DbSet<Transferencia> Transferencias { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Venta> Ventas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=luka;uid=root;pwd=root;port=3306", Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.0.1-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Campana>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("campanas", tb => tb.HasComment("Campañas promovidas por coordinadores"));

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'1'")
                .HasColumnName("estado");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.Horario)
                .HasMaxLength(100)
                .HasColumnName("horario");
            entity.Property(e => e.Lugar)
                .HasMaxLength(200)
                .HasColumnName("lugar");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
            entity.Property(e => e.NroContacto)
                .HasMaxLength(10)
                .HasColumnName("Nro_contacto");
            entity.Property(e => e.Presupuesto)
                .HasPrecision(15, 2)
                .HasColumnName("presupuesto");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Campanas)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("campanas_ibfk_1");
        });

        modelBuilder.Entity<Cuenta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("cuentas");

            entity.HasIndex(e => e.CampanasId, "campanas_id");

            entity.HasIndex(e => e.NumeroCuenta, "numero_cuenta").IsUnique();

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CampanasId).HasColumnName("campanas_id");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .HasDefaultValueSql("'activa'")
                .HasColumnName("estado");
            entity.Property(e => e.NumeroCuenta)
                .HasMaxLength(20)
                .HasColumnName("numero_cuenta");
            entity.Property(e => e.Saldo)
                .HasPrecision(15, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Campanas).WithMany(p => p.Cuenta)
                .HasForeignKey(d => d.CampanasId)
                .HasConstraintName("cuentas_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.Cuenta)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("cuentas_ibfk_1");
        });

        modelBuilder.Entity<Cupone>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("cupones");

            entity.HasIndex(e => e.CampanaId, "campana_id");

            entity.HasIndex(e => e.Codigo, "codigo").IsUnique();

            entity.HasIndex(e => e.ProveedorId, "proveedor_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("'1'")
                .HasColumnName("activo");
            entity.Property(e => e.CampanaId).HasColumnName("campana_id");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .HasColumnName("codigo");
            entity.Property(e => e.FechaExpiracion).HasColumnName("fecha_expiracion");
            entity.Property(e => e.ProveedorId).HasColumnName("proveedor_id");
            entity.Property(e => e.TipoDescuento)
                .HasColumnType("enum('porcentaje','monto_fijo')")
                .HasColumnName("tipo_descuento");
            entity.Property(e => e.ValorDescuento)
                .HasPrecision(10, 2)
                .HasColumnName("valor_descuento");

            entity.HasOne(d => d.Campana).WithMany(p => p.Cupones)
                .HasForeignKey(d => d.CampanaId)
                .HasConstraintName("cupones_ibfk_1");

            entity.HasOne(d => d.Proveedor).WithMany(p => p.Cupones)
                .HasForeignKey(d => d.ProveedorId)
                .HasConstraintName("cupones_ibfk_2");
        });

        modelBuilder.Entity<DetalleVenta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("detalle_ventas");

            entity.HasIndex(e => e.ProductoId, "producto_id");

            entity.HasIndex(e => e.VentaId, "venta_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.PrecioUnitario)
                .HasPrecision(12, 2)
                .HasColumnName("precio_unitario");
            entity.Property(e => e.ProductoId).HasColumnName("producto_id");
            entity.Property(e => e.Subtotal)
                .HasPrecision(15, 2)
                .HasColumnName("subtotal");
            entity.Property(e => e.VentaId).HasColumnName("venta_id");

            entity.HasOne(d => d.Producto).WithMany(p => p.DetalleVenta)
                .HasForeignKey(d => d.ProductoId)
                .HasConstraintName("detalle_ventas_ibfk_2");

            entity.HasOne(d => d.Venta).WithMany(p => p.DetalleVenta)
                .HasForeignKey(d => d.VentaId)
                .HasConstraintName("detalle_ventas_ibfk_1");
        });

        modelBuilder.Entity<Logro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("logros", tb => tb.HasComment("Logros obtenidos al completar misiones"));

            entity.HasIndex(e => e.MisionId, "mision_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("'1'")
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.FechaLogro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("fecha_logro");
            entity.Property(e => e.MisionId).HasColumnName("mision_id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");

            entity.HasOne(d => d.Mision).WithMany(p => p.Logros)
                .HasForeignKey(d => d.MisionId)
                .HasConstraintName("logros_ibfk_1");
        });

        modelBuilder.Entity<Misione>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("misiones", tb => tb.HasComment("Misiones asignadas a los usuarios"));

            entity.HasIndex(e => e.VentaId, "venta_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Completada)
                .HasDefaultValueSql("'0'")
                .HasColumnName("completada");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.FechaAsignacion)
                .HasDefaultValueSql("curdate()")
                .HasColumnName("fecha_asignacion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
            entity.Property(e => e.VentaId).HasColumnName("venta_id");

            entity.HasOne(d => d.Venta).WithMany(p => p.Misiones)
                .HasForeignKey(d => d.VentaId)
                .HasConstraintName("misiones_ibfk_1");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("productos");

            entity.HasIndex(e => e.Codigo, "codigo").IsUnique();

            entity.HasIndex(e => e.ProveedorId, "proveedor_id");

            entity.HasIndex(e => e.TipoProductoId, "tipo_producto_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .HasColumnName("codigo");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .HasDefaultValueSql("'activo'")
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .HasColumnName("nombre");
            entity.Property(e => e.Precio)
                .HasPrecision(12, 2)
                .HasColumnName("precio");
            entity.Property(e => e.ProveedorId).HasColumnName("proveedor_id");
            entity.Property(e => e.Stock)
                .HasDefaultValueSql("'0'")
                .HasColumnName("stock");
            entity.Property(e => e.TipoProductoId).HasColumnName("tipo_producto_id");

            entity.HasOne(d => d.Proveedor).WithMany(p => p.Productos)
                .HasForeignKey(d => d.ProveedorId)
                .HasConstraintName("productos_ibfk_1");

            entity.HasOne(d => d.TipoProducto).WithMany(p => p.Productos)
                .HasForeignKey(d => d.TipoProductoId)
                .HasConstraintName("productos_ibfk_2");
        });

        modelBuilder.Entity<Proveedore>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("proveedores");

            entity.HasIndex(e => e.TipoProveedorId, "tipo_proveedor_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .HasDefaultValueSql("'activo'")
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .HasColumnName("telefono");
            entity.Property(e => e.TipoProveedorId).HasColumnName("tipo_proveedor_id");

            entity.HasOne(d => d.TipoProveedor).WithMany(p => p.Proveedores)
                .HasForeignKey(d => d.TipoProveedorId)
                .HasConstraintName("proveedores_ibfk_1");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("roles", tb => tb.HasComment("Roles del sistema: estudiante y coordinador"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("'1'")
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasComment("estudiante, coordinador")
                .HasColumnName("nombre");
            entity.Property(e => e.Permisos)
                .HasMaxLength(500)
                .HasComment("permisos específicos por rol")
                .HasColumnName("permisos");
        });

        modelBuilder.Entity<TiposProducto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("tipos_producto");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("'1'")
                .HasColumnName("activo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<TiposProveedor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("tipos_proveedor");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("'1'")
                .HasColumnName("activo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Transferencia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("transferencias");

            entity.HasIndex(e => e.CuentaDestinoId, "cuenta_destino_id");

            entity.HasIndex(e => e.CuentaOrigenId, "cuenta_origen_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CuentaDestinoId).HasColumnName("cuenta_destino_id");
            entity.Property(e => e.CuentaOrigenId).HasColumnName("cuenta_origen_id");
            entity.Property(e => e.Estado)
                .HasMaxLength(15)
                .HasDefaultValueSql("'pendiente'")
                .HasColumnName("estado");
            entity.Property(e => e.FechaTransferencia).HasColumnName("fecha_transferencia");
            entity.Property(e => e.Monto)
                .HasPrecision(15, 2)
                .HasColumnName("monto");

            entity.HasOne(d => d.CuentaDestino).WithMany(p => p.TransferenciaCuentaDestinos)
                .HasForeignKey(d => d.CuentaDestinoId)
                .HasConstraintName("transferencias_ibfk_2");

            entity.HasOne(d => d.CuentaOrigen).WithMany(p => p.TransferenciaCuentaOrigens)
                .HasForeignKey(d => d.CuentaOrigenId)
                .HasConstraintName("transferencias_ibfk_1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("users", tb => tb.HasComment("Usuarios del sistema educativo"));

            entity.HasIndex(e => e.CodigoEstudiante, "codigo_estudiante").IsUnique();

            entity.HasIndex(e => e.Email, "email").IsUnique();

            entity.HasIndex(e => e.RoleId, "role_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("'1'")
                .HasColumnName("activo");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .HasColumnName("apellido");
            entity.Property(e => e.CodigoEstudiante)
                .HasMaxLength(20)
                .HasComment("para estudiantes")
                .HasColumnName("codigo_estudiante");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Empresa).HasMaxLength(100);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Universidad).HasMaxLength(100);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("users_ibfk_1");
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("ventas");

            entity.HasIndex(e => e.CuentaId, "cuenta_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CuentaId).HasColumnName("cuenta_id");
            entity.Property(e => e.Estado)
                .HasMaxLength(15)
                .HasDefaultValueSql("'pendiente'")
                .HasColumnName("estado");
            entity.Property(e => e.FechaVenta)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("fecha_venta");
            entity.Property(e => e.Total)
                .HasPrecision(15, 2)
                .HasColumnName("total");

            entity.HasOne(d => d.Cuenta).WithMany(p => p.Venta)
                .HasForeignKey(d => d.CuentaId)
                .HasConstraintName("ventas_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

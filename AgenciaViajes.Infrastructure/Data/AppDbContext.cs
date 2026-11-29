#nullable disable
using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AgenciaViajes.Infrastructure.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<EmpleadoRole> EmpleadoRoles { get; set; }

    public virtual DbSet<Ciudad> Ciudades { get; set; }

    public virtual DbSet<CodigoEmpleados> CodigoEmpleados { get; set; }

    public virtual DbSet<ComisionReserva> ComisionReservas { get; set; }

    public virtual DbSet<CorrelativoReserva> CorrelativoReservas { get; set; }

    public virtual DbSet<DetalleReserva> DetalleReservas { get; set; }

    public virtual DbSet<Genero> Generos { get; set; }

    public virtual DbSet<Habitacion> Habitaciones { get; set; }

    public virtual DbSet<Hotel> Hoteles { get; set; }

    public virtual DbSet<Invitado> Invitados { get; set; }

    public virtual DbSet<Reserva> Reservas { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<TipoDocumento> TipoDocumentos { get; set; }

    public virtual DbSet<TipoHabitacion> TipoHabitaciones { get; set; }

    public virtual DbSet<MensajeBandejaSalida> MensajesBandejaSalida { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.ToTable("empleado");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Apellidos)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("apellidos");
            entity.Property(e => e.Contraseña)
                .IsRequired()
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("contraseña");
            entity.Property(e => e.CorreoElectronico)
                .HasConversion(correo => correo.Value, correo => new Email(correo))
                .HasColumnType("varchar(255)")
                .HasColumnName("correo_electronico");
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.FechaContratacion).HasColumnName("fecha_contratacion");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.IdHotel).HasColumnName("id_hotel");
            entity.Property(e => e.Nombres)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombres");
            entity.Property(e => e.Salario)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("salario");
            entity.Property(e => e.Telefono)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telefono");

            entity.HasOne(d => d.Hotel).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.IdHotel)
                .HasConstraintName("FK_Empleado_Hoteles");
        });

        modelBuilder.Entity<EmpleadoRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__empleado__3213E83FFC2D1389");

            entity.ToTable("empleado_role");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdRole).HasColumnName("id_role");

            entity.HasOne(d => d.Empleado).WithMany(p => p.EmpleadoRoles)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Empleado_Role_Empleado");

            entity.HasOne(d => d.Role).WithMany(p => p.EmpleadoRoles)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Empleado_Role_Role");
        });

        modelBuilder.Entity<CorrelativoReserva>(entity =>
        {
            entity.ToTable("correlativo_reservas");

            entity.HasIndex(e => new { e.Prefijo, e.Periodo }, "IX_correlativo_reservas");

            entity.HasIndex(e => new { e.Prefijo, e.Periodo }, "UQ_correlativo_reservas_prefijo_periodo").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IdReserva).HasColumnName("id_reserva");
            entity.Property(e => e.Periodo)
                .HasConversion(periodo => periodo.Value, value => Periodo.Crear(value))
                .HasColumnType("varchar(6)");
            entity.Property(e => e.Prefijo)
                .HasConversion(prefijo => prefijo.Value, value => Prefijo.Crear(value))
                .HasColumnType("varchar(10)");
            entity.Property(e => e.ValorActual).HasColumnName("valor_actual");

            entity.HasOne(d => d.Reserva).WithMany(p => p.CorrelativoReservas)
                .HasForeignKey(d => d.IdReserva)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CorrelativoReservas_Reservas");
        });

        modelBuilder.Entity<Ciudad>(entity =>
        {
            entity.ToTable("ciudad");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<CodigoEmpleados>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__codigo_t__3213E83FF7F4FD49");

            entity.ToTable("codigo_empleados");

            entity.HasIndex(e => new { e.Prefijo, e.Periodo }, "IX_codigo_empleados");

            entity.HasIndex(e => new { e.Prefijo, e.Periodo }, "UQ_codigo_empleados_prefijo_periodo").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.Periodo)
                .HasConversion(periodo => periodo.Value, value => Periodo.Crear(value))
                .HasColumnType("varchar(6)");
            entity.Property(e => e.Prefijo)
                .HasConversion(prefijo => prefijo.Value, value => Prefijo.Crear(value))
                .HasColumnType("varchar(10)");
            entity.Property(e => e.ValorActual).HasColumnName("valor_actual");

            entity.HasOne(d => d.Empleado).WithMany(p => p.CodigoEmpleados)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CodigoEmpleados_Empleado");
        });

        modelBuilder.Entity<ComisionReserva>(entity =>
        {
            entity.ToTable("comision_reservas");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.FechaCalculo)
                .HasColumnType("datetime")
                .HasColumnName("fecha_calculo");
            entity.Property(e => e.IdReserva).HasColumnName("id_reserva");
            entity.Property(e => e.MontoBaseReserva)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto_base_reserva");
            entity.Property(e => e.MontoComision)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto_comision");

            entity.HasOne(d => d.Reserva).WithMany(p => p.ComisionReservas)
                .HasForeignKey(d => d.IdReserva)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Comisiones_Reservas");
        });

        modelBuilder.Entity<DetalleReserva>(entity =>
        {
            entity.ToTable("detalle_reserva");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.Concepto)
                .IsRequired()
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("concepto");
            entity.Property(e => e.IdReserva).HasColumnName("id_reserva");
            entity.Property(e => e.Importe)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("importe");
            entity.Property(e => e.PrecioUnitario)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precio_unitario");

            entity.HasOne(d => d.Reserva).WithMany(p => p.DetalleReservas)
                .HasForeignKey(d => d.IdReserva)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleReservas_Reservas");
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.ToTable("genero");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Habitacion>(entity =>
        {
            entity.ToTable("habitacion");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.IdHotel).HasColumnName("id_hotel");
            entity.Property(e => e.IdTipoHabitacion).HasColumnName("id_tipo_habitacion");

            entity.HasOne(d => d.Hotel).WithMany(p => p.Habitaciones)
                .HasForeignKey(d => d.IdHotel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Habitaciones_Hoteles");

            entity.HasOne(d => d.TipoHabitacion).WithMany(p => p.Habitaciones)
                .HasForeignKey(d => d.IdTipoHabitacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Habitaciones_TipoHabitaciones");
        });

        modelBuilder.Entity<Hotel>(entity =>
        {
            entity.ToTable("hotel");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Direccion)
                .IsRequired()
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.IdCiudad).HasColumnName("id_ciudad");
            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("nombre");

            entity.HasOne(d => d.Ciudad).WithMany(p => p.Hoteles)
            .HasForeignKey(d => d.IdCiudad)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Hoteles_Ciudades");
        });

        modelBuilder.Entity<Invitado>(entity =>
        {
            entity.ToTable("invitado");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Apellidos)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("apellidos");
            entity.Property(e => e.Contraseña)
                .IsRequired()
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("contraseña");
            entity.Property(e => e.CorreoElectronico)
                .HasConversion(correo => correo.Value, correo => new Email(correo))
                .HasColumnType("varchar(255)")
                .HasColumnName("correo_electronico");
            entity.Property(e => e.Direccion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.IdGenero).HasColumnName("id_genero");
            entity.Property(e => e.IdTipoDocumento).HasColumnName("id_tipo_documento");
            entity.Property(e => e.Nombres)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombres");
            entity.Property(e => e.Telefono)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telefono");

            entity.HasOne(d => d.Genero).WithMany(p => p.Huespedes)
                .HasForeignKey(d => d.IdGenero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Huespedes_Generos");

            entity.HasOne(d => d.TipoDocumento).WithMany(p => p.Huespedes)
                .HasForeignKey(d => d.IdTipoDocumento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Huespedes_TipoDocumentos");
        });

        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.ToTable("reserva");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ContactoEmergencia)
                .IsRequired()
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("contacto_emergencia");
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.FechaIngreso)
                .HasColumnType("datetime")
                .HasColumnName("fecha_ingreso");
            entity.Property(e => e.FechaReserva)
                .HasColumnType("datetime")
                .HasColumnName("fecha_reserva");
            entity.Property(e => e.FechaSalida)
                .HasColumnType("datetime")
                .HasColumnName("fecha_salida");
            entity.Property(e => e.IdHabitacion).HasColumnName("id_habitacion");
            entity.Property(e => e.IdInvitado).HasColumnName("id_invitado");
            entity.Property(e => e.Subtotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("subtotal");

            entity.ComplexProperty(property => property.Total, totalBuilder =>
            {
                totalBuilder.Property(dinero => dinero.Cantidad)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("total");
                totalBuilder.Property(dinero => dinero.Divisa)
                    .HasColumnType("char(3)")
                    .HasColumnName("divisa");
            });

            entity.HasOne(d => d.Habitacion).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.IdHabitacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservas_Habitaciones");

            entity.HasOne(d => d.Invitado).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.IdInvitado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservas_Invitados");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__role__3213E83F45DD7FEE");

            entity.ToTable("role");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<TipoDocumento>(entity =>
        {
            entity.ToTable("tipo_documento");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<TipoHabitacion>(entity =>
        {
            entity.ToTable("tipo_habitacion");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Capacidad).HasColumnName("capacidad");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.PrecioNoche)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precio_noche");
        });

        modelBuilder.Entity<MensajeBandejaSalida>(entity =>
        {
            entity.ToTable("mensaje_bandeja_salida");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Contenido)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("contenido");
            entity.Property(e => e.Error)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("error");
            entity.Property(e => e.OcurrioEnUtc)
                .HasColumnType("datetime")
                .HasColumnName("ocurrio_en_utc");
            entity.Property(e => e.ProcesadoEnUtc)
                .HasColumnType("datetime")
                .HasColumnName("procesado_en_utc");
            entity.Property(e => e.Tipo)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("tipo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
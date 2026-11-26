using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WindowApp.Model;

public partial class WindowAppBdContext : DbContext
{
    public WindowAppBdContext()
    {
    }

    public WindowAppBdContext(DbContextOptions<WindowAppBdContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Component> Components { get; set; }

    public virtual DbSet<GlassFilm> GlassFilms { get; set; }

    public virtual DbSet<GlassUnit> GlassUnits { get; set; }

    public virtual DbSet<GlobalCoefficient> GlobalCoefficients { get; set; }

    public virtual DbSet<Hardware> Hardwares { get; set; }

    public virtual DbSet<Lamination> Laminations { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderCoefficient> OrderCoefficients { get; set; }

    public virtual DbSet<OrderComponent> OrderComponents { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<Profile> Profiles { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<StatusOrder> StatusOrders { get; set; }

    public virtual DbSet<TypesClient> TypesClients { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<WindowSection> WindowSections { get; set; }

    public virtual DbSet<WindowShape> WindowShapes { get; set; }

    public virtual DbSet<WindowType> WindowTypes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-SHKSOAD\\SQLEXPRESS;Database=WindowAppBD;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.IdCategory);

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.IdClient);

            entity.Property(e => e.DiscountPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.DiscountSum).HasColumnType("money");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FullName).HasColumnName("Full_Name");
            entity.Property(e => e.Phone).HasMaxLength(50);

            entity.HasOne(d => d.IdTypeClientNavigation).WithMany(p => p.Clients)
                .HasForeignKey(d => d.IdTypeClient)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Clients_TypesClients");
        });

        modelBuilder.Entity<Component>(entity =>
        {
            entity.HasKey(e => e.IdComponent);

            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.IdCategoryNavigation).WithMany(p => p.Components)
                .HasForeignKey(d => d.IdCategory)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Components_Categories");
        });

        modelBuilder.Entity<GlassFilm>(entity =>
        {
            entity.HasKey(e => e.IdGlassFilm);

            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Price).HasColumnType("money");
        });

        modelBuilder.Entity<GlassUnit>(entity =>
        {
            entity.HasKey(e => e.IdGlassUnit);

            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Price).HasColumnType("money");
        });

        modelBuilder.Entity<GlobalCoefficient>(entity =>
        {
            entity.HasKey(e => e.IdGlobCoef);

            entity.Property(e => e.Coefficient).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<Hardware>(entity =>
        {
            entity.HasKey(e => e.IdHardware);

            entity.ToTable("Hardware");

            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Price).HasColumnType("money");
        });

        modelBuilder.Entity<Lamination>(entity =>
        {
            entity.HasKey(e => e.IdLamination);

            entity.Property(e => e.Coefficient).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.NameColor).HasMaxLength(50);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.IdOrder);

            entity.Property(e => e.DiscountPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.DiscountSum).HasColumnType("money");
            entity.Property(e => e.TotalCost).HasColumnType("money");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Clients1");

            entity.HasOne(d => d.IdStatusNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_StatusOrders");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Users1");
        });

        modelBuilder.Entity<OrderCoefficient>(entity =>
        {
            entity.HasKey(e => e.IdOrderCoef);

            entity.Property(e => e.CoefAtOrder).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.IdGlobCoefNavigation).WithMany(p => p.OrderCoefficients)
                .HasForeignKey(d => d.IdGlobCoef)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderCoefficients_GlobalCoefficients");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.OrderCoefficients)
                .HasForeignKey(d => d.IdOrder)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderCoefficients_Orders");
        });

        modelBuilder.Entity<OrderComponent>(entity =>
        {
            entity.Property(e => e.PriceAtOrder).HasColumnType("money");

            entity.HasOne(d => d.IdComponentNavigation).WithMany(p => p.OrderComponents)
                .HasForeignKey(d => d.IdComponent)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderComponents_Components");

            entity.HasOne(d => d.IdOrderItemNavigation).WithMany(p => p.OrderComponents)
                .HasForeignKey(d => d.IdOrderItem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderComponents_OrderItems1");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.IdOrderItem);

            entity.Property(e => e.Area).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Perimeter).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TotalCost).HasColumnType("money");

            entity.HasOne(d => d.IdGlassFilmNavigation).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.IdGlassFilm)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_GlassFilms");

            entity.HasOne(d => d.IdGlassUnitNavigation).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.IdGlassUnit)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_GlassUnits");

            entity.HasOne(d => d.IdHardwareNavigation).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.IdHardware)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_Hardware");

            entity.HasOne(d => d.IdLaminationNavigation).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.IdLamination)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_Laminations");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.IdOrder)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_Orders");

            entity.HasOne(d => d.IdProfileNavigation).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.IdProfile)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_Profiles");

            entity.HasOne(d => d.IdShapeNavigation).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.IdShape)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_WindowShapes");
        });

        modelBuilder.Entity<Profile>(entity =>
        {
            entity.HasKey(e => e.IdProfile);

            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Price).HasColumnType("money");
            entity.Property(e => e.Unit).HasMaxLength(50);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRole);

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<StatusOrder>(entity =>
        {
            entity.HasKey(e => e.IdStatus);

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TypesClient>(entity =>
        {
            entity.HasKey(e => e.IdTypeClient);

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser);

            entity.Property(e => e.FullName).HasColumnName("Full_name");
            entity.Property(e => e.Login).HasMaxLength(50);

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        modelBuilder.Entity<WindowSection>(entity =>
        {
            entity.HasKey(e => e.IdSection);

            entity.Property(e => e.SectionCost).HasColumnType("money");
            entity.Property(e => e.SectionPosition).HasMaxLength(50);

            entity.HasOne(d => d.IdOrderItemNavigation).WithMany(p => p.WindowSections)
                .HasForeignKey(d => d.IdOrderItem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WindowSections_OrderItems");

            entity.HasOne(d => d.IdWindowTypeNavigation).WithMany(p => p.WindowSections)
                .HasForeignKey(d => d.IdWindowType)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WindowSections_WindowType");
        });

        modelBuilder.Entity<WindowShape>(entity =>
        {
            entity.HasKey(e => e.IdShape);

            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.ShapeCoefficient).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<WindowType>(entity =>
        {
            entity.HasKey(e => e.IdWindowType);

            entity.ToTable("WindowType");

            entity.Property(e => e.Coefficient).HasColumnType("decimal(5, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TrafficControlSystem.Models;

public  class TrafficControlDbContext : DbContext
{
    public TrafficControlDbContext()
    {
    }

    public TrafficControlDbContext(DbContextOptions<TrafficControlDbContext> options)
        : base(options)
    {
    }

    public  DbSet<ApiClient> ApiClients { get; set; }

    public  DbSet<Camera> Cameras { get; set; }

    public  DbSet<Challan> Challans { get; set; }

    public  DbSet<EmergencyOverride> EmergencyOverrides { get; set; }

    public  DbSet<Pole> Poles { get; set; }

    public  DbSet<Region> Regions { get; set; }

    public  DbSet<TrafficLog> TrafficLogs { get; set; }

    public  DbSet<TrafficRoute> TrafficRoutes { get; set; }

    public DbSet<User> Users { get; set; }
    public DbSet<RegionPoleCountDto> RegionPoleCounts { get; set; }
    public DbSet<RegionByRouteDTO> RegionByRoute { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");

    

       
    


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApiClient>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("PK__ApiClien__E67E1A04440B1D61");

            entity.HasIndex(e => e.ApiKey, "UQ__ApiClien__A4E6E18646E78A0C").IsUnique();

            entity.Property(e => e.ClientId)
                .ValueGeneratedNever()
                .HasColumnName("ClientID");
            entity.Property(e => e.ApiKey)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.AppName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RateLimitPerMin).HasDefaultValue(60);
        });

        modelBuilder.Entity<Camera>(entity =>
        {
            entity.HasKey(e => e.CameraId).HasName("PK__Cameras__F971E0E80BC6C43E");

            entity.HasIndex(e => e.StreamUrl, "UQ__Cameras__4E2724680EA330E9").IsUnique();

            entity.Property(e => e.CameraId)
                .ValueGeneratedNever()
                .HasColumnName("CameraID");
            entity.Property(e => e.InstalledDirection)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PoleId).HasColumnName("PoleID");
            entity.Property(e => e.StreamUrl)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("StreamURL");

            entity.HasOne(d => d.Pole).WithMany(p => p.Cameras)
                .HasForeignKey(d => d.PoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cameras_Poles");
        });

        modelBuilder.Entity<Challan>(entity =>
        {
            entity.HasKey(e => e.ChallanId).HasName("PK__Challans__BFB043C4398D8EEE");

            entity.HasIndex(e => e.ChallanNumber, "UQ__Challans__22173BA23C69FB99").IsUnique();

            entity.Property(e => e.ChallanId)
                .ValueGeneratedNever()
                .HasColumnName("ChallanID");
            entity.Property(e => e.CameraId).HasColumnName("CameraID");
            entity.Property(e => e.ChallanNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IssuedAt).HasColumnType("datetime");
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("UNPAID");
            entity.Property(e => e.PoleId).HasColumnName("PoleID");
            entity.Property(e => e.VehiclePlateNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ViolationType)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Camera).WithMany(p => p.Challans)
                .HasForeignKey(d => d.CameraId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Challans_Cameras");

            entity.HasOne(d => d.Pole).WithMany(p => p.Challans)
                .HasForeignKey(d => d.PoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Challans_Poles");
        });

        modelBuilder.Entity<EmergencyOverride>(entity =>
        {
            entity.HasKey(e => e.OverrideId).HasName("PK__Emergenc__37B513C431EC6D26");

            entity.Property(e => e.OverrideId)
                .ValueGeneratedNever()
                .HasColumnName("OverrideID");
            entity.Property(e => e.EmergencyType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PoleId).HasColumnName("PoleID");
            entity.Property(e => e.RouteId).HasColumnName("RouteID");
            entity.Property(e => e.TriggeredByUserId).HasColumnName("TriggeredByUserID");

            entity.HasOne(d => d.Pole).WithMany(p => p.EmergencyOverrides)
                .HasForeignKey(d => d.PoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmergencyOverrides_Poles");

            entity.HasOne(d => d.Route).WithMany(p => p.EmergencyOverrides)
                .HasForeignKey(d => d.RouteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmergencyOverrides_Routes");

            entity.HasOne(d => d.TriggeredByUser).WithMany(p => p.EmergencyOverrides)
                .HasForeignKey(d => d.TriggeredByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmergencyOverrides_Users");
        });

        modelBuilder.Entity<Pole>(entity =>
        {
            entity.HasKey(e => e.PoleId).HasName("PK__Poles__E08BDCF903317E3D");

            entity.HasIndex(e => e.UniquePoleNumber, "UQ__Poles__9BED85FB060DEAE8").IsUnique();

            entity.Property(e => e.PoleId)
                .ValueGeneratedNever()
                .HasColumnName("PoleID");
            entity.Property(e => e.RegionId).HasColumnName("RegionID");
            entity.Property(e => e.Status).HasDefaultValue(true);
            entity.Property(e => e.UniquePoleNumber)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Region).WithMany(p => p.Poles)
                .HasForeignKey(d => d.RegionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Poles_Regions");
        });

        modelBuilder.Entity<Region>(entity =>
        {
            entity.HasKey(e => e.RegionId).HasName("PK__Regions__ACD844437F60ED59");

            entity.Property(e => e.RegionId)
                .ValueGeneratedNever()
                .HasColumnName("RegionID");
            entity.Property(e => e.RegionName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.StateName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TrafficLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__TrafficL__5E5499A81BFD2C07");

            entity.Property(e => e.LogId)
                .ValueGeneratedNever()
                .HasColumnName("LogID");
            entity.Property(e => e.CameraId).HasColumnName("CameraID");
            entity.Property(e => e.CongestionLevel)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PoleId).HasColumnName("PoleID");

            entity.HasOne(d => d.Camera).WithMany(p => p.TrafficLogs)
                .HasForeignKey(d => d.CameraId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TrafficLogs_Cameras");

            entity.HasOne(d => d.Pole).WithMany(p => p.TrafficLogs)
                .HasForeignKey(d => d.PoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TrafficLogs_Poles");
        });

        modelBuilder.Entity<TrafficRoute>(entity =>
        {
            entity.HasKey(e => e.RouteId).HasName("PK__Routes__80979AAD145C0A3F");

            entity.HasIndex(e => e.RouteName, "UQ__Routes__D3FE5EDB173876EA").IsUnique();

            entity.Property(e => e.RouteId)
                .ValueGeneratedNever()
                .HasColumnName("RouteID");
            entity.Property(e => e.EndingPoint)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RegionId).HasColumnName("RegionID");
            entity.Property(e => e.RouteName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.StartingPoint)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Region).WithMany(p => p.TrafficRoutes)
                .HasForeignKey(d => d.RegionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Routes_Regions");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC2C3393D0");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("UserID");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .IsUnicode(false);
        });
        modelBuilder.Entity<RegionPoleCountDto>().HasNoKey();
        modelBuilder.Entity<RegionByRouteDTO>().HasNoKey();

    }

    
}

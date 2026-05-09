using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DairyFarm.Models;

public partial class DairyFarmContext : DbContext
{
    public DairyFarmContext()
    {
    }

    public DairyFarmContext(DbContextOptions<DairyFarmContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Animal> Animals { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeSchedule> EmployeeSchedules { get; set; }

    public virtual DbSet<MilkProduction> MilkProductions { get; set; }

    public virtual DbSet<PregnancyHistory> PregnancyHistories { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>(entity =>
        {
            entity.HasKey(e => e.AnimalId).HasName("PK__Animals__A21A732710AE84CF");

            entity.Property(e => e.AnimalId)
                .ValueGeneratedNever()
                .HasColumnName("AnimalID");
            entity.Property(e => e.Breed)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.HealthStatus)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TagNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64B8F3F400E2");

            entity.Property(e => e.CustomerId)
                .ValueGeneratedNever()
                .HasColumnName("CustomerID");
            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04FF18E8694FC");

            entity.Property(e => e.EmployeeId)
                .ValueGeneratedNever()
                .HasColumnName("EmployeeID");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Shift)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EmployeeSchedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__Employee__9C8A5B69799171AD");

            entity.Property(e => e.ScheduleId)
                .ValueGeneratedNever()
                .HasColumnName("ScheduleID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.Shift)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeSchedules)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK__EmployeeS__Emplo__5070F446");
        });

        modelBuilder.Entity<MilkProduction>(entity =>
        {
            entity.HasKey(e => e.ProductionId).HasName("PK__MilkProd__D5D9A2F5425BCB69");

            entity.ToTable("MilkProduction");

            entity.Property(e => e.ProductionId)
                .ValueGeneratedNever()
                .HasColumnName("ProductionID");
            entity.Property(e => e.AnimalId).HasColumnName("AnimalID");
            entity.Property(e => e.MilkType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.QualityMetrics)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Quantity).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Animal).WithMany(p => p.MilkProductions)
                .HasForeignKey(d => d.AnimalId)
                .HasConstraintName("FK__MilkProdu__Anima__398D8EEE");
        });

        modelBuilder.Entity<PregnancyHistory>(entity =>
        {
            entity.HasKey(e => e.PregnancyId).HasName("PK__Pregnanc__06D661081B09EA40");

            entity.ToTable("PregnancyHistory");

            entity.Property(e => e.PregnancyId)
                .ValueGeneratedNever()
                .HasColumnName("PregnancyID");
            entity.Property(e => e.AnimalId).HasColumnName("AnimalID");
            entity.Property(e => e.Outcome)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Animal).WithMany(p => p.PregnancyHistories)
                .HasForeignKey(d => d.AnimalId)
                .HasConstraintName("FK__Pregnancy__Anima__60A75C0F");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.SaleId).HasName("PK__Sales__1EE3C41FFBAD44B3");

            entity.Property(e => e.SaleId)
                .ValueGeneratedNever()
                .HasColumnName("SaleID");
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.Quantity).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Rate).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TotalAmount)
                .HasComputedColumnSql("([Quantity]*[Rate])", false)
                .HasColumnType("decimal(21, 4)");

            entity.HasOne(d => d.Customer).WithMany(p => p.Sales)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Sales__CustomerI__534D60F1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using lab4.Data.Entities;

namespace lab4.Data;

public partial class CompanyDbContext : DbContext
{
    public CompanyDbContext(DbContextOptions<CompanyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeSalaryHistory> EmployeeSalaryHistories { get; set; }

    public virtual DbSet<JobPosition> JobPositions { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderDetail> OrderDetails { get; set; }

    public virtual DbSet<Pizza> Pizzas { get; set; }

    public virtual DbSet<VwEmployeesWithPosition> VwEmployeesWithPositions { get; set; }

    public virtual DbSet<VwOrderSummary> VwOrderSummaries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__3214EC27509245FA");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.City).HasMaxLength(60);
            entity.Property(e => e.FirstName).HasMaxLength(60);
            entity.Property(e => e.LastName).HasMaxLength(60);
            entity.Property(e => e.PhoneNumber).HasMaxLength(60);
            entity.Property(e => e.PostCode).HasMaxLength(60);
            entity.Property(e => e.Street).HasMaxLength(60);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Employee__3214EC273968285E");

            entity.ToTable(tb => tb.HasTrigger("trgUpdateEmployeeRate"));

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Bonus).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.FirstName).HasMaxLength(60);
            entity.Property(e => e.HireDate).HasColumnType("datetime");
            entity.Property(e => e.LastName).HasMaxLength(60);
            entity.Property(e => e.Rate).HasColumnType("decimal(8, 2)");

            entity.HasOne(d => d.JobPositionNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.JobPosition)
                .HasConstraintName("FK_Employee_JobPosition");
        });

        modelBuilder.Entity<EmployeeSalaryHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Employee__3214EC27C2277DEB");

            entity.ToTable("EmployeeSalaryHistory");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ChangeDate).HasColumnType("datetime");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.NewRate).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.OldRate).HasColumnType("decimal(8, 2)");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeSalaryHistories)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("fk_Employee_EmployeeSalaryHistory");
        });

        modelBuilder.Entity<JobPosition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__JobPosit__3214EC27876BA9B0");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.RateFrom)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("Rate_from");
            entity.Property(e => e.RateTo)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("RATE_TO");
            entity.Property(e => e.Title).HasMaxLength(60);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Orders__3214EC27FA075FA3");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.DeliveryCity).HasMaxLength(60);
            entity.Property(e => e.DeliveryStreet).HasMaxLength(60);
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.OrderDate).HasColumnType("datetime");
            entity.Property(e => e.ShippedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Customer).WithMany(p => p.Orders)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Customer_Order");

            entity.HasOne(d => d.Employee).WithMany(p => p.Orders)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Employee_Order");
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OrderDet__3214EC27268657A9");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Comments).HasMaxLength(60);
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.PizzaId).HasColumnName("PizzaID");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(8, 2)");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_Order_OrderDetail");

            entity.HasOne(d => d.Pizza).WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.PizzaId)
                .HasConstraintName("FK_Pizza_OrderDetail");
        });

        modelBuilder.Entity<Pizza>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pizzas__3214EC27525F8FC8");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Ingredients).HasMaxLength(60);
            entity.Property(e => e.Name).HasMaxLength(60);
            entity.Property(e => e.Price).HasColumnType("decimal(8, 2)");
        });

        modelBuilder.Entity<VwEmployeesWithPosition>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_EmployeesWithPosition");

            entity.Property(e => e.FirstName).HasMaxLength(60);
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.LastName).HasMaxLength(60);
            entity.Property(e => e.Rate).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.Title).HasMaxLength(60);
        });

        modelBuilder.Entity<VwOrderSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_OrderSummary");

            entity.Property(e => e.CustomerFirstName).HasMaxLength(60);
            entity.Property(e => e.CustomerLastName).HasMaxLength(60);
            entity.Property(e => e.EmployeeFirstName).HasMaxLength(60);
            entity.Property(e => e.EmployeeLastName).HasMaxLength(60);
            entity.Property(e => e.FullPrice).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.OrderDate).HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

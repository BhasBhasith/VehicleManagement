using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VehicleManagement.Domain.Entities;

namespace VehicleManagement.Infrastructure.Data;

public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Trip> Trips => Set<Trip>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Vehicle>(entity =>
        {
            entity.ToTable("Vehicles");
            entity.HasKey(e => e.VehicleId);
            entity.Property(e => e.VehicleName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.LoadCapacity).HasPrecision(18, 2);
            entity.Property(e => e.RegistrationNumber).HasMaxLength(50).IsRequired();
            entity.Property(e => e.VehicleNumber).HasMaxLength(50).IsRequired();
            entity.Property(e => e.AssignedDriver).HasMaxLength(200);
            entity.Property(e => e.OdometerReadingInitial).HasPrecision(18, 2);
        });

        builder.Entity<Material>(entity =>
        {
            entity.ToTable("Material");
            entity.HasKey(e => e.MaterialId);
            entity.Property(e => e.MaterialName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.StandardRatePerUnit).HasPrecision(18, 2);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        builder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employees");
            entity.HasKey(e => e.EmployeeId);
            entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.EmployeeCode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.MobileNumber).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Department).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Designation).HasMaxLength(100).IsRequired();
            entity.Property(e => e.AddressLine1).HasMaxLength(300).IsRequired();
            entity.Property(e => e.AddressLine2).HasMaxLength(300);
            entity.Property(e => e.City).HasMaxLength(100).IsRequired();
            entity.Property(e => e.State).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Pincode).HasMaxLength(20).IsRequired();
            entity.Property(e => e.LicenseNumber).HasMaxLength(50);
        });

        builder.Entity<Company>(entity =>
        {
            entity.ToTable("Companies");
            entity.HasKey(e => e.CompanyId);
            entity.Property(e => e.CompanyName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.CompanyLogo).HasMaxLength(500);
            entity.Property(e => e.CompanySeal).HasMaxLength(500);
            entity.Property(e => e.CompanyPhoneNumber).HasMaxLength(20);
            entity.Property(e => e.CompanyEmailId).HasMaxLength(200);
            entity.Property(e => e.SupportEmail).HasMaxLength(200);
            entity.Property(e => e.CompanyAddress).HasMaxLength(500);
            entity.Property(e => e.Pincode).HasMaxLength(20);
            entity.Property(e => e.Website).HasMaxLength(200);
            entity.Property(e => e.GstNumber).HasMaxLength(50);
            entity.Property(e => e.PanNumber).HasMaxLength(20);
            entity.Property(e => e.BankName).HasMaxLength(200);
            entity.Property(e => e.BankAccountNumber).HasMaxLength(50);
            entity.Property(e => e.IfscCode).HasMaxLength(20);
            entity.Property(e => e.BranchName).HasMaxLength(200);
            entity.Property(e => e.AuthorizedSignatoryName).HasMaxLength(200);
            entity.Property(e => e.AuthorizedSignatureImage).HasMaxLength(500);
        });

        builder.Entity<Project>(entity =>
        {
            entity.ToTable("Projects");
            entity.HasKey(e => e.ProjectId);
            entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.ClientContactPerson).HasMaxLength(200).IsRequired();
            entity.Property(e => e.ClientPhoneNumber).HasMaxLength(20).IsRequired();
            entity.Property(e => e.ClientEmail).HasMaxLength(200).IsRequired();
            entity.Property(e => e.ProjectName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.SiteAddress).HasMaxLength(500).IsRequired();
            entity.Property(e => e.GpsLocation).HasMaxLength(200);
            entity.Property(e => e.ProjectEstimatedBudget).HasPrecision(18, 2);
            entity.Property(e => e.ProjectDescription).HasMaxLength(2000);
            entity.Property(e => e.ProjectManagerName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.ProjectManagerContact).HasMaxLength(20).IsRequired();
            entity.Property(e => e.ProjectTeamMembers).HasMaxLength(1000);
        });

        builder.Entity<Trip>(entity =>
        {
            entity.ToTable("Trips");
            entity.HasKey(e => e.TripId);
            entity.Property(e => e.DriverName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.VehicleName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.SiteLocationAddress).HasMaxLength(500).IsRequired();
            entity.Property(e => e.MaterialType).HasMaxLength(200);
            entity.Property(e => e.MaterialWeight).HasPrecision(18, 2);
            entity.Property(e => e.KmStart).HasPrecision(18, 2);
            entity.Property(e => e.KmEnd).HasPrecision(18, 2);
            entity.Property(e => e.TotalKmTravelled).HasPrecision(18, 2);
            entity.Property(e => e.FuelUsed).HasPrecision(18, 2);
            entity.Property(e => e.FuelConsumption).HasPrecision(18, 2);
            entity.Property(e => e.TollCharges).HasPrecision(18, 2);
            entity.Property(e => e.ExtraCharges).HasPrecision(18, 2);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.PayRate).HasPrecision(18, 2);
            entity.Property(e => e.DriverAdvancePayment).HasPrecision(18, 2);
            entity.Property(e => e.DriverAllowance).HasPrecision(18, 2);
            entity.Property(e => e.TotalDriverPay).HasPrecision(18, 2);
            entity.Property(e => e.ClientBillAmount).HasPrecision(18, 2);
            entity.Property(e => e.InvoiceNumber).HasMaxLength(100);
        });
    }
}

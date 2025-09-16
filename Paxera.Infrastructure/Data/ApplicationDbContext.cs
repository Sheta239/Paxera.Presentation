using Microsoft.EntityFrameworkCore;
using Paxera.Core.Entities;

namespace Paxera.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Plan> Plans { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Customer configuration
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(300);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();
            
            // One-to-one relationship with Plan
            entity.HasOne(c => c.Plan)
                  .WithOne(p => p.Customer)
                  .HasForeignKey<Plan>(p => p.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Plan configuration
        modelBuilder.Entity<Plan>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CustomerId).IsRequired();
            entity.Property(e => e.TotalCount).IsRequired();
            entity.Property(e => e.UsedCount).IsRequired();
            entity.Property(e => e.StartDate).IsRequired();
            entity.Property(e => e.ExpirationDate).IsRequired();
            entity.Property(e => e.GraceCount).IsRequired();
            entity.Property(e => e.UsedGraceCount).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var customer1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var customer2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var customer3Id = Guid.Parse("33333333-3333-3333-3333-333333333333");

        var plan1Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var plan2Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var plan3Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

        var now = DateTime.UtcNow;

        // Customers
        modelBuilder.Entity<Customer>().HasData(
            new Customer
            {
                Id = customer1Id,
                Name = "John Doe",
                Email = "john.doe@example.com",
                CreatedAt = now,
                UpdatedAt = now
            },
            new Customer
            {
                Id = customer2Id,
                Name = "Jane Smith",
                Email = "jane.smith@example.com",
                CreatedAt = now,
                UpdatedAt = now
            },
            new Customer
            {
                Id = customer3Id,
                Name = "Bob Johnson",
                Email = "bob.johnson@example.com",
                CreatedAt = now,
                UpdatedAt = now
            }
        );

        // Plans
        modelBuilder.Entity<Plan>().HasData(
            new Plan
            {
                Id = plan1Id,
                CustomerId = customer1Id,
                TotalCount = 100,
                UsedCount = 25,
                StartDate = now.AddDays(-30),
                ExpirationDate = now.AddDays(30),
                GraceCount = 10,
                UsedGraceCount = 0,
                CreatedAt = now,
                UpdatedAt = now
            },
            new Plan
            {
                Id = plan2Id,
                CustomerId = customer2Id,
                TotalCount = 50,
                UsedCount = 45,
                StartDate = now.AddDays(-60),
                ExpirationDate = now.AddDays(-5), // Expired plan
                GraceCount = 5,
                UsedGraceCount = 2,
                CreatedAt = now,
                UpdatedAt = now
            },
            new Plan
            {
                Id = plan3Id,
                CustomerId = customer3Id,
                TotalCount = 200,
                UsedCount = 180,
                StartDate = now.AddDays(-90),
                ExpirationDate = now.AddDays(-10), // Expired plan with no grace left
                GraceCount = 20,
                UsedGraceCount = 20,
                CreatedAt = now,
                UpdatedAt = now
            }
        );
    }
}

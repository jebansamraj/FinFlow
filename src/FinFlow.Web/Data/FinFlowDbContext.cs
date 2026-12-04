using FinFlow.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FinFlow.Web.Data;

public sealed class FinFlowDbContext(DbContextOptions<FinFlowDbContext> options)
    : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerAudit> CustomerAudits => Set<CustomerAudit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<Customer>()
            .HasIndex(x => x.IdentityReference)
            .IsUnique();

        modelBuilder.Entity<CustomerAudit>()
            .HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

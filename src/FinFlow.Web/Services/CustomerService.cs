using FinFlow.Web.Data;
using FinFlow.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FinFlow.Web.Services;

public sealed class CustomerService(FinFlowDbContext db) : ICustomerService
{
    public async Task<IReadOnlyList<Customer>> SearchAsync(
        string? search, CustomerStatus? status, CancellationToken cancellationToken = default)
    {
        var query = db.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.FirstName.Contains(term) ||
                x.LastName.Contains(term) ||
                x.Email.Contains(term) ||
                x.IdentityReference.Contains(term));
        }

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        return await query
            .OrderByDescending(x => x.CreatedUtc)
            .Take(200)
            .ToListAsync(cancellationToken);
    }

    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Customers.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<Customer> CreateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        customer.FirstName = customer.FirstName.Trim();
        customer.LastName = customer.LastName.Trim();
        customer.Email = customer.Email.Trim().ToLowerInvariant();
        customer.IdentityReference = customer.IdentityReference.Trim().ToUpperInvariant();
        customer.CreatedUtc = DateTime.UtcNow;
        customer.UpdatedUtc = customer.CreatedUtc;

        db.Customers.Add(customer);
        db.CustomerAudits.Add(new CustomerAudit
        {
            Customer = customer,
            Action = "CustomerCreated",
            Details = "Customer onboarding record created."
        });

        await db.SaveChangesAsync(cancellationToken);
        return customer;
    }

    public async Task<bool> UpdateStatusAsync(
        int id, CustomerStatus status, CancellationToken cancellationToken = default)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (customer is null) return false;

        var previousStatus = customer.Status;
        customer.Status = status;
        customer.UpdatedUtc = DateTime.UtcNow;
        db.CustomerAudits.Add(new CustomerAudit
        {
            CustomerId = id,
            Action = "StatusChanged",
            Details = $"Status changed from {previousStatus} to {status}."
        });

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}

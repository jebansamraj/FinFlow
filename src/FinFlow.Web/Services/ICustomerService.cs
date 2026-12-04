using FinFlow.Web.Models;

namespace FinFlow.Web.Services;

public interface ICustomerService
{
    Task<IReadOnlyList<Customer>> SearchAsync(string? search, CustomerStatus? status, CancellationToken cancellationToken = default);
    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Customer> CreateAsync(Customer customer, CancellationToken cancellationToken = default);
    Task<bool> UpdateStatusAsync(int id, CustomerStatus status, CancellationToken cancellationToken = default);
}

namespace FinFlow.Web.Models;

public sealed class CustomerAudit
{
    public long Id { get; set; }
    public int CustomerId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public Customer? Customer { get; set; }
}

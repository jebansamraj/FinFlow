using System.ComponentModel.DataAnnotations;

namespace FinFlow.Web.Models;

public enum CustomerStatus
{
    Draft = 0,
    Submitted = 1,
    InReview = 2,
    Approved = 3,
    Rejected = 4
}

public sealed class Customer
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(180)]
    public string Email { get; set; } = string.Empty;

    [Phone, StringLength(25)]
    public string? PhoneNumber { get; set; }

    [Required, StringLength(30)]
    public string IdentityReference { get; set; } = string.Empty;

    public CustomerStatus Status { get; set; } = CustomerStatus.Draft;

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}

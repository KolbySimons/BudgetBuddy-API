using Microsoft.AspNetCore.Identity;

namespace budgetbuddy.API.Models.Entities;

public class User : IdentityUser<Guid>
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public virtual ICollection<Budget> Budgets { get; set; } = new List<Budget>();
    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
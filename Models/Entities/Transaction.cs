using budgetbuddy.API.Models.Enums;

namespace budgetbuddy.API.Models.Entities;

public class Transaction : BaseEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? BudgetId { get; set; }
    public Guid CategoryId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = null!;
    public DateTime TransactionDate { get; set; }
    public TransactionType Type { get; set; }
    public string? Notes { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Budget? Budget { get; set; }
    public virtual Category Category { get; set; } = null!;
}
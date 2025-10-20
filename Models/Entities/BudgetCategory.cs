namespace budgetbuddy.API.Models.Entities;

public class BudgetCategory
{
    public Guid Id { get; set; }
    public Guid BudgetId { get; set; }
    public Guid CategoryId { get; set; }
    public decimal AllocatedAmount { get; set; }
    public decimal SpentAmount { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public virtual Budget Budget { get; set; } = null!;
    public virtual Category Category { get; set; } = null!;
}
using budgetbuddy.API.Models.Enums;

namespace budgetbuddy.API.Models.Entities;

public class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public CategoryType Type { get; set; }
    public string? Icon { get; set; }
    public string? Color { get; set; }
    public bool IsSystem { get; set; } = false;
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public virtual ICollection<BudgetCategory> BudgetCategories { get; set; } = new List<BudgetCategory>();
    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
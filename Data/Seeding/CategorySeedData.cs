using budgetbuddy.API.Models.Entities;
using budgetbuddy.API.Models.Enums;

namespace budgetbuddy.API.Data.Seeding
{
    public static class CategorySeedData
    {
        private static readonly DateTime SeedTime = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public static readonly Category[] ExpenseCategories = new[]
        {
            new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Groceries", Type = CategoryType.Expense, Icon = "🛒", Color = "#667eea", IsSystem = true, CreatedAt = SeedTime },
            new Category { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Rent", Type = CategoryType.Expense, Icon = "🏠", Color = "#764ba2", IsSystem = true, CreatedAt = SeedTime },
            new Category { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Entertainment", Type = CategoryType.Expense, Icon = "🎬", Color = "#f59e0b", IsSystem = true, CreatedAt = SeedTime },
            new Category { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Transportation", Type = CategoryType.Expense, Icon = "🚗", Color = "#3b82f6", IsSystem = true, CreatedAt = SeedTime },
            new Category { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Name = "Utilities", Type = CategoryType.Expense, Icon = "⚡", Color = "#eab308", IsSystem = true, CreatedAt = SeedTime },
            new Category { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), Name = "Healthcare", Type = CategoryType.Expense, Icon = "🏥", Color = "#ef4444", IsSystem = true, CreatedAt = SeedTime },
            new Category { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), Name = "Dining Out", Type = CategoryType.Expense, Icon = "🍽️", Color = "#f97316", IsSystem = true, CreatedAt = SeedTime },
            new Category { Id = Guid.Parse("88888888-8888-8888-8888-888888888888"), Name = "Shopping", Type = CategoryType.Expense, Icon = "🛍️", Color = "#ec4899", IsSystem = true, CreatedAt = SeedTime }
        };

        public static readonly Category[] IncomeCategories = new[]
        {
            new Category { Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), Name = "Salary", Type = CategoryType.Income, Icon = "💼", Color = "#38a169", IsSystem = true, CreatedAt = SeedTime },
            new Category { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Freelance", Type = CategoryType.Income, Icon = "💰", Color = "#84cc16", IsSystem = true, CreatedAt = SeedTime },
            new Category { Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Investment", Type = CategoryType.Income, Icon = "📈", Color = "#22c55e", IsSystem = true, CreatedAt = SeedTime }
        };
    }
}
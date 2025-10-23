using budgetbuddy.API.Models.Entities;
using budgetbuddy.API.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace budgetbuddy.API.Data
{
    /// <summary>
    /// Database initializer for seeding data and ensuring database is created
    /// </summary>
    public static class DbInitializer
    {
        /// <summary>
        /// Initialize the database with migrations and seed data
        /// </summary>
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            try
            {
                // Ensure database is created and migrations are applied
                await context.Database.MigrateAsync();

                // Seed data if needed
                await SeedAsync(context);
            }
            catch (Exception ex)
            {
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An error occurred while initializing the database.");
                throw;
            }
        }

        /// <summary>
        /// Seed additional data beyond what's in OnModelCreating
        /// </summary>
        private static async Task SeedAsync(ApplicationDbContext context)
        {
            // Categories are seeded in OnModelCreating via HasData
            // This method is used for additional dynamic seeding if needed
            try
            {
                // Check if we already have data
                if (await context.Categories.AnyAsync())
                {
                    return; // Database has been seeded
                }

                // Ensure we're starting with a clean slate
                context.Categories.RemoveRange(await context.Categories.ToListAsync());
                await context.SaveChangesAsync();

                var seedTime = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

                // Create system expense categories
                var expenseCategories = new[]
                {
                    new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Groceries", Type = CategoryType.Expense, Icon = "🛒", Color = "#667eea", IsSystem = true, CreatedAt = seedTime },
                    new Category { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Rent", Type = CategoryType.Expense, Icon = "🏠", Color = "#764ba2", IsSystem = true, CreatedAt = seedTime },
                    new Category { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Entertainment", Type = CategoryType.Expense, Icon = "🎬", Color = "#f59e0b", IsSystem = true, CreatedAt = seedTime },
                    new Category { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Transportation", Type = CategoryType.Expense, Icon = "🚗", Color = "#3b82f6", IsSystem = true, CreatedAt = seedTime },
                    new Category { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Name = "Utilities", Type = CategoryType.Expense, Icon = "⚡", Color = "#eab308", IsSystem = true, CreatedAt = seedTime },
                    new Category { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), Name = "Healthcare", Type = CategoryType.Expense, Icon = "🏥", Color = "#ef4444", IsSystem = true, CreatedAt = seedTime },
                    new Category { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), Name = "Dining Out", Type = CategoryType.Expense, Icon = "🍽️", Color = "#f97316", IsSystem = true, CreatedAt = seedTime },
                    new Category { Id = Guid.Parse("88888888-8888-8888-8888-888888888888"), Name = "Shopping", Type = CategoryType.Expense, Icon = "🛍️", Color = "#ec4899", IsSystem = true, CreatedAt = seedTime }
                };

                // Create system income categories
                var incomeCategories = new[]
                {
                    new Category { Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), Name = "Salary", Type = CategoryType.Income, Icon = "💼", Color = "#38a169", IsSystem = true, CreatedAt = seedTime },
                    new Category { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Freelance", Type = CategoryType.Income, Icon = "💰", Color = "#84cc16", IsSystem = true, CreatedAt = seedTime },
                    new Category { Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Investment", Type = CategoryType.Income, Icon = "📈", Color = "#22c55e", IsSystem = true, CreatedAt = seedTime }
                };

                // Add categories to context
                await context.Categories.AddRangeAsync(expenseCategories);
                await context.Categories.AddRangeAsync(incomeCategories);

                // Save changes
                await context.SaveChangesAsync();
            }
            catch (Exception)
            {
                // Just rethrow the exception as we already have logging in the InitializeAsync method
                throw;
            }
        }

        /// <summary>
        /// Seed a demo user with sample data (useful for development)
        /// </summary>
        public static async Task SeedDemoDataAsync(ApplicationDbContext context, string passwordHash)
        {
            // Check if demo user already exists
            if (await context.Users.AnyAsync(u => u.Email == "demo@budgetbuddy.com"))
            {
                return;
            }

            // Create demo user
            var demoUser = new User
            {
                Id = Guid.NewGuid(),
                Email = "demo@budgetbuddy.com",
                UserName = "demouser",
                FirstName = "Demo",
                LastName = "User",
                DisplayName = "Demo User",
                PasswordHash = passwordHash, // This should be a properly hashed password
                CreatedAt = DateTime.UtcNow
            };

            context.Users.Add(demoUser);
            await context.SaveChangesAsync();

            // Create a sample budget for demo user
            var demoBudget = new Budget
            {
                Id = Guid.NewGuid(),
                UserId = demoUser.Id,
                Name = "January 2025 Budget",
                TotalAmount = 2500.00m,
                Period = BudgetPeriod.Monthly,
                StartDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2025, 1, 31, 23, 59, 59, DateTimeKind.Utc),
                Description = "Monthly budget for daily expenses",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            context.Budgets.Add(demoBudget);
            await context.SaveChangesAsync();

            // Get category IDs
            var groceriesId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var rentId = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var entertainmentId = Guid.Parse("33333333-3333-3333-3333-333333333333");
            var transportationId = Guid.Parse("44444444-4444-4444-4444-444444444444");

            // Allocate categories to budget
            var budgetCategories = new[]
            {
                new BudgetCategory
                {
                    Id = Guid.NewGuid(),
                    BudgetId = demoBudget.Id,
                    CategoryId = groceriesId,
                    AllocatedAmount = 500.00m,
                    SpentAmount = 320.50m,
                    CreatedAt = DateTime.UtcNow
                },
                new BudgetCategory
                {
                    Id = Guid.NewGuid(),
                    BudgetId = demoBudget.Id,
                    CategoryId = rentId,
                    AllocatedAmount = 1200.00m,
                    SpentAmount = 1200.00m,
                    CreatedAt = DateTime.UtcNow
                },
                new BudgetCategory
                {
                    Id = Guid.NewGuid(),
                    BudgetId = demoBudget.Id,
                    CategoryId = entertainmentId,
                    AllocatedAmount = 200.00m,
                    SpentAmount = 127.00m,
                    CreatedAt = DateTime.UtcNow
                },
                new BudgetCategory
                {
                    Id = Guid.NewGuid(),
                    BudgetId = demoBudget.Id,
                    CategoryId = transportationId,
                    AllocatedAmount = 300.00m,
                    SpentAmount = 200.00m,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.BudgetCategories.AddRange(budgetCategories);
            await context.SaveChangesAsync();

            // Add sample transactions
            var transactions = new[]
            {
                new Transaction
                {
                    Id = Guid.NewGuid(),
                    UserId = demoUser.Id,
                    BudgetId = demoBudget.Id,
                    CategoryId = groceriesId,
                    Amount = 87.50m,
                    Description = "Walmart groceries",
                    TransactionDate = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                    Type = TransactionType.Expense,
                    CreatedAt = DateTime.UtcNow
                },
                new Transaction
                {
                    Id = Guid.NewGuid(),
                    UserId = demoUser.Id,
                    BudgetId = demoBudget.Id,
                    CategoryId = entertainmentId,
                    Amount = 15.99m,
                    Description = "Netflix subscription",
                    TransactionDate = new DateTime(2025, 1, 14, 0, 0, 0, DateTimeKind.Utc),
                    Type = TransactionType.Expense,
                    CreatedAt = DateTime.UtcNow
                },
                new Transaction
                {
                    Id = Guid.NewGuid(),
                    UserId = demoUser.Id,
                    BudgetId = demoBudget.Id,
                    CategoryId = transportationId,
                    Amount = 45.00m,
                    Description = "Gas station",
                    TransactionDate = new DateTime(2025, 1, 13, 0, 0, 0, DateTimeKind.Utc),
                    Type = TransactionType.Expense,
                    CreatedAt = DateTime.UtcNow
                },
                new Transaction
                {
                    Id = Guid.NewGuid(),
                    UserId = demoUser.Id,
                    BudgetId = demoBudget.Id,
                    CategoryId = rentId,
                    Amount = 1200.00m,
                    Description = "Monthly rent payment",
                    TransactionDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    Type = TransactionType.Expense,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Transactions.AddRange(transactions);
            await context.SaveChangesAsync();
        }
    }
}
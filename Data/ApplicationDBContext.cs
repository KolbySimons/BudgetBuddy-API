using budgetbuddy.API.Models.Entities;
using budgetbuddy.API.Models.Enums;
using budgetbuddy.API.Data.Configurations;
using budgetbuddy.API.Data.Seeding;
using Microsoft.EntityFrameworkCore;

namespace budgetbuddy.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Budget> Budgets { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<BudgetCategory> BudgetCategories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        public override int SaveChanges()
        {
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is BaseEntity && e.State == EntityState.Added);

            foreach (var entry in entries)
            {
                var createdAtValue = entry.Property("CreatedAt").CurrentValue;
                if (createdAtValue == null ||
                    (createdAtValue is DateTime dt && dt == default))
                {
                    entry.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
                }
            }

            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is BaseEntity && e.State == EntityState.Added);

            foreach (var entry in entries)
            {
                var createdAtValue = entry.Property("CreatedAt").CurrentValue;
                if (createdAtValue == null ||
                    (createdAtValue is DateTime dt && dt == default))
                {
                    entry.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply entity configurations
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new BudgetConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionConfiguration());
            modelBuilder.ApplyConfiguration(new BudgetCategoryConfiguration());

            // Seed system categories from CategorySeedData
            modelBuilder.Entity<Category>().HasData(CategorySeedData.ExpenseCategories);
            modelBuilder.Entity<Category>().HasData(CategorySeedData.IncomeCategories);
        }


    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using budgetbuddy.API.Models.Entities;
using budgetbuddy.API.Data.Converters;

namespace budgetbuddy.API.Data.Configurations
{
       public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
       {
              public void Configure(EntityTypeBuilder<Budget> builder)
              {
                     // Table name
                     builder.ToTable("Budgets");

                     // Primary key
                     builder.HasKey(b => b.Id);

                     // Properties
                     builder.Property(b => b.Name)
                            .IsRequired()
                            .HasMaxLength(200);

                     builder.Property(b => b.TotalAmount)
                            .HasColumnType("decimal(18,2)")
                            .IsRequired();

                     builder.Property(b => b.Period)
                            .IsRequired();

                     builder.Property(b => b.StartDate)
                            .IsRequired()
                            .HasConversion<UtcDateTimeConverter>();

                     builder.Property(b => b.EndDate)
                            .IsRequired()
                            .HasConversion<UtcDateTimeConverter>();

                     builder.Property(b => b.Description)
                            .HasMaxLength(500);

                     builder.Property(b => b.IsActive)
                            .IsRequired()
                            .HasDefaultValue(true);

                     builder.Property(b => b.CreatedAt)
                            .IsRequired();

                     // Relationships
                     // One User has Many Budgets
                     builder.HasOne(b => b.User)
                            .WithMany(u => u.Budgets)
                            .HasForeignKey(b => b.UserId)
                            .OnDelete(DeleteBehavior.Cascade); // Delete budgets when user is deleted

                     // One Budget has Many BudgetCategories
                     builder.HasMany(b => b.BudgetCategories)
                            .WithOne(bc => bc.Budget)
                            .HasForeignKey(bc => bc.BudgetId)
                            .OnDelete(DeleteBehavior.Cascade);

                     // One Budget has Many Transactions
                     builder.HasMany(b => b.Transactions)
                            .WithOne(t => t.Budget)
                            .HasForeignKey(t => t.BudgetId)
                            .OnDelete(DeleteBehavior.SetNull); // Keep transactions if budget deleted

                     // Indexes for performance
                     builder.HasIndex(b => b.UserId);
                     builder.HasIndex(b => b.IsActive);
                     builder.HasIndex(b => new { b.UserId, b.IsActive })
                            .HasDatabaseName("IX_Budgets_UserId_IsActive");
              }
       }
}
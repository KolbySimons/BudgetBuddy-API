using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using budgetbuddy.API.Models.Entities;
using budgetbuddy.API.Data.Converters;

namespace budgetbuddy.API.Data.Configurations
{
       public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
       {
              public void Configure(EntityTypeBuilder<Transaction> builder)
              {
                     // Table name
                     builder.ToTable("Transactions");

                     // Primary key
                     builder.HasKey(t => t.Id);

                     // Properties
                     builder.Property(t => t.Amount)
                            .HasColumnType("decimal(18,2)")
                            .IsRequired();

                     builder.Property(t => t.Description)
                            .IsRequired()
                            .HasMaxLength(500);

                     builder.Property(t => t.TransactionDate)
                            .IsRequired()
                            .HasConversion<UtcDateTimeConverter>();

                     builder.Property(t => t.Type)
                            .IsRequired();

                     builder.Property(t => t.Notes)
                            .HasMaxLength(1000);

                     builder.Property(t => t.CreatedAt)
                            .IsRequired();

                     // Relationships
                     builder.HasOne(t => t.User)
                            .WithMany(u => u.Transactions)
                            .HasForeignKey(t => t.UserId)
                            .OnDelete(DeleteBehavior.Cascade);

                     builder.HasOne(t => t.Budget)
                            .WithMany(b => b.Transactions)
                            .HasForeignKey(t => t.BudgetId)
                            .OnDelete(DeleteBehavior.SetNull); // BudgetId is nullable

                     builder.HasOne(t => t.Category)
                            .WithMany(c => c.Transactions)
                            .HasForeignKey(t => t.CategoryId)
                            .OnDelete(DeleteBehavior.Restrict);

                     // Indexes for performance
                     builder.HasIndex(t => t.UserId);
                     builder.HasIndex(t => t.BudgetId);
                     builder.HasIndex(t => t.CategoryId);
                     builder.HasIndex(t => t.TransactionDate);
                     builder.HasIndex(t => new { t.UserId, t.TransactionDate })
                            .HasDatabaseName("IX_Transactions_UserId_Date");
                     builder.HasIndex(t => new { t.BudgetId, t.CategoryId })
                            .HasDatabaseName("IX_Transactions_BudgetId_CategoryId");
              }
       }
}
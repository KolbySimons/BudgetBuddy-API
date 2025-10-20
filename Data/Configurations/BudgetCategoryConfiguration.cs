using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using budgetbuddy.API.Models.Entities;
using budgetbuddy.API.Data.Converters;

namespace budgetbuddy.API.Data.Configurations
{
       public class BudgetCategoryConfiguration : IEntityTypeConfiguration<BudgetCategory>
       {
              public void Configure(EntityTypeBuilder<BudgetCategory> builder)
              {
                     // Table name
                     builder.ToTable("BudgetCategories");

                     // Primary key
                     builder.HasKey(bc => bc.Id);

                     // Properties
                     builder.Property(bc => bc.AllocatedAmount)
                            .HasColumnType("decimal(18,2)")
                            .IsRequired();

                     builder.Property(bc => bc.SpentAmount)
                            .HasColumnType("decimal(18,2)")
                            .IsRequired()
                            .HasDefaultValue(0);



                     builder.Property(bc => bc.CreatedAt)
                            .IsRequired()
                            .HasDefaultValueSql("NOW()")
                            .HasConversion<UtcDateTimeConverter>();

                     // Relationships
                     builder.HasOne(bc => bc.Budget)
                            .WithMany(b => b.BudgetCategories)
                            .HasForeignKey(bc => bc.BudgetId)
                            .OnDelete(DeleteBehavior.Cascade);

                     builder.HasOne(bc => bc.Category)
                            .WithMany(c => c.BudgetCategories)
                            .HasForeignKey(bc => bc.CategoryId)
                            .OnDelete(DeleteBehavior.Restrict); // Don't delete category if used in budget

                     // CRITICAL: Unique constraint - one category per budget
                     builder.HasIndex(bc => new { bc.BudgetId, bc.CategoryId })
                            .IsUnique()
                            .HasDatabaseName("IX_BudgetCategories_BudgetId_CategoryId_Unique");

                     // Indexes for queries
                     builder.HasIndex(bc => bc.BudgetId);
                     builder.HasIndex(bc => bc.CategoryId);
              }
       }
}
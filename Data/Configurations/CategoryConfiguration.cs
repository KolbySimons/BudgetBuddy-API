using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using budgetbuddy.API.Models.Entities;

namespace budgetbuddy.API.Data.Configurations
{
       public class CategoryConfiguration : IEntityTypeConfiguration<Category>
       {
              public void Configure(EntityTypeBuilder<Category> builder)
              {
                     // Table name
                     builder.ToTable("Categories");

                     // Primary key
                     builder.HasKey(c => c.Id);

                     // Properties
                     builder.Property(c => c.Name)
                            .IsRequired()
                            .HasMaxLength(100);

                     builder.Property(c => c.Type)
                            .IsRequired();

                     builder.Property(c => c.Icon)
                            .HasMaxLength(50);

                     builder.Property(c => c.Color)
                            .HasMaxLength(7); // Hex color #FFFFFF

                     builder.Property(c => c.IsSystem)
                            .IsRequired()
                            .HasDefaultValue(false);

                     builder.Property(c => c.CreatedAt)
                            .IsRequired();

                     // Unique constraint - category names must be unique
                     builder.HasIndex(c => c.Name)
                            .IsUnique();

                     // Index for filtering by type
                     builder.HasIndex(c => c.Type);
              }
       }
}
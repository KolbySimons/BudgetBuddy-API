using System;
using System.ComponentModel.DataAnnotations;

namespace budgetbuddy.API.DTOs
{
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Category name is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Category name must be between 1 and 100 characters")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Category type is required")]
        public required CategoryType Type { get; set; }

        [StringLength(50, ErrorMessage = "Icon cannot exceed 50 characters")]
        public string? Icon { get; set; }

        [StringLength(7, ErrorMessage = "Color must be in hex format (#RRGGBB)")]
        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Color must be a valid hex color (e.g., #667eea)")]
        public string? Color { get; set; }
    }

    public class UpdateCategoryDto
    {
        [Required(ErrorMessage = "Category name is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Category name must be between 1 and 100 characters")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Category type is required")]
        public required CategoryType Type { get; set; }

        [StringLength(50, ErrorMessage = "Icon cannot exceed 50 characters")]
        public string? Icon { get; set; }

        [StringLength(7, ErrorMessage = "Color must be in hex format (#RRGGBB)")]
        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Color must be a valid hex color (e.g., #667eea)")]
        public string? Color { get; set; }
    }

    public class CategoryDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required CategoryType Type { get; set; }
        public required string Icon { get; set; }
        public required string Color { get; set; }
        public required bool IsSystem { get; set; }
        public required DateTime CreatedAt { get; set; }
    }

    public enum CategoryType
    {
        Expense = 0,
        Income = 1
    }
}
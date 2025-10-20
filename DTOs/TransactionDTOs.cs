using System;
using System.ComponentModel.DataAnnotations;
using budgetbuddy.API.Models.Enums;

namespace budgetbuddy.API.DTOs
{
    public class CreateTransactionDto
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, MinimumLength = 1, ErrorMessage = "Description must be between 1 and 500 characters")]
        public required string Description { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public required decimal Amount { get; set; }

        [Required(ErrorMessage = "Transaction date is required")]
        public required DateTime TransactionDate { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public required Guid CategoryId { get; set; }

        public Guid? BudgetId { get; set; }

        [Required(ErrorMessage = "Transaction type is required")]
        public required TransactionType Type { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string? Notes { get; set; }
    }

    public class UpdateTransactionDto
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, MinimumLength = 1, ErrorMessage = "Description must be between 1 and 500 characters")]
        public required string Description { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public required decimal Amount { get; set; }

        [Required(ErrorMessage = "Transaction date is required")]
        public required DateTime TransactionDate { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public required Guid CategoryId { get; set; }

        public Guid? BudgetId { get; set; }

        [Required(ErrorMessage = "Transaction type is required")]
        public required TransactionType Type { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string? Notes { get; set; }
    }

    public class TransactionDto
    {
        public required Guid Id { get; set; }
        public required Guid UserId { get; set; }
        public Guid? BudgetId { get; set; }
        public required Guid CategoryId { get; set; }
        public required decimal Amount { get; set; }
        public required string Description { get; set; }
        public required DateTime TransactionDate { get; set; }
        public required TransactionType Type { get; set; }
        public string? Notes { get; set; }
        public required DateTime CreatedAt { get; set; }

        // Navigation properties
        public required CategoryDto Category { get; set; }
        public string? BudgetName { get; set; }
    }

    public class TransactionFilterDto
    {
        public Guid? BudgetId { get; set; }
        public Guid? CategoryId { get; set; }
        public TransactionType? Type { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public required int PageNumber { get; set; } = 1;
        public required int PageSize { get; set; } = 10;
    }

}
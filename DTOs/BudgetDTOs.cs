using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using budgetbuddy.API.Models.Enums;

namespace budgetbuddy.API.DTOs
{
    public class CreateBudgetDto
    {
        [Required(ErrorMessage = "Budget name is required")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Budget name must be between 1 and 200 characters")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Total amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Total amount must be greater than 0")]
        public required decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Budget period is required")]
        public required BudgetPeriod Period { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public required DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public required DateTime EndDate { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public List<BudgetCategoryAllocationDto> CategoryAllocations { get; set; } = new List<BudgetCategoryAllocationDto>();
    }

    public class UpdateBudgetDto
    {
        [Required(ErrorMessage = "Budget name is required")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Budget name must be between 1 and 200 characters")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Total amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Total amount must be greater than 0")]
        public required decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Budget period is required")]
        public required BudgetPeriod Period { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public required DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public required DateTime EndDate { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public List<BudgetCategoryAllocationDto> CategoryAllocations { get; set; } = new List<BudgetCategoryAllocationDto>();
    }

    public class BudgetDto
    {
        public required Guid Id { get; set; }
        public required Guid UserId { get; set; }
        public required string Name { get; set; }
        public required decimal TotalAmount { get; set; }
        public required BudgetPeriod Period { get; set; }
        public required DateTime StartDate { get; set; }
        public required DateTime EndDate { get; set; }
        public string? Description { get; set; }
        public required bool IsActive { get; set; }
        public required DateTime CreatedAt { get; set; }

        // Calculated properties
        public required decimal TotalSpent { get; set; }
        public required decimal TotalAllocated { get; set; }
        public required decimal Remaining { get; set; }
        public required decimal PercentageUsed { get; set; }

        // Navigation
        public List<BudgetCategoryDto> Categories { get; set; } = new List<BudgetCategoryDto>();
    }

    public class BudgetSummaryDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required decimal TotalAmount { get; set; }
        public required decimal TotalSpent { get; set; }
        public required decimal Remaining { get; set; }
        public required decimal PercentageUsed { get; set; }
        public required BudgetPeriod Period { get; set; }
        public required DateTime StartDate { get; set; }
        public required DateTime EndDate { get; set; }
        public required bool IsActive { get; set; }
        public string? Description { get; set; }
    }

    public class BudgetCategoryAllocationDto
    {
        [Required(ErrorMessage = "Category ID is required")]
        public Guid CategoryId { get; set; }

        [Required(ErrorMessage = "Allocated amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Allocated amount must be greater than 0")]
        public decimal AllocatedAmount { get; set; }
    }

    public class BudgetCategoryDto
    {
        public required Guid Id { get; set; }
        public required Guid BudgetId { get; set; }
        public required Guid CategoryId { get; set; }
        public required decimal AllocatedAmount { get; set; }
        public required decimal SpentAmount { get; set; }
        public required decimal Remaining { get; set; }
        public required decimal PercentageUsed { get; set; }
        public required DateTime CreatedAt { get; set; }

        // Category info
        public required CategoryDto Category { get; set; }
    }

    public class BudgetFilterDto
    {
        public bool? IsActive { get; set; }
        public BudgetPeriod? Period { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

}
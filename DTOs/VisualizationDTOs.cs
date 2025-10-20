using System;
using System.Collections.Generic;
using budgetbuddy.API.DTOs;

namespace BudgetVisualization.DTOs
{
    public class BudgetVisualizationDto
    {
        public required Guid BudgetId { get; set; }
        public required string BudgetName { get; set; }
        public required decimal TotalAmount { get; set; }
        public required decimal TotalSpent { get; set; }
        public required decimal TotalAllocated { get; set; }
        public required decimal Remaining { get; set; }
        public required decimal PercentageUsed { get; set; }

        // For pie chart - allocation breakdown
        public required List<CategoryAllocationChartDto> AllocationBreakdown { get; set; } = new();

        // For bar chart - allocated vs spent
        public required List<CategoryComparisonChartDto> CategoryComparisons { get; set; } = new();

        // Detailed category progress
        public required List<BudgetCategoryDto> CategoryDetails { get; set; } = new();
    }

    public class CategoryAllocationChartDto
    {
        public required string CategoryName { get; set; }
        public required string CategoryIcon { get; set; }
        public required string CategoryColor { get; set; }
        public required decimal AllocatedAmount { get; set; }
        public required decimal Percentage { get; set; }
    }

    public class CategoryComparisonChartDto
    {
        public required string CategoryName { get; set; }
        public required string CategoryIcon { get; set; }
        public required string CategoryColor { get; set; }
        public required decimal AllocatedAmount { get; set; }
        public required decimal SpentAmount { get; set; }
        public required decimal Remaining { get; set; }
        public required decimal PercentageUsed { get; set; }
    }
}
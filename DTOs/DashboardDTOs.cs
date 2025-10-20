using System.Collections.Generic;
using budgetbuddy.API.DTOs;

namespace budgetbuddy.API.DTOs
{
    public class DashboardDto
    {
        public required DashboardStatsDto Stats { get; set; }
        public List<BudgetSummaryDto> ActiveBudgets { get; set; } = new List<BudgetSummaryDto>();
        public List<TransactionDto> RecentTransactions { get; set; } = new List<TransactionDto>();
    }

    public class DashboardStatsDto
    {
        public decimal TotalBudgeted { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal TotalRemaining { get; set; }
        public int ActiveBudgetCount { get; set; }
        public int TransactionCount { get; set; }
    }

    public class CategorySpendingDto
    {
        public Guid CategoryId { get; set; }
        public required string CategoryName { get; set; }
        public required string CategoryIcon { get; set; }
        public required string CategoryColor { get; set; }
        public decimal TotalAmount { get; set; }
        public int TransactionCount { get; set; }
        public decimal Percentage { get; set; }
    }

    public class MonthlySpendingDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public required string MonthName { get; set; }
        public decimal TotalAmount { get; set; }
        public int TransactionCount { get; set; }
    }

    public class BudgetHealthDto
    {
        public Guid BudgetId { get; set; }
        public required string BudgetName { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal PercentageUsed { get; set; }
        public required string Status { get; set; }
        public int DaysRemaining { get; set; }
    }
}
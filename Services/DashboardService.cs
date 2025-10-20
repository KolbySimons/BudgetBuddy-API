using budgetbuddy.API.Data;
using budgetbuddy.API.DTOs;
using budgetbuddy.API.Models.Entities;
using budgetbuddy.API.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace budgetbuddy.API.Services
{
    public class DashboardService
    {
        private readonly ApplicationDbContext _context;
        private readonly BudgetService _budgetService;
        private readonly TransactionService _transactionService;

        public DashboardService(
            ApplicationDbContext context,
            BudgetService budgetService,
            TransactionService transactionService)
        {
            _context = context;
            _budgetService = budgetService;
            _transactionService = transactionService;
        }

        // Get complete dashboard data
        public async Task<DashboardDto> GetDashboardDataAsync(Guid userId)
        {
            var stats = await GetDashboardStatsAsync(userId);
            var activeBudgets = await _budgetService.GetActiveBudgetsAsync(userId);
            var recentTransactions = await _transactionService.GetRecentTransactionsAsync(userId, 5);

            return new DashboardDto
            {
                Stats = stats,
                ActiveBudgets = activeBudgets,
                RecentTransactions = recentTransactions
            };
        }

        // Get dashboard statistics
        public async Task<DashboardStatsDto> GetDashboardStatsAsync(Guid userId)
        {
            // Get active budgets
            var activeBudgets = await _context.Budgets
                .Where(b => b.UserId == userId && b.IsActive)
                .Include(b => b.BudgetCategories)
                .ToListAsync();

            var totalBudgeted = activeBudgets.Sum(b => b.TotalAmount);
            var totalSpent = activeBudgets
                .SelectMany(b => b.BudgetCategories)
                .Sum(bc => bc.SpentAmount);
            var totalRemaining = totalBudgeted - totalSpent;

            // Get transaction count for current month
            var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            var transactionCount = await _context.Transactions
                .CountAsync(t => t.UserId == userId && t.TransactionDate >= startOfMonth);

            return new DashboardStatsDto
            {
                TotalBudgeted = totalBudgeted,
                TotalSpent = totalSpent,
                TotalRemaining = totalRemaining,
                ActiveBudgetCount = activeBudgets.Count,
                TransactionCount = transactionCount
            };
        }

        // Get spending by category for a date range
        public async Task<List<CategorySpendingDto>> GetSpendingByCategoryAsync(
            Guid userId,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            IQueryable<Transaction> query = _context.Transactions
                .Where(t => t.UserId == userId && t.Type == TransactionType.Expense)
                .Include(t => t.Category);

            if (startDate.HasValue)
                query = query.Where(t => t.TransactionDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.TransactionDate <= endDate.Value);

            var categorySpending = await query
                .GroupBy(t => new
                {
                    t.CategoryId,
                    t.Category.Name,
                    t.Category.Icon,
                    t.Category.Color
                })
                .Select(g => new CategorySpendingDto
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.Name,
                    CategoryIcon = g.Key.Icon ?? "",
                    CategoryColor = g.Key.Color ?? "#000000",
                    TotalAmount = g.Sum(t => t.Amount),
                    TransactionCount = g.Count()
                })
                .OrderByDescending(c => c.TotalAmount)
                .ToListAsync();

            // Calculate percentages
            var totalSpending = categorySpending.Sum(c => c.TotalAmount);
            foreach (var item in categorySpending)
            {
                item.Percentage = totalSpending > 0 ? (item.TotalAmount / totalSpending) * 100 : 0;
            }

            return categorySpending;
        }

        // Get monthly spending trend (last 6 months)
        public async Task<List<MonthlySpendingDto>> GetMonthlySpendingTrendAsync(Guid userId, int months = 6)
        {
            var startDate = DateTime.UtcNow.AddMonths(-months).Date;

            var transactions = await _context.Transactions
                .Where(t => t.UserId == userId &&
                           t.Type == TransactionType.Expense &&
                           t.TransactionDate >= startDate)
                .ToListAsync();

            var monthlySpending = transactions
                .GroupBy(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
                .Select(g => new MonthlySpendingDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    MonthName = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy"),
                    TotalAmount = g.Sum(t => t.Amount),
                    TransactionCount = g.Count()
                })
                .OrderBy(m => m.Year)
                .ThenBy(m => m.Month)
                .ToList();

            return monthlySpending;
        }

        // Get budget health summary
        public async Task<List<BudgetHealthDto>> GetBudgetHealthAsync(Guid userId)
        {
            var activeBudgets = await _context.Budgets
                .Where(b => b.UserId == userId && b.IsActive)
                .Include(b => b.BudgetCategories)
                    .ThenInclude(bc => bc.Category)
                .ToListAsync();

            var budgetHealth = activeBudgets.Select(b =>
            {
                var totalAllocated = b.BudgetCategories.Sum(bc => bc.AllocatedAmount);
                var totalSpent = b.BudgetCategories.Sum(bc => bc.SpentAmount);
                var percentageUsed = b.TotalAmount > 0 ? (totalSpent / b.TotalAmount) * 100 : 0;

                string status;
                if (percentageUsed >= 100)
                    status = "Over Budget";
                else if (percentageUsed >= 80)
                    status = "Warning";
                else if (percentageUsed >= 50)
                    status = "On Track";
                else
                    status = "Good";

                return new BudgetHealthDto
                {
                    BudgetId = b.Id,
                    BudgetName = b.Name,
                    TotalAmount = b.TotalAmount,
                    TotalSpent = totalSpent,
                    PercentageUsed = percentageUsed,
                    Status = status,
                    DaysRemaining = (b.EndDate - DateTime.UtcNow).Days
                };
            }).ToList();

            return budgetHealth;
        }
    }
}
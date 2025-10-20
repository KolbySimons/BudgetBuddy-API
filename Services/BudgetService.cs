using budgetbuddy.API.Data;
using budgetbuddy.API.DTOs;
using budgetbuddy.API.Models.Entities;
using budgetbuddy.API.Models.Enums;
using BudgetVisualization.DTOs;
using Microsoft.EntityFrameworkCore;

namespace budgetbuddy.API.Services
{
    public class BudgetService
    {
        private readonly ApplicationDbContext _context;

        public BudgetService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all budgets for a user
        public async Task<List<BudgetDto>> GetUserBudgetsAsync(Guid userId)
        {
            var budgets = await _context.Budgets
                .Where(b => b.UserId == userId)
                .Include(b => b.BudgetCategories)
                    .ThenInclude(bc => bc.Category)
                .OrderByDescending(b => b.IsActive)
                .ThenByDescending(b => b.StartDate)
                .ToListAsync();

            return budgets.Select(MapToBudgetDto).ToList();
        }

        // Get active budgets only
        public async Task<List<BudgetSummaryDto>> GetActiveBudgetsAsync(Guid userId)
        {
            var budgets = await _context.Budgets
                .Where(b => b.UserId == userId && b.IsActive)
                .Include(b => b.BudgetCategories)
                .OrderByDescending(b => b.StartDate)
                .ToListAsync();

            return budgets.Select(MapToBudgetSummary).ToList();
        }

        // Get single budget by ID
        public async Task<BudgetDto?> GetBudgetByIdAsync(Guid budgetId, Guid userId)
        {
            var budget = await _context.Budgets
                .Include(b => b.BudgetCategories)
                    .ThenInclude(bc => bc.Category)
                .FirstOrDefaultAsync(b => b.Id == budgetId && b.UserId == userId);

            return budget != null ? MapToBudgetDto(budget) : null;
        }

        // Get budget with visualization data
        public async Task<BudgetVisualizationDto?> GetBudgetVisualizationAsync(Guid budgetId, Guid userId)
        {
            var budget = await _context.Budgets
                .Include(b => b.BudgetCategories)
                    .ThenInclude(bc => bc.Category)
                .FirstOrDefaultAsync(b => b.Id == budgetId && b.UserId == userId);

            if (budget == null) return null;

            var budgetDto = MapToBudgetDto(budget);

            return new BudgetVisualizationDto
            {
                BudgetId = budget.Id,
                BudgetName = budget.Name,
                TotalAmount = budget.TotalAmount,
                TotalSpent = budgetDto.TotalSpent,
                TotalAllocated = budgetDto.TotalAllocated,
                Remaining = budgetDto.Remaining,
                PercentageUsed = budgetDto.PercentageUsed,
                AllocationBreakdown = budgetDto.Categories.Select(c => new CategoryAllocationChartDto
                {
                    CategoryName = c.Category.Name,
                    CategoryIcon = c.Category.Icon,
                    CategoryColor = c.Category.Color,
                    AllocatedAmount = c.AllocatedAmount,
                    Percentage = budgetDto.TotalAllocated > 0 ? (c.AllocatedAmount / budgetDto.TotalAllocated) * 100 : 0
                }).ToList(),
                CategoryComparisons = budgetDto.Categories.Select(c => new CategoryComparisonChartDto
                {
                    CategoryName = c.Category.Name,
                    CategoryIcon = c.Category.Icon,
                    CategoryColor = c.Category.Color,
                    AllocatedAmount = c.AllocatedAmount,
                    SpentAmount = c.SpentAmount,
                    Remaining = c.Remaining,
                    PercentageUsed = c.PercentageUsed
                }).ToList(),
                CategoryDetails = budgetDto.Categories
            };
        }

        // Create new budget
        public async Task<BudgetDto?> CreateBudgetAsync(CreateBudgetDto dto, Guid userId)
        {
            var budget = new Budget
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Name = dto.Name,
                TotalAmount = dto.TotalAmount,
                Period = dto.Period,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Description = dto.Description,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Budgets.Add(budget);

            // Add category allocations
            if (dto.CategoryAllocations != null && dto.CategoryAllocations.Any())
            {
                foreach (var allocation in dto.CategoryAllocations)
                {
                    var budgetCategory = new BudgetCategory
                    {
                        Id = Guid.NewGuid(),
                        BudgetId = budget.Id,
                        CategoryId = allocation.CategoryId,
                        AllocatedAmount = allocation.AllocatedAmount,
                        SpentAmount = 0,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.BudgetCategories.Add(budgetCategory);
                }
            }

            await _context.SaveChangesAsync();

            return await GetBudgetByIdAsync(budget.Id, userId);
        }

        // Update budget
        public async Task<BudgetDto?> UpdateBudgetAsync(Guid budgetId, UpdateBudgetDto dto, Guid userId)
        {
            var budget = await _context.Budgets
                .Include(b => b.BudgetCategories)
                .FirstOrDefaultAsync(b => b.Id == budgetId && b.UserId == userId);

            if (budget == null) return null;

            // Update budget properties
            budget.Name = dto.Name;
            budget.TotalAmount = dto.TotalAmount;
            budget.Period = dto.Period;
            budget.StartDate = dto.StartDate;
            budget.EndDate = dto.EndDate;
            budget.Description = dto.Description;
            budget.IsActive = dto.IsActive;

            // Update category allocations
            if (dto.CategoryAllocations != null)
            {
                // Remove existing allocations
                _context.BudgetCategories.RemoveRange(budget.BudgetCategories);

                // Add new allocations
                foreach (var allocation in dto.CategoryAllocations)
                {
                    // Check if category had previous spending
                    var existingCategory = budget.BudgetCategories
                        .FirstOrDefault(bc => bc.CategoryId == allocation.CategoryId);

                    var budgetCategory = new BudgetCategory
                    {
                        Id = Guid.NewGuid(),
                        BudgetId = budget.Id,
                        CategoryId = allocation.CategoryId,
                        AllocatedAmount = allocation.AllocatedAmount,
                        SpentAmount = existingCategory?.SpentAmount ?? 0,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.BudgetCategories.Add(budgetCategory);
                }
            }

            await _context.SaveChangesAsync();

            return await GetBudgetByIdAsync(budgetId, userId);
        }

        // Delete budget
        public async Task<bool> DeleteBudgetAsync(Guid budgetId, Guid userId)
        {
            var budget = await _context.Budgets
                .FirstOrDefaultAsync(b => b.Id == budgetId && b.UserId == userId);

            if (budget == null) return false;

            _context.Budgets.Remove(budget);
            await _context.SaveChangesAsync();

            return true;
        }

        // Recalculate spent amounts for a budget
        public async Task RecalculateSpentAmountsAsync(Guid budgetId)
        {
            var budgetCategories = await _context.BudgetCategories
                .Where(bc => bc.BudgetId == budgetId)
                .ToListAsync();

            foreach (var budgetCategory in budgetCategories)
            {
                var spent = await _context.Transactions
                    .Where(t => t.BudgetId == budgetId &&
                               t.CategoryId == budgetCategory.CategoryId &&
                               t.Type == TransactionType.Expense)
                    .SumAsync(t => (decimal?)t.Amount) ?? 0;

                budgetCategory.SpentAmount = spent;
            }

            await _context.SaveChangesAsync();
        }

        // Helper: Map Budget to BudgetDto
        private BudgetDto MapToBudgetDto(Budget budget)
        {
            var totalAllocated = budget.BudgetCategories.Sum(bc => bc.AllocatedAmount);
            var totalSpent = budget.BudgetCategories.Sum(bc => bc.SpentAmount);
            var remaining = budget.TotalAmount - totalSpent;
            var percentageUsed = budget.TotalAmount > 0 ? (totalSpent / budget.TotalAmount) * 100 : 0;

            return new BudgetDto
            {
                Id = budget.Id,
                UserId = budget.UserId,
                Name = budget.Name,
                TotalAmount = budget.TotalAmount,
                Period = budget.Period,
                StartDate = budget.StartDate,
                EndDate = budget.EndDate,
                Description = budget.Description,
                IsActive = budget.IsActive,
                CreatedAt = budget.CreatedAt,
                TotalSpent = totalSpent,
                TotalAllocated = totalAllocated,
                Remaining = remaining,
                PercentageUsed = percentageUsed,
                Categories = budget.BudgetCategories.Select(bc => new BudgetCategoryDto
                {
                    Id = bc.Id,
                    BudgetId = bc.BudgetId,
                    CategoryId = bc.CategoryId,
                    AllocatedAmount = bc.AllocatedAmount,
                    SpentAmount = bc.SpentAmount,
                    Remaining = bc.AllocatedAmount - bc.SpentAmount,
                    PercentageUsed = bc.AllocatedAmount > 0 ? (bc.SpentAmount / bc.AllocatedAmount) * 100 : 0,
                    CreatedAt = bc.CreatedAt,
                    Category = new CategoryDto
                    {
                        Id = bc.Category.Id,
                        Name = bc.Category.Name,
                        Type = (DTOs.CategoryType)bc.Category.Type,
                        Icon = bc.Category.Icon ?? "",
                        Color = bc.Category.Color ?? "#000000",
                        IsSystem = bc.Category.IsSystem,
                        CreatedAt = bc.Category.CreatedAt
                    }
                }).ToList()
            };
        }

        // Helper: Map Budget to BudgetSummaryDto
        private BudgetSummaryDto MapToBudgetSummary(Budget budget)
        {
            var totalSpent = budget.BudgetCategories.Sum(bc => bc.SpentAmount);
            var remaining = budget.TotalAmount - totalSpent;
            var percentageUsed = budget.TotalAmount > 0 ? (totalSpent / budget.TotalAmount) * 100 : 0;

            return new BudgetSummaryDto
            {
                Id = budget.Id,
                Name = budget.Name,
                TotalAmount = budget.TotalAmount,
                TotalSpent = totalSpent,
                Remaining = remaining,
                PercentageUsed = percentageUsed,
                Period = budget.Period,
                StartDate = budget.StartDate,
                EndDate = budget.EndDate,
                IsActive = budget.IsActive,
                Description = budget.Description
            };
        }
    }
}
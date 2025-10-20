using budgetbuddy.API.Data;
using budgetbuddy.API.DTOs;
using budgetbuddy.API.Models.Entities;
using budgetbuddy.API.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace budgetbuddy.API.Services
{
    public class CategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all categories
        public async Task<List<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories
                .OrderBy(c => c.Type)
                .ThenBy(c => c.Name)
                .ToListAsync();

            return categories.Select(MapToCategoryDto).ToList();
        }

        // Get categories by type
        public async Task<List<CategoryDto>> GetCategoriesByTypeAsync(budgetbuddy.API.Models.Enums.CategoryType type)
        {
            var categories = await _context.Categories
                .Where(c => c.Type == type)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return categories.Select(MapToCategoryDto).ToList();
        }

        // Get expense categories
        public async Task<List<CategoryDto>> GetExpenseCategoriesAsync()
        {
            return await GetCategoriesByTypeAsync(budgetbuddy.API.Models.Enums.CategoryType.Expense);
        }

        // Get income categories
        public async Task<List<CategoryDto>> GetIncomeCategoriesAsync()
        {
            return await GetCategoriesByTypeAsync(budgetbuddy.API.Models.Enums.CategoryType.Income);
        }

        // Get system categories
        public async Task<List<CategoryDto>> GetSystemCategoriesAsync()
        {
            var categories = await _context.Categories
                .Where(c => c.IsSystem)
                .OrderBy(c => c.Type)
                .ThenBy(c => c.Name)
                .ToListAsync();

            return categories.Select(MapToCategoryDto).ToList();
        }

        // Get custom categories
        public async Task<List<CategoryDto>> GetCustomCategoriesAsync()
        {
            var categories = await _context.Categories
                .Where(c => !c.IsSystem)
                .OrderBy(c => c.Type)
                .ThenBy(c => c.Name)
                .ToListAsync();

            return categories.Select(MapToCategoryDto).ToList();
        }

        // Get single category by ID
        public async Task<CategoryDto> GetCategoryByIdAsync(Guid categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);
            return category != null ? MapToCategoryDto(category) : null;
        }

        // Create new category
        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto)
        {
            // Check if name already exists
            if (await _context.Categories.AnyAsync(c => c.Name.ToLower() == dto.Name.ToLower()))
            {
                return null; // Name already exists
            }

            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Type = (budgetbuddy.API.Models.Enums.CategoryType)dto.Type,
                Icon = dto.Icon,
                Color = dto.Color,
                IsSystem = false, // Custom categories are never system
                CreatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return MapToCategoryDto(category);
        }

        // Update category
        public async Task<CategoryDto> UpdateCategoryAsync(Guid categoryId, UpdateCategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(categoryId);

            if (category == null) return null;

            // Cannot update system categories
            if (category.IsSystem) return null;

            // Check if new name already exists (excluding current category)
            if (await _context.Categories.AnyAsync(c =>
                c.Id != categoryId &&
                c.Name.ToLower() == dto.Name.ToLower()))
            {
                return null; // Name already exists
            }

            category.Name = dto.Name;
            category.Type = (budgetbuddy.API.Models.Enums.CategoryType)dto.Type;
            category.Icon = dto.Icon;
            category.Color = dto.Color;

            await _context.SaveChangesAsync();

            return MapToCategoryDto(category);
        }

        // Delete category
        public async Task<bool> DeleteCategoryAsync(Guid categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);

            if (category == null) return false;

            // Cannot delete system categories
            if (category.IsSystem) return false;

            // Check if category is in use
            var isInUse = await IsCategoryInUseAsync(categoryId);
            if (isInUse) return false;

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return true;
        }

        // Check if category is in use
        public async Task<bool> IsCategoryInUseAsync(Guid categoryId)
        {
            var hasTransactions = await _context.Transactions
                .AnyAsync(t => t.CategoryId == categoryId);

            var hasBudgetCategories = await _context.BudgetCategories
                .AnyAsync(bc => bc.CategoryId == categoryId);

            return hasTransactions || hasBudgetCategories;
        }

        // Get category usage count
        public async Task<int> GetCategoryUsageCountAsync(Guid categoryId)
        {
            var transactionCount = await _context.Transactions
                .CountAsync(t => t.CategoryId == categoryId);

            var budgetCategoryCount = await _context.BudgetCategories
                .CountAsync(bc => bc.CategoryId == categoryId);

            return transactionCount + budgetCategoryCount;
        }

        // Helper: Map Category to CategoryDto
        private CategoryDto MapToCategoryDto(Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Type = (budgetbuddy.API.DTOs.CategoryType)category.Type,
                Icon = category.Icon,
                Color = category.Color,
                IsSystem = category.IsSystem,
                CreatedAt = category.CreatedAt
            };
        }
    }
}
using budgetbuddy.API.Data;
using budgetbuddy.API.DTOs;
using budgetbuddy.API.Models.Entities;
using budgetbuddy.API.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace budgetbuddy.API.Services
{
    public class TransactionService
    {
        private readonly ApplicationDbContext _context;

        public TransactionService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all transactions for a user
        public async Task<List<TransactionDto>> GetUserTransactionsAsync(Guid userId)
        {
            var transactions = await _context.Transactions
                .Where(t => t.UserId == userId)
                .Include(t => t.Category)
                .Include(t => t.Budget)
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.CreatedAt)
                .ToListAsync();

            return transactions.Select(MapToTransactionDto).ToList();
        }

        // Get recent transactions
        public async Task<List<TransactionDto>> GetRecentTransactionsAsync(Guid userId, int count = 10)
        {
            var transactions = await _context.Transactions
                .Where(t => t.UserId == userId)
                .Include(t => t.Category)
                .Include(t => t.Budget)
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.CreatedAt)
                .Take(count)
                .ToListAsync();

            return transactions.Select(MapToTransactionDto).ToList();
        }

        // Get transactions with filtering and pagination
        public async Task<PaginatedResultDto<TransactionDto>> GetFilteredTransactionsAsync(
            Guid userId,
            TransactionFilterDto filter)
        {
            var query = _context.Transactions
                .Where(t => t.UserId == userId)
                .Include(t => t.Category)
                .Include(t => t.Budget)
                .AsQueryable();

            // Apply filters
            if (filter.BudgetId.HasValue)
                query = query.Where(t => t.BudgetId == filter.BudgetId.Value);

            if (filter.CategoryId.HasValue)
                query = query.Where(t => t.CategoryId == filter.CategoryId.Value);

            if (filter.Type.HasValue)
                query = query.Where(t => t.Type == filter.Type.Value);

            if (filter.StartDate.HasValue)
                query = query.Where(t => t.TransactionDate >= filter.StartDate.Value);

            if (filter.EndDate.HasValue)
                query = query.Where(t => t.TransactionDate <= filter.EndDate.Value);

            // Get total count
            var totalCount = await query.CountAsync();

            // Apply sorting and pagination
            var transactions = await query
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var transactionDtos = transactions.Select(MapToTransactionDto).ToList();

            return new PaginatedResultDto<TransactionDto>
            {
                Items = transactionDtos,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize)
            };
        }

        // Get single transaction by ID
        public async Task<TransactionDto?> GetTransactionByIdAsync(Guid transactionId, Guid userId)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Category)
                .Include(t => t.Budget)
                .FirstOrDefaultAsync(t => t.Id == transactionId && t.UserId == userId);

            return transaction != null ? MapToTransactionDto(transaction) : null;
        }

        // Create new transaction
        public async Task<TransactionDto?> CreateTransactionAsync(CreateTransactionDto dto, Guid userId)
        {
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                BudgetId = dto.BudgetId,
                CategoryId = dto.CategoryId,
                Amount = dto.Amount,
                Description = dto.Description,
                TransactionDate = dto.TransactionDate,
                Type = dto.Type,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            // Update budget category spent amount if transaction is linked to a budget
            if (dto.BudgetId.HasValue && dto.Type == TransactionType.Expense)
            {
                await UpdateBudgetCategorySpentAmountAsync(dto.BudgetId.Value, dto.CategoryId);
            }

            return await GetTransactionByIdAsync(transaction.Id, userId);
        }

        // Update transaction
        public async Task<TransactionDto?> UpdateTransactionAsync(Guid transactionId, UpdateTransactionDto dto, Guid userId)
        {
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == transactionId && t.UserId == userId);

            if (transaction == null) return null;

            var oldBudgetId = transaction.BudgetId;
            var oldCategoryId = transaction.CategoryId;
            var oldType = transaction.Type;

            // Update transaction properties
            transaction.BudgetId = dto.BudgetId;
            transaction.CategoryId = dto.CategoryId;
            transaction.Amount = dto.Amount;
            transaction.Description = dto.Description;
            transaction.TransactionDate = dto.TransactionDate;
            transaction.Type = dto.Type;
            transaction.Notes = dto.Notes;

            await _context.SaveChangesAsync();

            // Update budget category spent amounts
            if (oldType == TransactionType.Expense && oldBudgetId.HasValue)
            {
                await UpdateBudgetCategorySpentAmountAsync(oldBudgetId.Value, oldCategoryId);
            }

            if (dto.Type == TransactionType.Expense && dto.BudgetId.HasValue)
            {
                await UpdateBudgetCategorySpentAmountAsync(dto.BudgetId.Value, dto.CategoryId);
            }

            return await GetTransactionByIdAsync(transactionId, userId);
        }

        // Delete transaction
        public async Task<bool> DeleteTransactionAsync(Guid transactionId, Guid userId)
        {
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == transactionId && t.UserId == userId);

            if (transaction == null) return false;

            var budgetId = transaction.BudgetId;
            var categoryId = transaction.CategoryId;
            var type = transaction.Type;

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();

            // Update budget category spent amount
            if (type == TransactionType.Expense && budgetId.HasValue)
            {
                await UpdateBudgetCategorySpentAmountAsync(budgetId.Value, categoryId);
            }

            return true;
        }

        // Get transaction statistics
        public async Task<object> GetTransactionStatsAsync(Guid userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Transactions.Where(t => t.UserId == userId);

            if (startDate.HasValue)
                query = query.Where(t => t.TransactionDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.TransactionDate <= endDate.Value);

            var totalExpenses = await query
                .Where(t => t.Type == TransactionType.Expense)
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            var totalIncome = await query
                .Where(t => t.Type == TransactionType.Income)
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            var transactionCount = await query.CountAsync();

            return new
            {
                TotalExpenses = totalExpenses,
                TotalIncome = totalIncome,
                NetAmount = totalIncome - totalExpenses,
                TransactionCount = transactionCount
            };
        }

        // Helper: Update budget category spent amount
        private async Task UpdateBudgetCategorySpentAmountAsync(Guid budgetId, Guid categoryId)
        {
            var budgetCategory = await _context.BudgetCategories
                .FirstOrDefaultAsync(bc => bc.BudgetId == budgetId && bc.CategoryId == categoryId);

            if (budgetCategory != null)
            {
                var spent = await _context.Transactions
                    .Where(t => t.BudgetId == budgetId &&
                               t.CategoryId == categoryId &&
                               t.Type == TransactionType.Expense)
                    .SumAsync(t => (decimal?)t.Amount) ?? 0;

                budgetCategory.SpentAmount = spent;
                await _context.SaveChangesAsync();
            }
        }

        // Helper: Map Transaction to TransactionDto
        private TransactionDto MapToTransactionDto(Transaction transaction)
        {
            return new TransactionDto
            {
                Id = transaction.Id,
                UserId = transaction.UserId,
                BudgetId = transaction.BudgetId,
                CategoryId = transaction.CategoryId,
                Amount = transaction.Amount,
                Description = transaction.Description,
                TransactionDate = transaction.TransactionDate,
                Type = transaction.Type,
                Notes = transaction.Notes,
                CreatedAt = transaction.CreatedAt,
                Category = new CategoryDto
                {
                    Id = transaction.Category.Id,
                    Name = transaction.Category.Name,
                    Type = (budgetbuddy.API.DTOs.CategoryType)transaction.Category.Type,
                    Icon = transaction.Category.Icon ?? "",
                    Color = transaction.Category.Color ?? "#000000",
                    IsSystem = transaction.Category.IsSystem,
                    CreatedAt = transaction.Category.CreatedAt
                },
                BudgetName = transaction.Budget?.Name
            };
        }
    }
}
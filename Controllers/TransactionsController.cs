using budgetbuddy.API.DTOs;
using budgetbuddy.API.Helpers;
using budgetbuddy.API.Services;
using BudgetVisualization.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetBuddy.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly TransactionService _transactionService;

        public TransactionsController(TransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        /// <summary>
        /// Get all transactions for current user
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponseDto<List<TransactionDto>>>> GetMyTransactions()
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var transactions = await _transactionService.GetUserTransactionsAsync(userId);

            return Ok(ApiResponseDto<List<TransactionDto>>.SuccessResponse(transactions));
        }

        /// <summary>
        /// Get recent transactions
        /// </summary>
        [HttpGet("recent")]
        public async Task<ActionResult<ApiResponseDto<List<TransactionDto>>>> GetRecentTransactions([FromQuery] int count = 10)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var transactions = await _transactionService.GetRecentTransactionsAsync(userId, count);

            return Ok(ApiResponseDto<List<TransactionDto>>.SuccessResponse(transactions));
        }

        /// <summary>
        /// Get filtered transactions with pagination
        /// </summary>
        [HttpPost("filter")]
        public async Task<ActionResult<ApiResponseDto<PaginatedResultDto<TransactionDto>>>> GetFilteredTransactions(
            [FromBody] TransactionFilterDto filter)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var result = await _transactionService.GetFilteredTransactionsAsync(userId, filter);

            return Ok(ApiResponseDto<PaginatedResultDto<TransactionDto>>.SuccessResponse(result));
        }

        /// <summary>
        /// Get single transaction by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponseDto<TransactionDto>>> GetTransactionById(Guid id)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var transaction = await _transactionService.GetTransactionByIdAsync(id, userId);

            if (transaction == null)
                return NotFound(ApiResponseDto<TransactionDto>.ErrorResponse("Transaction not found", "Transaction not found"));

            return Ok(ApiResponseDto<TransactionDto>.SuccessResponse(transaction));
        }

        /// <summary>
        /// Create new transaction
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponseDto<TransactionDto>>> CreateTransaction(CreateTransactionDto dto)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var transaction = await _transactionService.CreateTransactionAsync(dto, userId);

            return CreatedAtAction(
                nameof(GetTransactionById),
                new { id = transaction.Id },
                ApiResponseDto<TransactionDto>.SuccessResponse(transaction, "Transaction created successfully"));
        }

        /// <summary>
        /// Update transaction
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponseDto<TransactionDto>>> UpdateTransaction(Guid id, UpdateTransactionDto dto)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var transaction = await _transactionService.UpdateTransactionAsync(id, dto, userId);

            if (transaction == null)
                return NotFound(ApiResponseDto<TransactionDto>.ErrorResponse("Transaction not found", "Transaction not found"));

            return Ok(ApiResponseDto<TransactionDto>.SuccessResponse(transaction, "Transaction updated successfully"));
        }

        /// <summary>
        /// Delete transaction
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponseDto<object>>> DeleteTransaction(Guid id)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var result = await _transactionService.DeleteTransactionAsync(id, userId);

            if (!result)
                return NotFound(ApiResponseDto<object>.ErrorResponse("Transaction not found", "Transaction not found"));

            return Ok(ApiResponseDto<object>.SuccessResponse(null, "Transaction deleted successfully"));
        }

        /// <summary>
        /// Get transaction statistics
        /// </summary>
        [HttpGet("stats")]
        public async Task<ActionResult<ApiResponseDto<object>>> GetTransactionStats(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var stats = await _transactionService.GetTransactionStatsAsync(userId, startDate, endDate);

            return Ok(ApiResponseDto<object>.SuccessResponse(stats));
        }
    }
}
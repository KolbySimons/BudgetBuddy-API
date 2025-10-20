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
    public class BudgetsController : ControllerBase
    {
        private readonly BudgetService _budgetService;

        public BudgetsController(BudgetService budgetService)
        {
            _budgetService = budgetService;
        }

        /// <summary>
        /// Get all budgets for current user
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponseDto<List<BudgetDto>>>> GetMyBudgets()
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var budgets = await _budgetService.GetUserBudgetsAsync(userId);

            return Ok(ApiResponseDto<List<BudgetDto>>.SuccessResponse(budgets));
        }

        /// <summary>
        /// Get active budgets only
        /// </summary>
        [HttpGet("active")]
        public async Task<ActionResult<ApiResponseDto<List<BudgetSummaryDto>>>> GetActiveBudgets()
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var budgets = await _budgetService.GetActiveBudgetsAsync(userId);

            return Ok(ApiResponseDto<List<BudgetSummaryDto>>.SuccessResponse(budgets));
        }

        /// <summary>
        /// Get single budget by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponseDto<BudgetDto>>> GetBudgetById(Guid id)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var budget = await _budgetService.GetBudgetByIdAsync(id, userId);

            if (budget == null)
                return NotFound(ApiResponseDto<BudgetDto>.ErrorResponse("Budget not found", "Budget not found"));

            return Ok(ApiResponseDto<BudgetDto>.SuccessResponse(budget));
        }

        /// <summary>
        /// Get budget with visualization data
        /// </summary>
        [HttpGet("{id}/visualization")]
        public async Task<ActionResult<ApiResponseDto<BudgetVisualizationDto>>> GetBudgetVisualization(Guid id)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var visualization = await _budgetService.GetBudgetVisualizationAsync(id, userId);

            if (visualization == null)
                return NotFound(ApiResponseDto<BudgetVisualizationDto>.ErrorResponse("Budget not found", "Budget not found"));

            return Ok(ApiResponseDto<BudgetVisualizationDto>.SuccessResponse(visualization));
        }

        /// <summary>
        /// Create new budget
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponseDto<BudgetDto>>> CreateBudget(CreateBudgetDto dto)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var budget = await _budgetService.CreateBudgetAsync(dto, userId);

            if (budget == null)
                return BadRequest(ApiResponseDto<BudgetDto>.ErrorResponse("Failed to create budget", "Failed to create budget"));

            return CreatedAtAction(
                nameof(GetBudgetById),
                new { id = budget.Id },
                ApiResponseDto<BudgetDto>.SuccessResponse(budget, "Budget created successfully"));
        }

        /// <summary>
        /// Update budget
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponseDto<BudgetDto>>> UpdateBudget(Guid id, UpdateBudgetDto dto)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var budget = await _budgetService.UpdateBudgetAsync(id, dto, userId);

            if (budget == null)
                return NotFound(ApiResponseDto<BudgetDto>.ErrorResponse("Budget not found", "Budget not found"));

            return Ok(ApiResponseDto<BudgetDto>.SuccessResponse(budget, "Budget updated successfully"));
        }

        /// <summary>
        /// Delete budget
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponseDto<object?>>> DeleteBudget(Guid id)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var result = await _budgetService.DeleteBudgetAsync(id, userId);

            if (!result)
                return NotFound(ApiResponseDto<object?>.ErrorResponse("Budget not found", "Budget not found"));

            return Ok(ApiResponseDto<object?>.SuccessResponse(null, "Budget deleted successfully"));
        }

        /// <summary>
        /// Recalculate spent amounts for a budget
        /// </summary>
        [HttpPost("{id}/recalculate")]
        public async Task<ActionResult<ApiResponseDto<object?>>> RecalculateSpentAmounts(Guid id)
        {
            var userId = CookieAuthHelper.GetUserId(User);

            // Verify budget belongs to user
            var budget = await _budgetService.GetBudgetByIdAsync(id, userId);
            if (budget == null)
                return NotFound(ApiResponseDto<object?>.ErrorResponse("Budget not found", "Budget not found"));

            await _budgetService.RecalculateSpentAmountsAsync(id);

            return Ok(ApiResponseDto<object?>.SuccessResponse(null, "Spent amounts recalculated successfully"));
        }
    }
}
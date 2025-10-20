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
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _dashboardService;

        public DashboardController(DashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        /// <summary>
        /// Get complete dashboard data
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponseDto<DashboardDto>>> GetDashboard()
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var dashboard = await _dashboardService.GetDashboardDataAsync(userId);

            return Ok(ApiResponseDto<DashboardDto>.SuccessResponse(dashboard));
        }

        /// <summary>
        /// Get dashboard statistics
        /// </summary>
        [HttpGet("stats")]
        public async Task<ActionResult<ApiResponseDto<DashboardStatsDto>>> GetStats()
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var stats = await _dashboardService.GetDashboardStatsAsync(userId);

            return Ok(ApiResponseDto<DashboardStatsDto>.SuccessResponse(stats));
        }

        /// <summary>
        /// Get spending by category
        /// </summary>
        [HttpGet("spending-by-category")]
        public async Task<ActionResult<ApiResponseDto<List<CategorySpendingDto>>>> GetSpendingByCategory(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var spending = await _dashboardService.GetSpendingByCategoryAsync(userId, startDate, endDate);

            return Ok(ApiResponseDto<List<CategorySpendingDto>>.SuccessResponse(spending));
        }

        /// <summary>
        /// Get monthly spending trend
        /// </summary>
        [HttpGet("monthly-trend")]
        public async Task<ActionResult<ApiResponseDto<List<MonthlySpendingDto>>>> GetMonthlyTrend(
            [FromQuery] int months = 6)
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var trend = await _dashboardService.GetMonthlySpendingTrendAsync(userId, months);

            return Ok(ApiResponseDto<List<MonthlySpendingDto>>.SuccessResponse(trend));
        }

        /// <summary>
        /// Get budget health summary
        /// </summary>
        [HttpGet("budget-health")]
        public async Task<ActionResult<ApiResponseDto<List<BudgetHealthDto>>>> GetBudgetHealth()
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var health = await _dashboardService.GetBudgetHealthAsync(userId);

            return Ok(ApiResponseDto<List<BudgetHealthDto>>.SuccessResponse(health));
        }
    }
}
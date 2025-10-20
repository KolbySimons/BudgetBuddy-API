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
    public class CategoriesController : ControllerBase
    {
        private readonly CategoryService _categoryService;

        public CategoriesController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        /// <summary>
        /// Get all categories
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponseDto<List<CategoryDto>>>> GetAllCategories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return Ok(ApiResponseDto<List<CategoryDto>>.SuccessResponse(categories));
        }

        /// <summary>
        /// Get categories by type (expense or income)
        /// </summary>
        [HttpGet("type/{type}")]
        public async Task<ActionResult<ApiResponseDto<List<CategoryDto>>>> GetCategoriesByType(CategoryType type)
        {
            var categories = await _categoryService.GetCategoriesByTypeAsync((budgetbuddy.API.Models.Enums.CategoryType)type);
            return Ok(ApiResponseDto<List<CategoryDto>>.SuccessResponse(categories));
        }

        /// <summary>
        /// Get expense categories only
        /// </summary>
        [HttpGet("expenses")]
        public async Task<ActionResult<ApiResponseDto<List<CategoryDto>>>> GetExpenseCategories()
        {
            var categories = await _categoryService.GetExpenseCategoriesAsync();
            return Ok(ApiResponseDto<List<CategoryDto>>.SuccessResponse(categories));
        }

        /// <summary>
        /// Get income categories only
        /// </summary>
        [HttpGet("income")]
        public async Task<ActionResult<ApiResponseDto<List<CategoryDto>>>> GetIncomeCategories()
        {
            var categories = await _categoryService.GetIncomeCategoriesAsync();
            return Ok(ApiResponseDto<List<CategoryDto>>.SuccessResponse(categories));
        }

        /// <summary>
        /// Get system categories
        /// </summary>
        [HttpGet("system")]
        public async Task<ActionResult<ApiResponseDto<List<CategoryDto>>>> GetSystemCategories()
        {
            var categories = await _categoryService.GetSystemCategoriesAsync();
            return Ok(ApiResponseDto<List<CategoryDto>>.SuccessResponse(categories));
        }

        /// <summary>
        /// Get custom categories
        /// </summary>
        [HttpGet("custom")]
        public async Task<ActionResult<ApiResponseDto<List<CategoryDto>>>> GetCustomCategories()
        {
            var categories = await _categoryService.GetCustomCategoriesAsync();
            return Ok(ApiResponseDto<List<CategoryDto>>.SuccessResponse(categories));
        }

        /// <summary>
        /// Get single category by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponseDto<CategoryDto>>> GetCategoryById(Guid id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);

            if (category == null)
                return NotFound(ApiResponseDto<CategoryDto>.ErrorResponse("Category not found", "Category not found"));

            return Ok(ApiResponseDto<CategoryDto>.SuccessResponse(category));
        }

        /// <summary>
        /// Create new custom category
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponseDto<CategoryDto>>> CreateCategory(CreateCategoryDto dto)
        {
            var category = await _categoryService.CreateCategoryAsync(dto);

            if (category == null)
                return BadRequest(ApiResponseDto<CategoryDto>.ErrorResponse(
                    "Category creation failed",
                    "A category with this name already exists"));

            return CreatedAtAction(
                nameof(GetCategoryById),
                new { id = category.Id },
                ApiResponseDto<CategoryDto>.SuccessResponse(category, "Category created successfully"));
        }

        /// <summary>
        /// Update custom category (system categories cannot be updated)
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponseDto<CategoryDto>>> UpdateCategory(Guid id, UpdateCategoryDto dto)
        {
            var category = await _categoryService.UpdateCategoryAsync(id, dto);

            if (category == null)
                return BadRequest(ApiResponseDto<CategoryDto>.ErrorResponse(
                    "Category update failed",
                    "Category not found, is a system category, or name already exists"));

            return Ok(ApiResponseDto<CategoryDto>.SuccessResponse(category, "Category updated successfully"));
        }

        /// <summary>
        /// Delete custom category (system categories and categories in use cannot be deleted)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponseDto<object>>> DeleteCategory(Guid id)
        {
            var result = await _categoryService.DeleteCategoryAsync(id);

            if (!result)
                return BadRequest(ApiResponseDto<object>.ErrorResponse(
                    "Category deletion failed",
                    "Category not found, is a system category, or is currently in use"));

            return Ok(ApiResponseDto<object>.SuccessResponse(null, "Category deleted successfully"));
        }

        /// <summary>
        /// Check if category is in use
        /// </summary>
        [HttpGet("{id}/in-use")]
        public async Task<ActionResult<ApiResponseDto<object>>> IsCategoryInUse(Guid id)
        {
            var isInUse = await _categoryService.IsCategoryInUseAsync(id);
            var usageCount = await _categoryService.GetCategoryUsageCountAsync(id);

            var result = new
            {
                IsInUse = isInUse,
                UsageCount = usageCount
            };

            return Ok(ApiResponseDto<object>.SuccessResponse(result));
        }
    }
}
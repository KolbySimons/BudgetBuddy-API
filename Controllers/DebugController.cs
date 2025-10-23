using budgetbuddy.API.Data;
using budgetbuddy.API.DTOs;
using budgetbuddy.API.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BudgetBuddy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DebugController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DebugController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all users for debugging (Development only)
        /// </summary>
        [HttpGet("users")]
        public async Task<ActionResult<ApiResponseDto<object>>> GetAllUsers()
        {
            if (!HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment())
            {
                return NotFound();
            }

            var users = await _context.Users
                .Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.UserName,
                    u.FirstName,
                    u.LastName,
                    u.DisplayName,
                    u.CreatedAt,
                    HasPassword = !string.IsNullOrEmpty(u.PasswordHash),
                    PasswordHashLength = u.PasswordHash != null ? u.PasswordHash.Length : 0
                })
                .ToListAsync();

            return Ok(ApiResponseDto<object>.SuccessResponse(users));
        }

        /// <summary>
        /// Get specific user by email/username for debugging
        /// </summary>
        [HttpGet("user/{emailOrUsername}")]
        public async Task<ActionResult<ApiResponseDto<object>>> GetUser(string emailOrUsername)
        {
            if (!HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment())
            {
                return NotFound();
            }

            var user = await _context.Users
                .Where(u => u.Email == emailOrUsername || u.UserName == emailOrUsername)
                .Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.UserName,
                    u.FirstName,
                    u.LastName,
                    u.DisplayName,
                    u.CreatedAt,
                    HasPassword = !string.IsNullOrEmpty(u.PasswordHash),
                    PasswordHashLength = u.PasswordHash != null ? u.PasswordHash.Length : 0,
                    PasswordHashPreview = u.PasswordHash != null ? u.PasswordHash.Substring(0, Math.Min(20, u.PasswordHash.Length)) + "..." : null
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound(ApiResponseDto<object>.ErrorResponse("User not found", "User not found"));
            }

            return Ok(ApiResponseDto<object>.SuccessResponse(user));
        }

        /// <summary>
        /// Test password verification
        /// </summary>
        [HttpPost("test-password")]
        public async Task<ActionResult<ApiResponseDto<object>>> TestPassword([FromBody] TestPasswordDto dto)
        {
            if (!HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment())
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.EmailOrUsername || u.UserName == dto.EmailOrUsername);

            if (user == null)
            {
                return NotFound(ApiResponseDto<object>.ErrorResponse("User not found", "User not found"));
            }

            var isValid = false;
            string error = "";

            try
            {
                isValid = PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash!);
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            var result = new
            {
                UserFound = true,
                PasswordValid = isValid,
                Error = error,
                HasPasswordHash = !string.IsNullOrEmpty(user.PasswordHash),
                PasswordHashLength = user.PasswordHash?.Length ?? 0
            };

            return Ok(ApiResponseDto<object>.SuccessResponse(result));
        }

        /// <summary>
        /// Get current authentication status
        /// </summary>
        [HttpGet("auth-status")]
        public ActionResult<ApiResponseDto<object>> GetAuthStatus()
        {
            if (!HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment())
            {
                return NotFound();
            }

            var isAuthenticated = User.Identity?.IsAuthenticated ?? false;
            var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();

            var result = new
            {
                IsAuthenticated = isAuthenticated,
                AuthenticationType = User.Identity?.AuthenticationType,
                Claims = claims,
                CookieExists = Request.Cookies.ContainsKey("BudgetBuddy.Auth")
            };

            return Ok(ApiResponseDto<object>.SuccessResponse(result));
        }
    }

    public class TestPasswordDto
    {
        public required string EmailOrUsername { get; set; }
        public required string Password { get; set; }
    }
}
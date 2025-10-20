using budgetbuddy.API.Data;
using budgetbuddy.API.DTOs;
using budgetbuddy.API.Helpers;
using budgetbuddy.API.Models.Entities;
using budgetbuddy.API.Models.Enums;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BudgetBuddy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Register a new user
        /// </summary>
        [HttpPost("register")]
        public async Task<ActionResult<ApiResponseDto<UserDto>>> Register(RegisterDto dto)
        {
            // Check if email exists
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(ApiResponseDto<UserDto>.ErrorResponse("Email already exists", "Email already exists"));

            // Check if username exists
            if (await _context.Users.AnyAsync(u => u.UserName == dto.UserName))
                return BadRequest(ApiResponseDto<UserDto>.ErrorResponse("Username already exists", "Username already exists"));

            // Create user
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = dto.Email,
                UserName = dto.UserName,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DisplayName = dto.DisplayName ?? $"{dto.FirstName} {dto.LastName}",
                PasswordHash = PasswordHelper.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Sign in
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.UserName)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            var userDto = new UserDto
            {
                Id = user.Id,
                Email = user.Email ?? "",
                UserName = user.UserName ?? "",
                FirstName = user.FirstName,
                LastName = user.LastName,
                DisplayName = user.DisplayName,
                CreatedAt = user.CreatedAt
            };

            return Ok(ApiResponseDto<UserDto>.SuccessResponse(userDto, "Registration successful"));
        }

        /// <summary>
        /// Login
        /// </summary>
        [HttpPost("login")]
        public async Task<ActionResult<ApiResponseDto<UserDto>>> Login(LoginDto dto)
        {
            // Find user
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.EmailOrUsername || u.UserName == dto.EmailOrUsername);

            if (user == null || string.IsNullOrEmpty(user.PasswordHash) || !PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash))
                return Unauthorized(ApiResponseDto<UserDto>.ErrorResponse("Invalid credentials", "Invalid credentials"));

            // Sign in
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Name, user.UserName ?? "")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var properties = new AuthenticationProperties
            {
                IsPersistent = dto.RememberMe,
                ExpiresUtc = dto.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                properties);

            var userDto = new UserDto
            {
                Id = user.Id,
                Email = user.Email ?? "",
                UserName = user.UserName ?? "",
                FirstName = user.FirstName,
                LastName = user.LastName,
                DisplayName = user.DisplayName,
                CreatedAt = user.CreatedAt
            };

            return Ok(ApiResponseDto<UserDto>.SuccessResponse(userDto, "Login successful"));
        }

        /// <summary>
        /// Logout
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        public async Task<ActionResult<ApiResponseDto<object?>>> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(ApiResponseDto<object?>.SuccessResponse(null, "Logout successful"));
        }

        /// <summary>
        /// Get current user
        /// </summary>
        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<ApiResponseDto<UserDto>>> GetCurrentUser()
        {
            var userId = CookieAuthHelper.GetUserId(User);
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return NotFound(ApiResponseDto<UserDto>.ErrorResponse("User not found", "User not found"));

            var userDto = new UserDto
            {
                Id = user.Id,
                Email = user.Email ?? "",
                UserName = user.UserName ?? "",
                FirstName = user.FirstName,
                LastName = user.LastName,
                DisplayName = user.DisplayName,
                CreatedAt = user.CreatedAt
            };

            return Ok(ApiResponseDto<UserDto>.SuccessResponse(userDto));
        }
    }
}
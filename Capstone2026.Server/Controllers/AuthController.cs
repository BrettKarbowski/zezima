using Capstone2026.Server.Models;
using Capstone2026.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.RateLimiting;

namespace Capstone2026.Server.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;

        /// <summary>
        /// Initializes the authentication controller with the ASP.NET Identity services needed to manage users and sign-ins.
        /// </summary>
        /// <param name="userManager">Provides user creation, lookup, and validation support.</param>
        /// <param name="signInManager">Provides sign-in and sign-out operations for application users.</param>
        public AuthController(UserManager<User> userManager, SignInManager<User> signInManager, IEmailService emailService, IConfiguration configuration, ILogger<AuthController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Registers a new user account and signs the user in immediately upon successful creation.
        /// </summary>
        /// <param name="request">The registration payload containing the username, email, and password.</param>
        /// <returns>Returns a 200 OK response with the created user details, or a 400 Bad Request if validation fails.</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var user = new User
            {
                UserName = request.Username,
                Email = request.Email
            };

            var result = await _userManager.CreateAsync(
                user,
                request.Password
            );

            if (!result.Succeeded)
            {
                return BadRequest(new 
                {
                    errors = result.Errors.Select(e => e.Description)
                });
            }

            await _signInManager.SignInAsync(user, isPersistent: false);

            return Ok(new
            {
                userId = user.Id,
                username = user.UserName,
                email = user.Email
            });
        }

        /// <summary>
        /// Authenticates an existing user and signs them in if the provided username and password are valid.
        /// </summary>
        /// <param name="request">The login payload containing the username and password.</param>
        /// <returns>Returns a 200 OK response with the authenticated user details, or a 401 Unauthorized response for invalid credentials.</returns>
        [EnableRateLimiting("Login")]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _userManager.FindByNameAsync(request.Username);

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid username or password."
                });
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                request.Password,
                isPersistent: false,
                lockoutOnFailure: true
            );

            if (result.IsLockedOut)
            {
                return StatusCode(StatusCodes.Status429TooManyRequests, new
                {
                    message = "Your account has been temporarily locked. Please try again in 15 minutes."
                });
            }

            if (!result.Succeeded)
            {
                return Unauthorized(new
                {
                    message = "Invalid username or password."
                });
            }

            return Ok(new
            {
                userId = user.Id,
                username = user.UserName,
                email = user.Email
            });
        }

        /// <summary>
        /// Signs the currently authenticated user out of the application session.
        /// </summary>
        /// <returns>Returns a 200 OK response confirming that the user was signed out.</returns>
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return Ok(new
            {
                message = "Logged out successfully."
            });
        }

        /// <summary>
        /// Retrieves the current authenticated user's profile information.
        /// </summary>
        /// <returns>Returns the current user's account details, or a 401 Unauthorized response when no user is authenticated.</returns>
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> me()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            return Ok(new
            {
                userId = user.Id,
                username = user.UserName,
                email = user.Email
            });
        }

        /// <summary>
        /// Requests a password reset email. The response does not reveal
        /// whether an account exists for the supplied email address.
        /// </summary>
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
        {
            const string confirmationMessage =
                "If an account exists for that email address, a password reset link has been sent.";

            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null)
            {
                return Ok(new { message = confirmationMessage });
            }

            try
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var frontendUrl = _configuration["FrontendUrl"]
                    ?? "http://localhost:3000";

                var resetUrl =
                    $"{frontendUrl.TrimEnd('/')}/reset-password" +
                    $"?email={Uri.EscapeDataString(request.Email)}" +
                    $"&token={Uri.EscapeDataString(token)}";

                _logger.LogInformation("Attempting to send password reset email.");

                await _emailService.SendPasswordResetEmailAsync(
                    request.Email,
                    resetUrl);

                _logger.LogInformation("Password reset email sent successfully.");
            }
            catch (Exception ex)
            {
                // Do not log the exception or reset URL/token.
                _logger.LogError(
                    ex,
                    "Password reset email processing failed.");
            }

            return Ok(new { message = confirmationMessage });
        }

        /// <summary>
        /// Resets a user's password using an ASP.NET Identity reset token.
        /// </summary>
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null)
            {
                return BadRequest(new
                {
                    message = "This password reset link is invalid or has expired. Please request a new one."
                });
            }

            var result = await _userManager.ResetPasswordAsync(
                user,
                request.Token,
                request.NewPassword);

            if (!result.Succeeded)
            {
                // Return password-rule errors so the user can correct their
                // password, but never expose token-validation details.
                var passwordErrors = result.Errors
                    .Where(error =>
                        error.Code.StartsWith(
                            "Password",
                            StringComparison.Ordinal))
                    .Select(error => error.Description)
                    .ToArray();

                if (passwordErrors.Length > 0)
                {
                    return BadRequest(new
                    {
                        errors = passwordErrors
                    });
                }

                return BadRequest(new
                {
                    message = "This password reset link is invalid or has expired. Please request a new one."
                });
            }

            return Ok(new
            {
                message = "Your password has been reset successfully."
            });
        }
    }
}

public record RegisterRequest(string Username, string Email, string Password);

public record LoginRequest(string Username, string Password);

public record ForgotPasswordRequest([Required, EmailAddress] string Email);

public record ResetPasswordRequest([Required, EmailAddress] string Email, [Required] string Token, [Required] string NewPassword);
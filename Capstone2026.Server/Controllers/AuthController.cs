using Capstone2026.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Capstone2026.Server.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        /// <summary>
        /// Initializes the authentication controller with the ASP.NET Identity services needed to manage users and sign-ins.
        /// </summary>
        /// <param name="userManager">Provides user creation, lookup, and validation support.</param>
        /// <param name="signInManager">Provides sign-in and sign-out operations for application users.</param>
        public AuthController(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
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
    }
}

public record RegisterRequest(string Username, string Email, string Password);

public record LoginRequest(string Username, string Password);

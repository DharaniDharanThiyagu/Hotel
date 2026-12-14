
using System.Security.Claims;
using hotelListing.api.Contract.Auth;
using hotelListing.api.Data.DTO.Auth;
using hotelListing.api.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelListing.api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController(
        IAuthService authService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequestDto request,
            CancellationToken cancellationToken)
        {
            var result = await _authService.RegisterAsync(
                request,
                cancellationToken);

            return result.Match<IActionResult>(
                onSuccess: value => Ok(value),
                onFailure: errors => HandleFailure(errors)
            );
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequestDto request,
            CancellationToken cancellationToken)
        {
            var result = await _authService.LoginAsync(
                request,
                cancellationToken);

            return result.Match<IActionResult>(
                onSuccess: value => Ok(value),
                onFailure: errors => HandleFailure(errors)
            );
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser(
            CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _authService.GetCurrentUserAsync(
                userId,
                cancellationToken);

            return result.Match<IActionResult>(
                onSuccess: value => Ok(value),
                onFailure: errors => HandleFailure(errors)
            );
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordRequestDto request,
            CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _authService.ChangePasswordAsync(
                userId,
                request,
                cancellationToken);

            return result.Match<IActionResult>(
                onSuccess: _ => NoContent(),
                onFailure: errors => HandleFailure(errors)
            );
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(
            CancellationToken cancellationToken)
        {
            var result = await _authService.LogoutAsync(
                cancellationToken);

            return result.Match<IActionResult>(
                onSuccess: _ => NoContent(),
                onFailure: errors => HandleFailure(errors)
            );
        }

        private IActionResult HandleFailure(Error[] errors)
        {
            if (errors.Any(e => e.Code == "EMAIL_ALREADY_REGISTERED"))
            {
                return Conflict(errors);
            }

            if (errors.Any(e => e.Code == "USER_NOT_FOUND"))
            {
                return NotFound(errors);
            }

            return BadRequest(errors);
        }
    }
}

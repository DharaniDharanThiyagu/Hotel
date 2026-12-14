
using hotelListing.api.Contract.Auth;
using hotelListing.api.Data;
using hotelListing.api.Data.DTO.Auth;
using hotelListing.api.Results;
using Microsoft.AspNetCore.Identity;

namespace hotelListing.api.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<Result<RegisterResponseDto>> RegisterAsync(
            RegisterRequestDto request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (request == null)
            {
                return Result<RegisterResponseDto>.BadRequest(
                    AuthErrors.InvalidRegistration);
            }

            var existingUser = await _userManager.FindByEmailAsync(
                request.Email);

            if (existingUser != null)
            {
                return Result<RegisterResponseDto>.Failure(
                    AuthErrors.EmailAlreadyRegistered);
            }

            var user = new ApplicationUser
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.Email
            };

            var identityResult = await _userManager.CreateAsync(
                user,
                request.Password);

            if (!identityResult.Succeeded)
            {
                var errors = identityResult.Errors
                    .Select(error => Error.Validation(
                        error.Code,
                        error.Description))
                    .ToArray();

                return Result<RegisterResponseDto>.BadRequest(errors);
            }

            var response = new RegisterResponseDto
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                Message = "Registration successful."
            };

            return Result<RegisterResponseDto>.Success(response);
        }

        public async Task<Result<LoginResponseDto>> LoginAsync(
            LoginRequestDto request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (request == null ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return Result<LoginResponseDto>.BadRequest(
                    AuthErrors.InvalidCredentials);
            }

            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null)
            {
                return Result<LoginResponseDto>.BadRequest(
                    AuthErrors.InvalidCredentials);
            }

            var signInResult = await _signInManager.CheckPasswordSignInAsync(
                user,
                request.Password,
                lockoutOnFailure: true);

            if (signInResult.IsLockedOut)
            {
                return Result<LoginResponseDto>.BadRequest(
                    AuthErrors.AccountLocked);
            }

            if (!signInResult.Succeeded)
            {
                return Result<LoginResponseDto>.BadRequest(
                    AuthErrors.InvalidCredentials);
            }

            await _signInManager.SignInAsync(
                user,
                isPersistent: false);

            var response = new LoginResponseDto
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                Message = "Login successful."
            };

            return Result<LoginResponseDto>.Success(response);
        }

        public async Task<Result<RegisterResponseDto>> GetCurrentUserAsync(
            string userId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return Result<RegisterResponseDto>.NotFound(
                    AuthErrors.UserNotFound);
            }

            var response = new RegisterResponseDto
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                Message = "Current user retrieved successfully."
            };

            return Result<RegisterResponseDto>.Success(response);
        }

        public async Task<Result<bool>> ChangePasswordAsync(
            string userId,
            ChangePasswordRequestDto request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (request == null ||
                string.IsNullOrWhiteSpace(request.CurrentPassword) ||
                string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return Result<bool>.BadRequest(
                    AuthErrors.InvalidPasswordChange);
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return Result<bool>.NotFound(
                    AuthErrors.UserNotFound);
            }

            var identityResult = await _userManager.ChangePasswordAsync(
                user,
                request.CurrentPassword,
                request.NewPassword);

            if (!identityResult.Succeeded)
            {
                var errors = identityResult.Errors
                    .Select(error => Error.Validation(
                        error.Code,
                        error.Description))
                    .ToArray();

                return Result<bool>.BadRequest(errors);
            }

            await _signInManager.RefreshSignInAsync(user);

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> LogoutAsync(
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await _signInManager.SignOutAsync();
            return Result<bool>.Success(true);
        }
    }
}

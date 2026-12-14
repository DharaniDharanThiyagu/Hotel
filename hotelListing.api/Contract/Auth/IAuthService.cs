
using hotelListing.api.Data.DTO.Auth;
using hotelListing.api.Results;

namespace hotelListing.api.Contract.Auth
{
    public interface IAuthService
    {
        Task<Result<RegisterResponseDto>> RegisterAsync(
            RegisterRequestDto request,
            CancellationToken cancellationToken);

        Task<Result<LoginResponseDto>> LoginAsync(
            LoginRequestDto request,
            CancellationToken cancellationToken);

        Task<Result<RegisterResponseDto>> GetCurrentUserAsync(
            string userId,
            CancellationToken cancellationToken);

        Task<Result<bool>> ChangePasswordAsync(
            string userId,
            ChangePasswordRequestDto request,
            CancellationToken cancellationToken);

        Task<Result<bool>> LogoutAsync(
            CancellationToken cancellationToken);
    }
}

using Application.Features.Users.Commands.AuthenticateUserCommand.DTOs;
using Application.Features.Users.Commands.RefreshTokenCommand.DTOs;
using Application.Features.Users.DTOs;
using Application.Wrappers;

namespace Application.Interfaces
{
    public interface IAccountService
    {
        
        Task<Response<AuthenticationResponseDto>> AuthenticationAsync(AuthenticationRequestDto request, string ipAddress);
        Task<Response<AuthenticationResponseDto>> RefreshToken(RefreshTokenRequestDto request, string ipAddress);
        Task<bool> TokenIsActive(string token);
        Task<Response<bool>> LogoutAsync(string token, string ipAddress);
        Task<Dictionary<string, string>> GetFullNamesByIdsAsync(ICollection<string> ids);
        Task<string> GetEmailByIdAsync(string id);
        Task<string> GetIdByEmailAsync(string id);
    }
}

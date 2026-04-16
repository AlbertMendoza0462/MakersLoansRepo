using Application.Constants.Messages;
using Application.Enums;
using Application.Exceptions;
using Application.Features.Users.Commands.AuthenticateUserCommand.DTOs;
using Application.Features.Users.Commands.RefreshTokenCommand.DTOs;
using Application.Features.Users.DTOs;
using Application.Interfaces;
using Application.Models.User;
using Application.Wrappers;
using Domain.Constants.EntityStatusCodes;
using Domain.Settings;
using Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Identity.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager; // TODO Use this service
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly TokenService _tokenService;

        public AccountService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<ApplicationUser> signInManager, IOptions<JwtSettings> jwtSettings, IDateTimeService dateTimeService, TokenService tokenService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
        }

        private async Task<JwtSecurityToken> GenerateAccessToken(ApplicationUser user, string ipAddress)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);

            var rolesJson = JsonSerializer.Serialize(roles);

            var rolesClaims = new List<Claim>() {
                new Claim("roles", rolesJson, JsonClaimValueTypes.JsonArray)
            };

            return _tokenService.GenerateAccessToken(user, userClaims, rolesClaims, ipAddress);
        }

        public async Task<string> GetUserNameByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The id " + id));
            }

            return user.UserName;
        }

        public async Task<List<User>> GetUsers()
        {
            var users = await _userManager.Users
                .Where(u => u.Status == UserStatusCodes.Active)
                .Select(user => new User
                {
                    Id = user.Id,
                    Name = user.Name,
                    LastName = user.LastName,
                    Email = user.Email
                })
                .ToListAsync();

            return users;
        }

        public async Task<User> GetUserById(string id)
        {
            var dbUser = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id.Equals(id) && u.Status == UserStatusCodes.Active);

            var user = new User
            {
                Id = dbUser.Id,
                Name = dbUser.Name,
                LastName = dbUser.LastName,
                Email = dbUser.Email
            };

            return user;
        }

        public async Task<string> GetFullNameByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The id " + id));
            }

            return $"{user.Name} {user.LastName}";
        }

        public async Task<Dictionary<string, string>> GetFullNamesByIdsAsync(ICollection<string> ids)
        {
            var users = await _userManager.Users
                .Where(u => ids.Contains(u.Id))
                .ToDictionaryAsync(x => x.Id, x => $"{x.Name} {x.LastName}");

            return users;
        }

        public async Task<string> GetEmailByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The id " + id));
            }

            return user.Email;
        }

        public async Task<string> GetIdByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The email " + email));
            }

            return user.Id;
        }

        public async Task<string> GetIdByUserNameAsync(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The UserName " + userName));
            }

            return user.Id;
        }

        public async Task<string> GeneratePasswordResetToken(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null || user.Status != UserStatusCodes.Active)
            {
                throw new ApiException(ResponseMessages.NotExist("The UserName " + userName));
            }

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            byte[] tokenGeneratedBytes = Encoding.UTF8.GetBytes(resetToken);
            var tokenEncoded = WebEncoders.Base64UrlEncode(tokenGeneratedBytes);

            var resultSetAuthenticationTokenAsync = await _userManager.SetAuthenticationTokenAsync(user, "PasswordResetToken", $"PasswordResetToken {user.Id}", tokenEncoded);
            if (!resultSetAuthenticationTokenAsync.Succeeded)
            {
                throw new ApiException($"{resultSetAuthenticationTokenAsync.Errors}");
            }

            return tokenEncoded;
        }

        public async Task<Response<bool>> VerifyResetPasswordRequestAsync(string id, string token)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null || user.Status != UserStatusCodes.Active)
            {
                throw new ApiException(ResponseMessages.NotExist("The id " + id));
            }

            var savedToken = await _userManager.GetAuthenticationTokenAsync(user, "PasswordResetToken", $"PasswordResetToken {user.Id}");

            if (savedToken == null || !token.Equals(savedToken))
            {
                throw new ApiException(ResponseMessages.IsExpired("The token"));
            }

            var tokenDecodedBytes = WebEncoders.Base64UrlDecode(token);
            var tokenDecoded = Encoding.UTF8.GetString(tokenDecodedBytes);

            var tokenProvider = TokenOptions.DefaultProvider;
            var purpose = UserManager<ApplicationUser>.ResetPasswordTokenPurpose;

            var isValid = await _userManager.VerifyUserTokenAsync(user, tokenProvider, purpose, tokenDecoded);
            if (!isValid)
            {
                throw new ApiException(ResponseMessages.InvalidResetToken);
            }

            return new Response<bool>(isValid, ResponseMessages.ValidResetToken);
        }

        public async Task<Response<bool>> ResetPasswordAsync(string id, string token, string password)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null || user.Status != UserStatusCodes.Active)
            {
                throw new ApiException(ResponseMessages.NotExist("The id " + id));
            }

            var savedToken = await _userManager.GetAuthenticationTokenAsync(user, "PasswordResetToken", $"PasswordResetToken {user.Id}");

            if (savedToken == null || !token.Equals(savedToken))
            {
                throw new ApiException(ResponseMessages.IsExpired("The token"));
            }

            var tokenDecodedBytes = WebEncoders.Base64UrlDecode(token);
            var tokenDecoded = Encoding.UTF8.GetString(tokenDecodedBytes);

            var resultResetPasswordAsync = await _userManager.ResetPasswordAsync(user, tokenDecoded, password);
            if (!resultResetPasswordAsync.Succeeded)
            {
                throw new ApiException($"{resultResetPasswordAsync.Errors}");
            }

            var resultRemoveToken = await _userManager.RemoveAuthenticationTokenAsync(user, "PasswordResetToken", $"PasswordResetToken {user.Id}");
            if (!resultRemoveToken.Succeeded)
            {
                throw new ApiException($"{resultRemoveToken.Errors}");
            }

            return new Response<bool>(resultResetPasswordAsync.Succeeded, ResponseMessages.Reset);
        }

        public async Task<Response<bool>> ChangePasswordAsync(string id, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null || user.Status != UserStatusCodes.Active)
            {
                throw new ApiException(ResponseMessages.NotExist("The id " + id));
            }

            var currentPasswordIsCorrect = await _userManager.CheckPasswordAsync(user, currentPassword);
            if (!currentPasswordIsCorrect)
            {
                throw new ApiException(ResponseMessages.NotValidCredentials);
            }

            var resultChangePasswordAsync = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (!resultChangePasswordAsync.Succeeded)
            {
                throw new ApiException($"{resultChangePasswordAsync.Errors}");
            }

            return new Response<bool>(resultChangePasswordAsync.Succeeded, ResponseMessages.Reset);
        }

        public async Task<Response<bool>> ConfirmEmailAsync(string id, string token)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null || user.Status != UserStatusCodes.Active)
            {
                throw new ApiException(ResponseMessages.NotExist("The id " + id));
            }

            if (user.EmailConfirmed)
            {
                throw new ApiException(ResponseMessages.HadBeenConfirmed("The email"));
            }

            var savedToken = await _userManager.GetAuthenticationTokenAsync(user, "EmailAddressConfirmationToken", $"EmailAddressConfirmationToken {user.Id}");

            if (savedToken == null || !token.Equals(savedToken))
            {
                throw new ApiException(ResponseMessages.IsExpired("The token"));
            }

            var tokenDecodedBytes = WebEncoders.Base64UrlDecode(token);
            var tokenDecoded = Encoding.UTF8.GetString(tokenDecodedBytes);

            var resultConfirmEmailAsync = await _userManager.ConfirmEmailAsync(user, tokenDecoded);
            if (!resultConfirmEmailAsync.Succeeded)
            {
                throw new ApiException($"{resultConfirmEmailAsync.Errors}");
            }

            var resultRemoveToken = await _userManager.RemoveAuthenticationTokenAsync(user, "EmailAddressConfirmationToken", $"EmailAddressConfirmationToken {user.Id}");
            if (!resultRemoveToken.Succeeded)
            {
                throw new ApiException($"{resultRemoveToken.Errors}");
            }

            return new Response<bool>(resultConfirmEmailAsync.Succeeded, ResponseMessages.Confirmed);
        }

        public async Task<Response<AuthenticationResponseDto>> AuthenticationAsync(AuthenticationRequestDto request, string ipAddress)
        {
            var user = await _userManager.FindByNameAsync(request.UserName);
            if (user == null || user.Status != UserStatusCodes.Active)
            {
                throw new ApiException(ResponseMessages.NotExist("The UserName " + request.UserName));
            }

            if (!user.EmailConfirmed)
            {
                throw new ApiException(ResponseMessages.HaveNotBeenConfirmed("The email of the user " + request.UserName));
            }

            var resultPasswordSignInAsync = await _signInManager.PasswordSignInAsync(user.UserName, request.Password, false, false);
            if (!resultPasswordSignInAsync.Succeeded)
            {
                throw new ApiException(ResponseMessages.NotValidCredentials);
            }

            AuthenticationResponseDto response = await Login(user, ipAddress).ConfigureAwait(false);

            return new Response<AuthenticationResponseDto>(response, ResponseMessages.Authenticated);
        }

        public async Task<Response<bool>> LogoutAsync(string token, string ipAddress)
        {
            var tokenData = _tokenService.GetTokenData(token, false);
            var id = tokenData?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (id == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The user " + id));
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The user " + id));
            }

            var jti = tokenData?.FindFirst("jti")?.Value;
            if (jti == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The jti"));
            }

            var result = await Logout(user, jti);
            if (!result)
            {
                throw new ApiException("No se pudo cerrar la sesion");
            }

            return new Response<bool>(true, "Sesion cerrada con exito");
        }

        private async Task<bool> Logout(ApplicationUser user, string jti)
        {
            var resultRemoveAuthenticationTokenAsync = await _userManager.RemoveAuthenticationTokenAsync(user, "JWT Bearer", $"JWT Token {jti}");
            var resultRemoveAuthenticationRefreshTokenAsync = await _userManager.RemoveAuthenticationTokenAsync(user, "JWT Bearer", $"JWT Refresh Token {jti}");

            return resultRemoveAuthenticationTokenAsync.Succeeded && resultRemoveAuthenticationRefreshTokenAsync.Succeeded;
        }

        public async Task<Response<AuthenticationResponseDto>> RefreshToken(RefreshTokenRequestDto request, string ipAddress)
        {
            var tokenData = _tokenService.GetTokenData(request.Token, false);

            var jti = tokenData?.FindFirst("jti")?.Value;
            if (jti == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The jti"));
            }

            var id = tokenData?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (id == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The user " + id));
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null || user.Status != UserStatusCodes.Active)
            {
                throw new ApiException(ResponseMessages.NotExist("The user " + id));
            }

            var oldRefreshToken = await _userManager.GetAuthenticationTokenAsync(user, "JWT Bearer", $"JWT Refresh Token {jti}");
            if (request.RefreshToken != oldRefreshToken)
            {
                throw new ApiException(ResponseMessages.NotValidCredentials);
            }

            var resultLogout = await Logout(user, jti);
            if (!resultLogout)
            {
                throw new ApiException("No se pudo cerrar la sesion");
            }

            AuthenticationResponseDto response = await Login(user, ipAddress).ConfigureAwait(false);

            return new Response<AuthenticationResponseDto>(response, ResponseMessages.Authenticated);
        }

        public async Task<bool> TokenIsActive(string token) // TODO Complete and test this method
        {
            var tokenData = _tokenService.GetTokenData(token, false);

            var jti = tokenData?.FindFirst("jti")?.Value;
            if (jti == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The jti"));
            }

            var id = tokenData?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (id == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The user " + id));
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null || user.Status != UserStatusCodes.Active)
            {
                throw new ApiException(ResponseMessages.NotExist("The user " + id));
            }

            var savedToken = await _userManager.GetAuthenticationTokenAsync(user, "JWT Bearer", $"JWT Token {jti}");

            var tokenIsActive = (savedToken != null && token == savedToken);

            return tokenIsActive;
        }

        private async Task<AuthenticationResponseDto> Login(ApplicationUser user, string ipAddress)
        {
            JwtSecurityToken jwtSecurityToken = await GenerateAccessToken(user, ipAddress);
            var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

            var jti = jwtSecurityToken.Claims.FirstOrDefault(c => c.Type == "jti")?.Value;
            if (jti == null)
            {
                throw new ApiException(ResponseMessages.NotExist("The jti"));
            }

            var resultSetAuthenticationTokenAsync = await _userManager.SetAuthenticationTokenAsync(user, "JWT Bearer", $"JWT Token {jti}", accessToken);
            if (!resultSetAuthenticationTokenAsync.Succeeded)
            {
                throw new ApiException($"{resultSetAuthenticationTokenAsync.Errors}");
            }

            var refreshToken = _tokenService.GenerateRefreshToken(user, ipAddress).Token;
            var resultSetAuthenticationRefreshTokenAsync = await _userManager.SetAuthenticationTokenAsync(user, "JWT Bearer", $"JWT Refresh Token {jti}", refreshToken);
            if (!resultSetAuthenticationRefreshTokenAsync.Succeeded)
            {
                throw new ApiException($"{resultSetAuthenticationRefreshTokenAsync.Errors}");
            }

            var roleList = await _userManager.GetRolesAsync(user).ConfigureAwait(false);

            AuthenticationResponseDto response = new AuthenticationResponseDto();
            response.Id = user.Id;
            response.JwtToken = accessToken;
            response.Roles = roleList.ToList();
            response.IsVerified = user.EmailConfirmed;
            response.RefreshToken = refreshToken;

            return response;
        }
    }
}

using Application.Exceptions;
using Application.Interfaces;
using Application.Models.RefreshToken;
using Domain.Settings;
using Identity.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Identity.Services
{
    public class TokenService
    {
        private readonly JwtSettings _jwtSettings;
        private readonly IDateTimeService _dateTimeService;

        private SymmetricSecurityKey _symmetricSecurityKey { get; set; }
        private SigningCredentials _signingCredentials { get; set; }

        public TokenService(IOptions<JwtSettings> jwtSettings, IDateTimeService dateTimeService)
        {
            _jwtSettings = jwtSettings.Value;
            _dateTimeService = dateTimeService;
            _symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            _signingCredentials = new SigningCredentials(_symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
        }

        public ClaimsPrincipal? GetTokenData(string token, bool validateLifetime = true)
        {
            var validation = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = validateLifetime,
                ClockSkew = TimeSpan.Zero,
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience,
                IssuerSigningKey = _symmetricSecurityKey
            };

            try
            {
                return new JwtSecurityTokenHandler().ValidateToken(token, validation, out _);
            }
            catch (Exception e)
            {
                throw new AuthenticationException(e.Message);
            }
        }

        public JwtSecurityToken GenerateAccessToken(ApplicationUser user, IList<Claim> userClaims, List<Claim> rolesClaims, string ipAddress)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("ip", ipAddress),
            }
            .Union(userClaims)
            .Union(rolesClaims);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: _dateTimeService.NowUtc.AddMinutes(_jwtSettings.TokenDurationInMinutes),
                signingCredentials: _signingCredentials
                );

            return jwtSecurityToken;
        }

        public RefreshToken GenerateRefreshToken(ApplicationUser user, string ipAddress)
        {
            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                expires: _dateTimeService.NowUtc.AddMinutes(_jwtSettings.TokenDurationInMinutes),
                signingCredentials: _signingCredentials
                );


            return new RefreshToken
            {
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                Expires = _dateTimeService.NowUtc.AddDays(_jwtSettings.RefreshTokenDurationInDays),
                Created = _dateTimeService.NowUtc,
                CreatedByIp = ipAddress
            };
        }
    }
}

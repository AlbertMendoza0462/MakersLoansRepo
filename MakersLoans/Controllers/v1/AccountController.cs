using Application.Constants.Messages;
using Application.Features.Users.Commands.AuthenticateUserCommand;
using Application.Features.Users.Commands.AuthenticateUserCommand.DTOs;
using Application.Features.Users.Commands.LogoutCommand;
using Application.Features.Users.Commands.RefreshTokenCommand;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MakersLoans.Controllers.v1
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AccountController : BaseApiController
    {
        
        [HttpPost("Authenticate")]
        [AllowAnonymous]
        public async Task<IActionResult> AuthenticateAsync(AuthenticationRequestDto request)
        {
            return Ok(await Mediator.Send(new AuthenticateUserCommand
            {
                UserName = request.UserName,
                Password = request.Password
            }));
        }

        [HttpPost("Logout")]
        public async Task<IActionResult> LogoutAsync()
        {
            var token = HttpContext.Request.Headers.Authorization.ToString().Replace("Bearer ", "");
            return Ok(await Mediator.Send(new LogoutCommand
            {
                Token = token
            }));
        }

        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshTokenAsync(string refreshToken)
        {
            var token = HttpContext.Request.Headers.Authorization.ToString().Replace("Bearer ", "");
            return Ok(await Mediator.Send(new RefreshTokenCommand
            {
                Token = token,
                RefreshToken = refreshToken
            }));
        }
    }
}

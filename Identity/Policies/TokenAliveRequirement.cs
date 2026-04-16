using Application.Constants.Messages;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace Identity.Policies
{
    public class TokenAliveRequirement : IAuthorizationRequirement
    {
    }

    public class TokenAliveRequirementHandler : AuthorizationHandler<TokenAliveRequirement>
    {
        private readonly IAccountService _accountService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TokenAliveRequirementHandler(IAccountService accountService, IHttpContextAccessor httpContextAccessor)
        {
            _accountService = accountService;
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, TokenAliveRequirement requirement)
        {
            var token = _httpContextAccessor?.HttpContext?.Request.Headers.Authorization.ToString().Replace("Bearer ", "");

            var tokenIsEmpty = string.IsNullOrEmpty(token);

            if (!tokenIsEmpty)
            {
                var isAlive = await _accountService.TokenIsActive(token);
                if (!isAlive)
                {
                    context.Fail(new AuthorizationFailureReason(this, ResponseMessages.ClosedSession));
                }
                else
                {
                    context.Succeed(requirement);
                }
            }
        }
    }
}

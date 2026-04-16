using Application.Interfaces;
using Application.Wrappers;
using MediatR;

namespace Application.Features.Users.Commands.LogoutCommand
{
    public class LogoutCommand : IRequest<Response<bool>>
    {
        public string Token { get; set; }
    }

    public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Response<bool>>
    {
        private readonly IAccountService _accountService;
        private readonly ICurrentUserService _currentUserService;

        public LogoutCommandHandler(IAccountService accountService, ICurrentUserService currentUserService)
        {
            _accountService = accountService;
            _currentUserService = currentUserService;
        }

        public async Task<Response<bool>> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            return await _accountService.LogoutAsync(request.Token, _currentUserService.GetIpAddress());
        }
    }
}

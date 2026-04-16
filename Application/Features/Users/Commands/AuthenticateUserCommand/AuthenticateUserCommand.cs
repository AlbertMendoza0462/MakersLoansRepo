using Application.Features.Users.Commands.AuthenticateUserCommand.DTOs;
using Application.Features.Users.DTOs;
using Application.Interfaces;
using Application.Wrappers;
using MediatR;

namespace Application.Features.Users.Commands.AuthenticateUserCommand
{
    public class AuthenticateUserCommand : IRequest<Response<AuthenticationResponseDto>>
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class AuthenticateUserCommandHandler : IRequestHandler<AuthenticateUserCommand, Response<AuthenticationResponseDto>>
    {
        private readonly IAccountService _accountService;
        private readonly ICurrentUserService _currentUserService;

        public AuthenticateUserCommandHandler(IAccountService accountService, ICurrentUserService currentUserService)
        {
            _accountService = accountService;
            _currentUserService = currentUserService;
        }

        public async Task<Response<AuthenticationResponseDto>> Handle(AuthenticateUserCommand request, CancellationToken cancellationToken)
        {
            return await _accountService.AuthenticationAsync(new AuthenticationRequestDto
            {
                UserName = request.UserName,
                Password = request.Password
            }, _currentUserService.GetIpAddress());
        }
    }
}

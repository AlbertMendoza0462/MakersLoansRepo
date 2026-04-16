using Application.Features.Users.Commands.RefreshTokenCommand.DTOs;
using Application.Features.Users.DTOs;
using Application.Interfaces;
using Application.Wrappers;
using MediatR;

namespace Application.Features.Users.Commands.RefreshTokenCommand
{
    public class RefreshTokenCommand : IRequest<Response<AuthenticationResponseDto>>
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }

    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Response<AuthenticationResponseDto>>
    {
        private readonly IAccountService _accountService;
        private readonly ICurrentUserService _currentUserService;

        public RefreshTokenCommandHandler(IAccountService accountService, ICurrentUserService currentUserService)
        {
            _accountService = accountService;
            _currentUserService = currentUserService;
        }

        public async Task<Response<AuthenticationResponseDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            return await _accountService.RefreshToken(new RefreshTokenRequestDto
            {
                Token = request.Token,
                RefreshToken = request.RefreshToken
            }, _currentUserService.GetIpAddress());
        }
    }
}

namespace Application.Features.Users.Commands.AuthenticateUserCommand.DTOs
{
    public class AuthenticationRequestDto
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}

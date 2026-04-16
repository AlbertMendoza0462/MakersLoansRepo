namespace Application.Features.Users.Commands.RefreshTokenCommand.DTOs
{
    public class RefreshTokenRequestDto
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
}

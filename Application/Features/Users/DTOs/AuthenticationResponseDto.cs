namespace Application.Features.Users.DTOs
{
    public class AuthenticationResponseDto
    {
        public string Id { get; set; }
        public List<string> Roles { get; set; }
        public bool IsVerified { get; set; }
        public string JwtToken { get; set; }
        //[JsonIgnore]
        public string RefreshToken { get; set; }

    }
}

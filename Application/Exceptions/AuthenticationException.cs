using Application.Constants.Messages;

namespace Application.Exceptions
{
    public class AuthenticationException : Exception
    {
        public List<string> Errors { get; }
        public AuthenticationException() : base(ResponseMessages.NotAuthenticated)
        {
            Errors = new List<string>();
        }
        public AuthenticationException(string error) : this()
        {
            Errors.Add(error);
        }
        public AuthenticationException(List<string> errors) : this()
        {
            Errors = errors;
        }
    }
}

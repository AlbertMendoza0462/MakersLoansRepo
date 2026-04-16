using Application.Constants.Messages;

namespace Application.Exceptions
{
    public class AuthorizationException : Exception
    {
        public List<string> Errors { get; }
        public AuthorizationException() : base(ResponseMessages.NotAuthorized)
        {
            Errors = new List<string>();
        }
        public AuthorizationException(string error) : this()
        {
            Errors.Add(error);
        }
        public AuthorizationException(List<string> errors) : this()
        {
            Errors = errors;
        }
    }
}

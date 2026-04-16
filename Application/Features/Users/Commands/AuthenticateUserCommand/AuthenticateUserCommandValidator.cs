using Application.Constants.Messages;
using FluentValidation;

namespace Application.Features.Users.Commands.AuthenticateUserCommand
{
    public class AuthenticateUserCommandValidator : AbstractValidator<AuthenticateUserCommand>
    {
        public AuthenticateUserCommandValidator()
        {
            RuleFor(p => p.UserName)
                .NotEmpty().WithMessage(ValidationMessages.NotEmpty);

            RuleFor(p => p.Password)
                .NotEmpty().WithMessage(ValidationMessages.NotEmpty);
        }
    }
}

using Application.Constants.Messages;
using FluentValidation;

namespace Application.Features.Clients.Commands.CreateClientCommand
{
    public class CreateLoanPetitionCommandValidator : AbstractValidator<CreateLoanPetitionCommand>
    {
        public CreateLoanPetitionCommandValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage(ValidationMessages.NotEmpty)
                .MaximumLength(30).WithMessage(ValidationMessages.MaximumLength);

            RuleFor(p => p.LastName)
                .NotEmpty().WithMessage(ValidationMessages.NotEmpty)
                .MaximumLength(30).WithMessage(ValidationMessages.MaximumLength);

            RuleFor(p => p.RNC)
                .NotEmpty().WithMessage(ValidationMessages.NotEmpty)
                .MaximumLength(13).WithMessage(ValidationMessages.MaximumLength);

            RuleFor(p => p.BirthDate)
                .NotEmpty().WithMessage(ValidationMessages.NotEmpty);

            RuleFor(p => p.Phone)
                .NotEmpty().WithMessage(ValidationMessages.NotEmpty)
                .MaximumLength(20).WithMessage(ValidationMessages.MaximumLength);

            RuleFor(p => p.Email)
                .NotEmpty().WithMessage(ValidationMessages.NotEmpty)
                .MaximumLength(100).WithMessage(ValidationMessages.MaximumLength)
                .EmailAddress().WithMessage(ValidationMessages.EmailAddress);

            RuleFor(p => p.Address)
                .NotEmpty().WithMessage(ValidationMessages.NotEmpty)
                .MaximumLength(120).WithMessage(ValidationMessages.MaximumLength);

            RuleFor(p => p.City)
                .MaximumLength(50).WithMessage(ValidationMessages.MaximumLength);

            RuleFor(p => p.IsProvider)
                .NotNull().WithMessage(ValidationMessages.NotEmpty);

        }
    }
}

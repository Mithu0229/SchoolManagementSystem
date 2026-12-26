using SchoolManagementSystem.Application.GS.Users.Commands;

namespace SchoolManagementSystem.Application.GS.Users.FluentValidations;
public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.User.Id)
     .Cascade(CascadeMode.Stop)
     .NotNull()
     .NotEqual(Guid.Empty)
     .WithMessage("Id is required");

        RuleFor(x => x.User.FirstName)
             .NotNull()
            .NotEmpty()
            .WithMessage("User name is required.");

        RuleFor(x => x.User.Password)
            .MinimumLength(6)
            .When(x => !string.IsNullOrWhiteSpace(x.User.Password))
            .WithMessage("Password must be at least 6 characters.");

        RuleFor(x => x.User.Password)
            .NotEmpty()
            .When(x => x.User.IsSendMail)
            .WithMessage("Enter a password to send by email.");
    }
}

using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;

namespace KooliProjekt.Application.Features.Public
{
    public class UpdateMyProfileCommandValidator : AbstractValidator<UpdateMyProfileCommand>
    {
        public UpdateMyProfileCommandValidator(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(50).WithMessage("First name must not exceed 50 characters.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(50).WithMessage("Last name must not exceed 50 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .MaximumLength(256).WithMessage("Email must not exceed 256 characters.")
                .EmailAddress().WithMessage("Email is not valid.");

            // ← MUUDETUD: e-post ei tohi olla KELLELGI TEISEL (minu enda praegune e-post on lubatud)
            RuleFor(x => x.Email)
                .Must(email =>
                {
                    var userId = userProvider.GetUserId();
                    return !dbContext.Users.Any(user => user.Email == email && user.Id != userId);
                })
                .When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage("Email is already in use.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .MaximumLength(20).WithMessage("Phone number must not exceed 20 characters.");

            RuleFor(x => x.PhoneNumber)
                .Matches(@"^\+?[0-9 ]+$")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                .WithMessage("Phone number may contain only digits, spaces and a leading +.");

            RuleFor(x => x.Address)
                .MaximumLength(200).WithMessage("Address must not exceed 200 characters.");

            // ← MUUDETUD: parool on valikuline, aga kui antakse, siis vähemalt 8 märki
            RuleFor(x => x.Password)
                .MinimumLength(8)
                .When(x => !string.IsNullOrEmpty(x.Password))
                .WithMessage("Password must be at least 8 characters long.");
        }
    }
}
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Users
{
    public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
    {
        public DeleteUserCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");

            RuleFor(x => x.Id)
                .Must(id => dbContext.Users.Any(user => user.Id == id))
                .When(x => x.Id > 0)
                .WithMessage("User not found.");

            RuleFor(x => x.Id)
                .Must(id => !dbContext.Bookings.Any(booking => booking.UserId == id))
                .WithMessage("Cannot delete user with ID {PropertyValue} because of booking history.");

            RuleFor(x => x.Id)
                .Must(id => !dbContext.Invoices.Any(invoice => invoice.UserId == id))
                .WithMessage("Cannot delete user with ID {PropertyValue} because of invoice history.");
        }
    }
}

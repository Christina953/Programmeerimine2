using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;

namespace KooliProjekt.Application.Features.Public
{
    public class DeleteMyAccountCommandValidator : AbstractValidator<DeleteMyAccountCommand>
    {
        public DeleteMyAccountCommandValidator(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            RuleFor(x => x)
                .Must(command =>
                {
                    var userId = userProvider.GetUserId();
                    return !dbContext.Bookings.Any(booking => booking.UserId == userId && booking.EndTime == null);
                })
                .WithMessage("You have an active rental. Please end it before deleting your account.");

            RuleFor(x => x)
                .Must(command =>
                {
                    var userId = userProvider.GetUserId();
                    return !dbContext.Invoices.Any(invoice => invoice.UserId == userId && invoice.PaidAt == null);
                })
                .WithMessage("You have unpaid invoices. Please pay them before deleting your account.");
        }
    }
}

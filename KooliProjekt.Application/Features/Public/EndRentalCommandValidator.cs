using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;

namespace KooliProjekt.Application.Features.Public
{
    public class EndRentalCommandValidator : AbstractValidator<EndRentalCommand>
    {
        public EndRentalCommandValidator(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            // Kliendil peab olema käimasolev rent
            RuleFor(x => x)
                .Must(command =>
                {
                    var userId = userProvider.GetUserId();
                    return dbContext.Bookings.Any(booking => booking.UserId == userId && booking.EndTime == null);
                })
                .WithMessage("You have no active rental.");

            // Lõpunäit ei tohi olla väiksem kui algnäit
            RuleFor(x => x.EndKilometers)
                .Custom((endKm, context) =>
                {
                    var userId = userProvider.GetUserId();
                    var startKm = dbContext.Bookings
                        .Where(booking => booking.UserId == userId && booking.EndTime == null)
                        .Select(booking => (int?)booking.StartKilometers)
                        .FirstOrDefault();

                    if (startKm != null && endKm < startKm)
                    {
                        context.AddFailure("EndKilometers",
                            "End kilometers cannot be less than start kilometers (" + startKm + " km).");
                    }
                });
        }
    }
}
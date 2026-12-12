using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class MyInvoiceQueryValidator : AbstractValidator<MyInvoiceQuery>
    {
        public MyInvoiceQueryValidator()
        {
            RuleFor(x => x.BookingId)
                .GreaterThan(0).WithMessage("BookingId must be greater than 0.");
        }
    }
}
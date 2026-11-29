using FluentValidation;
using KooliProjekt.Application.Data;
using System.IO;
using System.Linq;

namespace KooliProjekt.Application.Features.Cars
{
    public class AddFileCommandValidator : AbstractValidator<AddFileCommand>
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
        public AddFileCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.CarId)
                .GreaterThan(0).WithMessage("CarId must be greater than 0.");

            RuleFor(x => x.CarId)
                .Must(carId => dbContext.Cars.Any(car => car.Id == carId))
                .When(x => x.CarId > 0)
                .WithMessage("Car not found.");

            RuleFor(x => x.FileName)
                .NotEmpty().WithMessage("File name is required.");

            RuleFor(x => x.InputStream)
                .NotNull().WithMessage("File is required.");

            // Lubatud on ainult pildifailid
            RuleFor(x => x.FileName)
                .Must(fileName => AllowedExtensions.Contains(Path.GetExtension(fileName).ToLowerInvariant()))
                .When(x => !string.IsNullOrEmpty(x.FileName))
                .WithMessage("Only image files are allowed (.jpg, .jpeg, .png, .webp).");

            // Fail ei tohi olla suurem kui 5 MB
            RuleFor(x => x.InputStream)
                .Must(stream => stream.Length <= MaxFileSize)
                .When(x => x.InputStream != null)
                .WithMessage("File size must not exceed 5 MB.");
        }
    }
}

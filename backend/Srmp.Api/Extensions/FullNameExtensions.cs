using FluentValidation;

namespace Srmp.Api.Extensions
{
    public static class FullNameExtensions
    {
        // "Ada Chioma Okafor" -> ("Ada", "Chioma Okafor")
        public static (string FirstName, string LastName) SplitFullName(this string fullName)
        {
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            return parts.Length switch
            {
                0 => (string.Empty, string.Empty),
                1 => (parts[0], string.Empty),
                _ => (parts[0], string.Join(' ', parts[1..]))
            };
        }

        // a single name is allowed, not everyone has two
        public static IRuleBuilderOptions<T, string> MustBeValidFullName<T>(this IRuleBuilder<T, string> rule)
        {
            return rule
                .NotEmpty().WithMessage("Full name is required.")
                .Length(2, 100).WithMessage("Full name must be 2 to 100 characters.")
                .Matches(@"^\p{L}[\p{L}\p{M}\s'.\-]*$").WithMessage("Full name can only contain letters, spaces, hyphens, apostrophes and dots.");
        }
    }
}

using FluentValidation;

namespace Srmp.Api.Common.Behaviors
{
    internal static class ValidationHelper
    {
        public static async Task ValidateAsync<T>(IEnumerable<IValidator<T>> validators, T instance, CancellationToken cancellationToken)
        {
            var validatorList = validators.ToList();
            if (validatorList.Count == 0) return;

            var context = new ValidationContext<T>(instance);
            var results = await Task.WhenAll(validatorList.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = results
                .SelectMany(r => r.Errors)
                .Where(f => f is not null)
                .ToList();

            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }
    }
}

using Cortex.Mediator.Queries;
using FluentValidation;

namespace Srmp.Api.Common.Behaviors
{
    public class ValidationQueryBehavior<TQuery, TResult>(IEnumerable<IValidator<TQuery>> validators)
        : IQueryPipelineBehavior<TQuery, TResult>
        where TQuery : IQuery<TResult>
    {
        public async Task<TResult> Handle(TQuery query, QueryHandlerDelegate<TResult> next, CancellationToken cancellationToken)
        {
            await ValidationHelper.ValidateAsync(validators, query, cancellationToken);
            return await next();
        }
    }
}

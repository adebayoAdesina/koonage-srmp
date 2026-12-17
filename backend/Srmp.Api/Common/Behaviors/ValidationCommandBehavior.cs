using Cortex.Mediator.Commands;
using FluentValidation;

namespace Srmp.Api.Common.Behaviors
{
    public class ValidationCommandBehavior<TCommand, TResult>(IEnumerable<IValidator<TCommand>> validators)
        : ICommandPipelineBehavior<TCommand, TResult>
        where TCommand : ICommand<TResult>
    {
        public async Task<TResult> Handle(TCommand command, CommandHandlerDelegate<TResult> next, CancellationToken cancellationToken)
        {
            await ValidationHelper.ValidateAsync(validators, command, cancellationToken);
            return await next();
        }
    }

    public class ValidationCommandBehavior<TCommand>(IEnumerable<IValidator<TCommand>> validators)
        : ICommandPipelineBehavior<TCommand>
        where TCommand : ICommand
    {
        public async Task Handle(TCommand command, CommandHandlerDelegate next, CancellationToken cancellationToken)
        {
            await ValidationHelper.ValidateAsync(validators, command, cancellationToken);
            await next();
        }
    }
}

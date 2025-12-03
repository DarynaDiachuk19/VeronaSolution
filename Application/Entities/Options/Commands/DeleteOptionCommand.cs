using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Entities.Options.Exceptions;
using Domain.Options;
using LanguageExt;
using LanguageExt.ClassInstances;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Options.Commands
{
    public record DeleteOptionCommand : IRequest<Either<OptionException, Option>>
    {
        public required Guid OptionId { get; init; }
    }

    public class DeleteOptionCommandHandler(
        IOptionRepository optionRepository,
        IOptionQueries optionQueries) : IRequestHandler<DeleteOptionCommand, Either<OptionException, Option>>
    {
        public async Task<Either<OptionException, Option>> Handle(
            DeleteOptionCommand request,
            CancellationToken cancellationToken)
        {
            var optionId = new OptionId(request.OptionId);
            var option = await optionQueries.GetByIdAsync(optionId, cancellationToken);
            return await option.MatchAsync(
                o => DeleteEntity(o, cancellationToken),
                () => new OptionNotFoundException(optionId));
        }

        private async Task<Either<OptionException, Option>> DeleteEntity(
            Option option,
            CancellationToken cancellationToken)
        {
            try
            {
                return await optionRepository.DeleteAsync(option, cancellationToken);
            }
            catch (Exception exception)
            {
                return new UnhandledOptionException(option.Id, exception);
            }
        }
    }
}

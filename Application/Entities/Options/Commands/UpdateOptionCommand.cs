using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Entities.Bookings.Commands;
using Application.Entities.Bookings.Exceptions;
using Application.Entities.Customers.Exceptions;
using Application.Entities.Options.Exceptions;
using Domain.Bookings;
using Domain.Customers;
using Domain.Options;
using LanguageExt;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unit = LanguageExt.Unit;

namespace Application.Entities.Options.Commands
{
    public record UpdateOptionCommand : IRequest<Either<OptionException, Option>>
    {
        public required Guid OptionId { get; set; }
        public required string Name { get; init; }
        public string? Description { get; init; }
        public bool IsActive { get;  set; }
    }

    public class UpdateOptionCommandHandler(
    IOptionRepository optionRepository,
    IOptionQueries optionQueries) : IRequestHandler<UpdateOptionCommand, Either<OptionException, Option>>
    {
        public async Task<Either<OptionException, Option>> Handle(
            UpdateOptionCommand request,
            CancellationToken cancellationToken)
        {
            var optionId = new OptionId(request.OptionId);

            var option = await optionQueries.GetByIdAsync(optionId, cancellationToken);
            return await option.MatchAsync(
                o => CheckDuplicates(o.Id, request.Name, cancellationToken)
                .BindAsync(_ => UpdateEntity(request, o, cancellationToken)),
                () => new OptionNotFoundException(optionId));
        }

        
        private async Task<Either<OptionException, Option>> UpdateEntity(
            UpdateOptionCommand request,
            Option option,
            CancellationToken cancellationToken)
        {
            try
            {
                option.UpdateService(request.Name, request.Description, request.IsActive);

                return await optionRepository.UpdateAsync(option, cancellationToken);
            }
            catch (Exception exception)
            {
                return new UnhandledOptionException(option.Id, exception);
            }
        }

        private async Task<Either<OptionException, Unit>> CheckDuplicates(
            OptionId currentOptionId,
            string Name,
            CancellationToken cancellationToken)
        {
            var option = await optionRepository.GetByNameAsync(Name, cancellationToken);

            return option.Match<Either<OptionException, Unit>>(
                o => o.Id.Equals(currentOptionId) ? Unit.Default : new OptionAlreadyExistException(o.Id),
                () => Unit.Default);
        }
    }
}

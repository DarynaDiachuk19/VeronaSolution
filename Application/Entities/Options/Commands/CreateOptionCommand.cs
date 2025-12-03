using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Entities.Customers.Commands;
using Application.Entities.Customers.Exceptions;
using Application.Entities.Options.Exceptions;
using Application.Entities.Rooms.Commands;
using Domain.Bookings;
using Domain.Customers;
using Domain.Options;
using Domain.Rooms;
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
    public record CreateOptionCommand : IRequest<Either<OptionException, Option>>
    {
        public required string Name { get; init; }
        public string? Description { get; init; }
    }

    public class CreateOptionCommandHandler(IOptionRepository optionRepository) : IRequestHandler<CreateOptionCommand, Either<OptionException, Option>>
    {
        public async Task<Either<OptionException, Option>> Handle(CreateOptionCommand request, CancellationToken cancellationToken)
        {
            var existingOption = await optionRepository.GetByNameAsync(request.Name, cancellationToken);
            return await existingOption.MatchAsync(
                   o => new OptionAlreadyExistException(o.Id),
                   () => CreateEntity(request, cancellationToken));

        }

        private async Task<Either<OptionException, Option>> CreateEntity(CreateOptionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var option = await optionRepository.AddAsync(Option.New(OptionId.New(), request.Name, request.Description), cancellationToken);

                return option;
            }
            catch (Exception exception)
            {
                return new UnhandledOptionException(OptionId.Empty(), exception);
            }
        }
    }
}

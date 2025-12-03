using Domain.Bookings;
using Domain.Options;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Api.Dtos
{
    public record OptionDto(
        Guid Id,
        string? Name,
        string? Description,
        bool IsActive,
        IReadOnlyList<Guid> BookingOptionIds)
    {
        public static OptionDto FromDomainModel(Option option)
            => new(
                option.Id.Value,
                option.Name,
                option.Description,
                option.IsActive,
                option.Bookings.Select(bo => bo.Option.Id.Value).ToList()
            );
    }

    public record CreateOptionDto(
        string Name,
        string? Description = null
    );

    public record UpdateOptionDto(
        Guid Id,
        string Name,
        string? Description,
        bool IsActive
    );
}

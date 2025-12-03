using Api.Dtos;
using API.Modules.Errors;
using API.Modules.Validators;
using API.Services.Abstract;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Entities.Rooms.Commands;
using Application.Entities.Rooms.Exceptions;
using Domain.Rooms;
using FluentValidation;
using LanguageExt.ClassInstances;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("rooms")]
    [ApiController]
    public class RoomsController(IRoomQueries roomQueries, ISender sender, IRoomsControllerService controllerService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<RoomDto>>> GetRooms(CancellationToken cancellationToken)
        {
            var rooms = await roomQueries.GetAllAsync(cancellationToken);
            return rooms.Select(RoomDto.FromDomainModel).ToList();
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<RoomDto>> Get(
       [FromRoute] Guid id,
       CancellationToken cancellationToken)
        {
            var entity = await controllerService.Get(id, cancellationToken);

            return entity.Match<ActionResult<RoomDto>>(
                e => e,
                () => NotFound());
        }

        [HttpPost]
        public async Task<ActionResult<RoomDto>> CreateRoom(
            [FromBody] CreateRoomDto request,
            CancellationToken cancellationToken)
        {
            if (!Enum.TryParse<RoomType>(request.RoomType, true, out var roomType))
            {
                var ex = new UnhandledRoomException(new RoomId(Guid.Empty),
                    new ArgumentException($"Invalid room type: {request.RoomType}"));
                return ex.ToObjectResult();
            }


            var input = new CreateRoomCommand
            {
                Number = request.Number,
                RoomType = roomType,
                Capacity = request.Capacity,
                PricePerNight = request.PricePerNight,
                Description = request.Description,
                IsAvailable = request.IsAvailable,
                ImgUrl = request.ImgUrl
            };

            var newRoom = await sender.Send(input, cancellationToken);

            return newRoom.Match<ActionResult<RoomDto>>(
                r => RoomDto.FromDomainModel(r),
                e => e.ToObjectResult());
        }

        [HttpPut]
        public async Task<ActionResult<RoomDto>> UpdateRoom(
        [FromBody] UpdateRoomDto request,
        CancellationToken cancellationToken)
        {
            if (!Enum.TryParse<RoomType>(request.RoomType, true, out var roomType))
            {
                var ex = new UnhandledRoomException(new RoomId(Guid.Empty),
                    new ArgumentException($"Invalid room type: {request.RoomType}"));
                return ex.ToObjectResult();
            }


            var input = new UpdateRoomCommand
            {
                RoomId = request.Id,
                Number = request.Number,
                RoomType = roomType,
                Capacity = request.Capacity,
                PricePerNight = request.PricePerNight,
                Description = request.Description,
                IsAvailable = request.IsAvailable,
                ImgUrl = request.ImgUrl
            };

            var updatedRoom = await sender.Send(input, cancellationToken);

            return updatedRoom.Match<ActionResult<RoomDto>>(
                r => RoomDto.FromDomainModel(r),
                e => e.ToObjectResult());
        }

        [HttpDelete("{roomId:guid}")]
        public async Task<ActionResult<RoomDto>> DeleteRoom(
        [FromRoute] Guid roomId,
        CancellationToken cancellationToken)
        {
            var input = new DeleteRoomCommand
            {
                RoomId = roomId
            };

            var result = await sender.Send(input, cancellationToken);

            return result.Match<ActionResult<RoomDto>>(
                p => RoomDto.FromDomainModel(p),
                e => e.ToObjectResult());
        }


    }
}

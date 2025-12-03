using Api.Dtos;
using API.Dtos;
using API.Modules.Errors;
using API.Modules.Validators;
using API.Services.Abstract;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Entities.Options.Commands;
using Domain.Options;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("options")]
    [ApiController]
    public class OptionsController(IOptionQueries optionQueries, ISender sender, IOptionsControllerService controllerService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OptionDto>>> GetOptions(CancellationToken cancellationToken)
        {
            var options = await optionQueries.GetAllAsync(cancellationToken);
            return options.Select(OptionDto.FromDomainModel).ToList();
        }


        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OptionDto>> Get(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
        {
            var entity = await controllerService.Get(id, cancellationToken);

            return entity.Match<ActionResult<OptionDto>>(
                e => e,
                () => NotFound());
        }

        [HttpPost]
        public async Task<ActionResult<OptionDto>> CreateOption(
            [FromBody] CreateOptionDto request,
            CancellationToken cancellationToken)
        {
           
            var input = new CreateOptionCommand
            {
                Name = request.Name,
                Description = request.Description
            };

            var newOption = await sender.Send(input, cancellationToken);

            return newOption.Match<ActionResult<OptionDto>>(
                o => OptionDto.FromDomainModel(o),
                e => e.ToObjectResult());
        }

        [HttpPut]
        public async Task<ActionResult<OptionDto>> UpdateOption(
        [FromBody] UpdateOptionDto request,
        CancellationToken cancellationToken)
        {
            var input = new UpdateOptionCommand
            {
                OptionId = request.Id,
                Name = request.Name,
                Description = request.Description
            };

            var updatedOption = await sender.Send(input, cancellationToken);

            return updatedOption.Match<ActionResult<OptionDto>>(
                o => OptionDto.FromDomainModel(o),
                e => e.ToObjectResult());
        }

        [HttpDelete("{optionId:guid}")]
        public async Task<ActionResult<OptionDto>> DeleteOption(
        [FromRoute] Guid optionId,
        CancellationToken cancellationToken)
        {
            var input = new DeleteOptionCommand
            {
                OptionId = optionId
            };

            var result = await sender.Send(input, cancellationToken);

            return result.Match<ActionResult<OptionDto>>(
                o => OptionDto.FromDomainModel(o),
                e => e.ToObjectResult());
        }

    }
}

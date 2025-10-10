using MediatR;

using MeteoriteTracker.Application.Features.Meteorites.Queries.GetFilterMetadata;
using MeteoriteTracker.Application.Features.Meteorites.Queries.GetMeteorites;
using MeteoriteTracker.Application.Models.Meteorites;
using MeteoriteTracker.Application.Models.Shared;

using Microsoft.AspNetCore.Mvc;

namespace MeteoriteTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MeteoritesController : ControllerBase
{
    private readonly IMediator _mediator;

    public MeteoritesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<MeteoriteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMeteorites([FromQuery] GetMeteoritesQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("filter-metadata")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFilterMetadata()
    {
        var result = await _mediator.Send(new GetFilterMetadataQuery());
        return Ok(result);
    }
}
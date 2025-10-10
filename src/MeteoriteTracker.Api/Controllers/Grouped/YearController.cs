using MediatR;

using MeteoriteTracker.Application.Features.Meteorites.Queries.GetGroupedByYear;
using MeteoriteTracker.Application.Models.Meteorites;
using MeteoriteTracker.Application.Models.Shared;

using Microsoft.AspNetCore.Mvc;

namespace MeteoriteTracker.Api.Controllers.Grouped;

[ApiController]
[Route("api/meteorites/grouped/[controller]")]
public class YearController : ControllerBase
{
    private readonly IMediator _mediator;

    public YearController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<GroupedByYearDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetGroupedByYear([FromQuery] GetGroupedByYearQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
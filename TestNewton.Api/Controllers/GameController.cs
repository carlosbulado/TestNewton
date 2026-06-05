using Microsoft.AspNetCore.Mvc;
using TestNewton.Api.Models;
using TestNewton.Api.Services;

namespace TestNewton.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class GameController(IGameService gameService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<BrowseGameResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<BrowseGameResponse>> Browse(
        [FromQuery] string? search,
        [FromQuery] string? sortBy,
        CancellationToken cancellationToken)
    {
        var response = await gameService.BrowseAsync(search, sortBy, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<Game>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Game>> GetById(int id, CancellationToken cancellationToken)
    {
        var response = await gameService.GetByIdAsync(id, cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpPost]
    [ProducesResponseType<Game>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Game>> Create(
        [FromBody] Game request,
        CancellationToken cancellationToken)
    {
        var response = await gameService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<Game>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Game>> Update(
        int id,
        [FromBody] Game request,
        CancellationToken cancellationToken)
    {
        var response = await gameService.UpdateAsync(id, request, cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType<Game>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<int>> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var response = await gameService.DeleteAsync(id, cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }
}

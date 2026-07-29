using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.Application.Favorites.Commands.ToggleFavorite;
using MoveLens.Application.Favorites.Queries.GetUserFavorites;
using MoveLens.Domain.Favorites.Enums;
using System.Security.Claims;

namespace MoveLens.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly ISender _mediator;

    public FavoritesController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("toggle")]
    public async Task<IActionResult> ToggleFavorite([FromBody] ToggleFavoriteRequest request, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        var command = new ToggleFavoriteCommand(userId, request.ItemId, request.Type);
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsError)
            return BadRequest(result.Errors);

        return Ok(new { Message = "Favorite toggled successfully." });
    }

    [HttpGet]
    public async Task<IActionResult> GetMyFavorites(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        var query = new GetUserFavoritesQuery(userId);
        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsError)
            return BadRequest(result.Errors);

        return Ok(result.Value);
    }
    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
    }

    public record ToggleFavoriteRequest(Guid ItemId, FavoriteType Type);
}
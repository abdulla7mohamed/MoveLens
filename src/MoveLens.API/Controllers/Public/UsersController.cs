using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Users;
using MoveLens.Application.Common.Interfaces;
using MoveLens.Application.Common.Interfaces.Identity;
using MoveLens.Application.Features.Users.Commands.Deactivate;
using MoveLens.Application.Features.Users.Commands.UpdatePreferences;
using MoveLens.Application.Features.Users.Commands.UpdateProfile;
using MoveLens.Application.Features.Users.Dtos;
using MoveLens.Application.Features.Users.Queries.GetProfile;
using MoveLens.Domain.Users.Enums;

namespace MoveLens.API.Controllers.Public;

[Authorize]
[ApiController]
[Route("api/users")]
[Produces("application/json")]
public sealed class UsersController(ISender sender, IUser currentUser) : ControllerBase
{

    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile(CancellationToken ct)
    {
        if (string.IsNullOrEmpty(currentUser.Id))
            return Unauthorized(ApiResponse<object>.FailResponse(
                "User identity could not be resolved."));

        var result = await sender.Send(
            new GetUserProfileQuery(currentUser.Id), ct);

        return result.ToActionResult(profile =>
            Ok(ApiResponse<UserProfileResponse>.SuccessResponse(profile)));
    }


    [HttpPut("me/profile")]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateProfileRequest request, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(currentUser.Id))
            return Unauthorized(ApiResponse<object>.FailResponse(
                "User identity could not be resolved."));

        var result = await sender.Send(
            new UpdateUserProfileCommand(currentUser.Id, request.FullName,
            request.Email, request.PhoneNumber,
            request.CurrentPassword, request.NewPassword), ct);

        return result.ToActionResult(_ => NoContent());
    }


    [HttpPut("me/preferences")]
    public async Task<IActionResult> UpdatePreferences(
        [FromBody] UpdatePreferencesRequest request, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(currentUser.Id))
            return Unauthorized(ApiResponse<object>.FailResponse(
                "User identity could not be resolved."));

        var result = await sender.Send(
            new UpdateUserPreferencesCommand(
                currentUser.Id,
                request.PreferredMoods,
                request.Language,
                request.MaxBudget,
                request.FavoriteGovernorates), ct);

        return result.ToActionResult(_ => NoContent());
    }


    [HttpDelete("me")]
    public async Task<IActionResult> Deactivate(CancellationToken ct)
    {
        var result = await sender.Send(
            new DeactivateUserCommand(currentUser.Id!), ct);

        if (string.IsNullOrEmpty(currentUser.Id))
            return result.ToActionResult(_ => NotFound());

        return result.ToActionResult(_ => NoContent());
    }
}



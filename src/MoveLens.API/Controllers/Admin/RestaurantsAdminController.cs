using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Controllers;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Restaurants;
using MoveLens.Application.Features.Restaurants.Commands.AddOffer;
using MoveLens.Application.Features.Restaurants.Commands.CreateRestaurant;

namespace MoveLens.API.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/restaurants")]
    [Produces("application/json")]
    public sealed class RestaurantsAdminController(ISender sender) : ControllerBase
    {
  
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateRestaurantRequest request, CancellationToken ct)
        {
            var result = await sender.Send(
                new CreateRestaurantCommand(
                    request.GovernorateId,
                    request.Name,
                    request.Description,
                    request.PhoneNumber,
                    request.Latitude,
                    request.Longitude,
                    request.Address,
                    request.OpeningHours,
                    request.PhotoUrls), ct);

            return result.ToActionResult(id =>
                StatusCode(201, ApiResponse<object>.SuccessResponse(
                    new { id }, "Restaurant created successfully.")));
        }


        [HttpPost("{id:guid}/offers")]
        public async Task<IActionResult> AddOffer(
            Guid id,
            [FromBody] AddOfferRequest request,
            CancellationToken ct)
        {
            var result = await sender.Send(
                new AddRestaurantOfferCommand(
                    id,
                    request.Title,
                    request.Details,
                    request.DiscountPercent,
                    request.ExpiresAt), ct);

            return result.ToActionResult(_ =>
                Ok(ApiResponse<object>.SuccessResponse(
                    new { }, "Offer added successfully.")));
        }
    }
}

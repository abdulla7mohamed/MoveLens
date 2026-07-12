using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoveLens.Api.Extensions;
using MoveLens.Api.Models;
using MoveLens.API.Requests.Restaurants;
using MoveLens.Application.Features.Restaurants.Commands.AddOffer;
using MoveLens.Application.Features.Restaurants.Commands.CreateRestaurant;
using MoveLens.Application.Features.Restaurants.Commands.DeleteRestaurant;
using MoveLens.Application.Features.Restaurants.Commands.UpdateRestaurant;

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

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteRestaurant(Guid id, CancellationToken ct)
        {
            var result = await sender.Send(new DeleteRestaurantCommand(id), ct);
            return result.ToActionResult(_ => NoContent());
        }

        [HttpGet("{id:guid}/edit")]
        public async Task<IActionResult> GetRestaurantForEdit(Guid id, CancellationToken ct)
        {
            var result = await sender.Send(new MoveLens.Application.Features.Restaurants.Queries.GetRestaurantForEdit.GetRestaurantForEditQuery(id), ct);
            return result.ToActionResult(dto =>
                Ok(ApiResponse<MoveLens.Application.Features.Restaurants.Dtos.UpdateRestaurantDto>.SuccessResponse(dto)));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateRestaurant(
            Guid id, [FromBody] UpdateRestaurantRequest request, CancellationToken ct)
        {
            var result = await sender.Send(
                new UpdateRestaurantCommand(
                    id,
                    request.Name,
                    request.Description,
                    request.PhoneNumber,
                    request.Address,
                    request.OpeningHours,
                    request.PhotoUrls,
                    request.Tags,
                    request.Facilities), ct);

            return result.ToActionResult(_ => NoContent());
        }
    }
}

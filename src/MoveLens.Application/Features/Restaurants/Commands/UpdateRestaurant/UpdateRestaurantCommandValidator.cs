using FluentValidation;

namespace MoveLens.Application.Features.Restaurants.Commands.UpdateRestaurant;

public sealed class UpdateRestaurantCommandValidator : AbstractValidator<UpdateRestaurantCommand>
{
    public UpdateRestaurantCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Restaurant name is required.");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Restaurant description is required.");
        RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Phone number is required.");
    }
}

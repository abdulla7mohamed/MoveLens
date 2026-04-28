using FluentValidation;


namespace MoveLens.Application.Features.Restaurants.Commands.CreateRestaurant;

public sealed class CreateRestaurantCommandValidator
    : AbstractValidator<CreateRestaurantCommand>
{
    public CreateRestaurantCommandValidator()
    {
        RuleFor(x => x.GovernorateId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        RuleFor(x => x.OpeningHours).MaximumLength(200).When(x => x.OpeningHours is not null);
        RuleForEach(x => x.PhotoUrls).NotEmpty();
    }
}

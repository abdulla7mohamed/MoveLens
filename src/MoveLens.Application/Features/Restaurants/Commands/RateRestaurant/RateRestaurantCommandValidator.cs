using FluentValidation;

namespace MoveLens.Application.Features.Restaurants.Commands.RateRestaurant
{
    public sealed class RateRestaurantCommandValidator
        : AbstractValidator<RateRestaurantCommand>
    {
        public RateRestaurantCommandValidator()
        {
            RuleFor(x => x.RestaurantId).NotEmpty();
            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5)
                .WithMessage("Rating must be between 1 and 5.");
            RuleFor(x => x.Review)
                .MaximumLength(500)
                .When(x => x.Review is not null);
        }
    }
}

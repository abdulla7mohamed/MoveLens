using FluentValidation;

namespace MoveLens.Application.Features.Restaurants.Commands.AddOffer
{
    public sealed class AddRestaurantOfferCommandValidator
        : AbstractValidator<AddRestaurantOfferCommand>
    {
        public AddRestaurantOfferCommandValidator()
        {
            RuleFor(x => x.RestaurantId).NotEmpty();
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Details).MaximumLength(1000);
            RuleFor(x => x.DiscountPercent)
                .InclusiveBetween(1, 100)
                .When(x => x.DiscountPercent.HasValue)
                .WithMessage("Discount must be between 1% and 100%.");
            RuleFor(x => x.ExpiresAt)
                .GreaterThan(DateTime.UtcNow)
                .When(x => x.ExpiresAt.HasValue)
                .WithMessage("Expiry date must be in the future.");
        }
    }
}

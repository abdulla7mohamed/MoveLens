using FluentValidation;

namespace MoveLens.Application.Features.Entertainment.Commands.RatePlace
{
    public sealed class RatePlaceCommandValidator : AbstractValidator<RatePlaceCommand>
    {
        public RatePlaceCommandValidator()
        {
            RuleFor(x => x.PlaceId).NotEmpty();
            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5)
                .WithMessage("Rating must be between 1 and 5.");
            RuleFor(x => x.Review)
                .MaximumLength(500)
                .When(x => x.Review is not null);
        }
    }
}

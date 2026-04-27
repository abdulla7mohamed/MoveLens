using FluentValidation;

namespace MoveLens.Application.Features.Entertainment.Queries.GetPlacesByMood
{
    public sealed class GetPlacesByMoodQueryValidator : AbstractValidator<GetPlacesByMoodQuery>
    {
        public GetPlacesByMoodQueryValidator()
        {
            RuleFor(x => x.GovernorateId).NotEmpty();
            RuleFor(x => x.Mood).IsInEnum().WithMessage("Invalid mood.");
        }
    }
}

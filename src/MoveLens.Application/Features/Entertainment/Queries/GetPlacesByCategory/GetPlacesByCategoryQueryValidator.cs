using FluentValidation;

namespace MoveLens.Application.Features.Entertainment.Queries.GetPlacesByCategory
{
    public sealed class GetPlacesByCategoryQueryValidator
        : AbstractValidator<GetPlacesByCategoryQuery>
    {
        public GetPlacesByCategoryQueryValidator()
        {
            RuleFor(x => x.GovernorateId).NotEmpty();
            RuleFor(x => x.Category)
                .IsInEnum().When(x => x.Category.HasValue)
                .WithMessage("Invalid category.");
        }
    }
}

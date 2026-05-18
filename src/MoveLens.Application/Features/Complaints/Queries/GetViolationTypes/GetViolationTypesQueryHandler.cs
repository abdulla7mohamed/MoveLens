using MediatR;
using MoveLens.Application.Features.Complaints.Dtos;
using MoveLens.Domain.Common.Results;


namespace MoveLens.Application.Features.Complaints.Queries.GetViolationTypes;

public sealed class GetViolationTypesQueryHandler
    : IRequestHandler<GetViolationTypesQuery, Result<List<ViolationTypeDto>>>
{
    public Task<Result<List<ViolationTypeDto>>> Handle(
        GetViolationTypesQuery query, CancellationToken ct)
    {
        var types = new List<ViolationTypeDto>
        {
            new(
                ViolationKey:  "overcharge",
                Title:         "طلب زياده في الاجر",
                Description:   "السائق طلب مبلغ اكبر من السعر الرسمي"),

            new(
                ViolationKey:  "no_meter",
                Title:         "عدم استخدام العداد",
                Description:   "السائق لم يشغل العداد او العداد الرسمي"),
        };

        return Task.FromResult(Result<List<ViolationTypeDto>>.FromSuccess(types));
    }
}

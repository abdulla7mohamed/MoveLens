using MoveLens.Domain.Transport.Entities;
using MoveLens.Domain.Transport.Enums;

namespace MoveLens.Application.Common.Interfaces.Services;

public interface IRouteWeightCalculator
{
    double Calculate(TransportRoute route, RoutePreference preference, TransportType? previousType);
}

using MoveLens.Domain.Common.Results;

namespace MoveLens.Domain.Transport.Errors;

public static class TransportErrors
{
    public static class Governorate
    {
        public static Error NameRequired =>
            Error.Validation("Governorate.NameRequired", "Governorate name is required.");

        public static Error AlreadyExists =>
            Error.Conflict("Governorate.AlreadyExists",
                "A governorate with this name already exists.");

        public static Error NotFound(Guid id) =>
            Error.NotFound("Governorate.NotFound",
                $"Governorate '{id}' was not found.");
    }

    public static class Station
    {
        public static Error InvalidGovernorate =>
            Error.Validation("Station.InvalidGovernorate",
                "A valid governorate ID is required.");

        public static Error NameRequired =>
            Error.Validation("Station.NameRequired",
                "Station name is required.");

        public static Error InvalidCoordinates =>
            Error.Validation("Station.InvalidCoordinates",
                "Latitude must be between -90 and 90, longitude between -180 and 180.");

        public static Error AlreadyExists =>
            Error.Conflict("Station.AlreadyExists",
                "A station with this name already exists in this governorate.");

        public static Error NotFound(Guid id) =>
            Error.NotFound("Station.NotFound", $"Station '{id}' was not found.");
    }

    public static class Route
    {
        public static Error InvalidStations =>
            Error.Validation("Route.InvalidStations",
                "Valid origin and destination station IDs are required.");

        public static Error SameStation =>
            Error.Validation("Route.SameStation",
                "Origin and destination stations cannot be the same.");

        public static Error NameRequired =>
            Error.Validation("Route.NameRequired", "Route name is required.");

        public static Error InvalidDuration =>
            Error.Validation("Route.InvalidDuration",
                "Duration must be greater than zero.");

        public static Error InvalidFare =>
            Error.Validation("Route.InvalidFare", "Fare cannot be negative.");

        public static Error NoRoutesFound =>
            Error.NotFound("Route.NoRoutesFound",
                "No routes found between the selected stations.");

        public static Error NotFound(Guid id) =>
            Error.NotFound("Route.NotFound", $"Route '{id}' was not found.");
    }
}
# MoveLens — Technical Architecture Reference and Reusable Project Template

> **Inspection basis:** This document describes the implementation currently present in the repository. It is not a proposal to refactor the code. Paths are repository-relative and use `\` because the project is developed on Windows.

## Part 1 — Project Overview

### Fundamentals

| Concern | Actual implementation |
|---|---|
| Project | MoveLens |
| Type | ASP.NET Core REST Web API for transportation, outings, restaurants, complaints, notifications, and AI-assisted planning |
| Runtime | `net10.0` in all six project files; the Docker image and CI use .NET 10 preview/nightly images/tooling |
| Architecture | Intended Clean Architecture with basic DDD, feature-oriented Application code, MediatR CQRS, Result pattern, and Infrastructure adapters |
| Layers | `API` (Presentation) → `Application` → `Domain`; `Infrastructure` implements Application/Domain abstractions and is referenced by API |
| Database | SQL Server via EF Core 10; migrations are in `src\MoveLens.Infrastructure\Migrations` |
| Identity | ASP.NET Core Identity (`AppUser`, `IdentityRole`) plus JWT bearer access tokens and database-backed refresh tokens |
| External services | AI HTTP API, routing-agent HTTP API, Facebook token verification, Google authentication package, Gmail SMTP, Firebase push notifications |
| Background work | Hangfire server configured with SQL Server storage; no domain-specific recurring job definition was found |
| Logging | Serilog configuration, console/file compact JSON sinks, request logging, and MediatR logging/performance behaviors |
| Validation | FluentValidation validators registered from the Application assembly and executed by `ValidationBehaviour`; API model-state automatic response is suppressed |
| Caching | `IMemoryCache` through `TransportCacheService`, caching active stations and routes |
| Error handling | Domain/Application `Result<T>` and typed `Error`; API conversion through `ResultExtensions`; global exception middleware maps selected exception types to HTTP status codes |
| API documentation | Swashbuckle/OpenAPI with JWT bearer security definition |
| Tests | xUnit, NSubstitute, Microsoft.NET.Test.Sdk, and coverlet; domain and application unit-test projects only |
| Delivery | GitHub Actions publish/deploy workflow, Dockerfile, Docker Compose SQL Server/API stack, and IIS WebDeploy profile |

### Primary package inventory

Versions below are taken from the tracked project files:

* **MediatR 14.1.0**, **FluentValidation.DependencyInjectionExtensions 12.1.1**, **AutoMapper 16.1.1**.
* **Entity Framework Core 10.0.3**, **Microsoft.EntityFrameworkCore.SqlServer 10.0.3**, **Identity.EntityFrameworkCore 10.0.3**, **JWT bearer 10.0.3**.
* **Hangfire 1.8.23** and **Hangfire.SqlServer 1.8.23**.
* **Serilog.AspNetCore 8.0.3**, environment/thread enrichers, and **Serilog.Sinks.Seq 8.0.0**.
* **Swashbuckle.AspNetCore 6.9.0**, **Microsoft.OpenApi 1.6.22**, **DotNetEnv 3.1.1**, **Google.Apis.Auth 1.73.0**.
* Tests use **xUnit 2.9.3**, **xunit.runner.visualstudio 3.1.4**, **NSubstitute 5.3.0**, **Microsoft.NET.Test.Sdk 17.14.1**, and **coverlet.collector 6.0.4**.

### Actual dependency direction

The project references are:

* `MoveLens.Domain` has MediatR only.
* `MoveLens.Application` references `Domain`.
* `MoveLens.Infrastructure` references `Application` and implements its interfaces, while also using Domain types.
* `MoveLens.API` references `Application` and `Infrastructure`.
* Tests reference the layer being tested.

This is a pragmatic Clean Architecture arrangement, but Infrastructure is coupled to Application because the ports (`IAppDbContext`, identity, notification, AI, and transport-service interfaces) live there.

### Core patterns

* Feature folders with `Commands`, `Queries`, `Handlers`, `Validators`, `Dtos`, and occasional `Mappers`.
* MediatR request/response CQRS.
* EF Core repository interfaces in Domain and implementations in Infrastructure.
* Aggregate-style entities with private setters and factory/mutation methods.
* Domain events stored on `Entity` and published after `SaveChangesAsync`.
* `Result<T>`/`Error` instead of routine exceptions for expected failures.
* Options/configuration classes for JWT, OTP, Gmail, social authentication, and AI.
* Adapter-based external integrations using `HttpClientFactory`.

### Complete request flow

For a protected transport planning request:

```text
HTTP POST /api/transport/plan
  → ASP.NET Core routing/model binding/JSON enum conversion
  → JWT authentication and [Authorize]
  → TransportController.PlanTrip
  → ISender.Send(PlanTripQuery)
  → Logging pre-processor
  → ValidationBehaviour (when a validator exists)
  → PerformanceBehaviour
  → UnhandledExceptionBehaviour
  → GetPlanTripQueryHandler
  → ITransportCacheService (memory cache; on miss, station/route repositories)
  → AppDbContext/SQL Server through EF Core
  → route-weight/Dijkstra application logic
  → Result<TripPlanDto>
  → ResultExtensions.ToActionResult
  → ApiResponse<TripPlanDto>
  → HTTP 200 or typed error response
```

For writes, handlers mutate domain entities and call `IAppDbContext.SaveChangesAsync`; `AppDbContext` then publishes queued domain events through MediatR.

### Explicit inconsistencies and risks

* The README calls the system Clean Architecture/DDD, but the Identity `AppUser` model and domain `User` model are separate and share one DbContext.
* Interfaces are split between Domain abstractions and Application common interfaces. This is workable, but not a single consistent port location.
* `ValidationBehaviour` returns `(dynamic)errors`, which is less type-safe than constructing the declared `Result<TResponse>`.
* `GlobalExceptionMiddleware` maps `KeyNotFoundException`, `UnauthorizedAccessException`, and `ArgumentException`, while most expected errors use `Result<T>` and never reach the middleware.
* The named `"auth"` rate-limiting policy is applied to Auth actions; the general configuration values in `appsettings` are not used by the registered limiter.
* `UseHangfireDashboard("/hangfire")` is enabled without an authorization filter in `Program.cs`.
* AI integration catches broad `Exception` and converts it into a failure result; this is intentional external-boundary handling but reduces exception specificity.
* There is no government fare API integration in source; official fares are stored on `TransportRoute`.
* Several controllers under `Public` require authentication, including entertainment, restaurants, and home endpoints.
* Production/development configuration contains empty or placeholder secrets and API credentials. Secrets must be supplied by environment/secret storage.
* The CI deploy command contains a malformed-looking password property (`/p:****** secrets.DEPLOY_PASSWORD }}` in the tracked workflow); verify before relying on deployment.

## Part 2 — Complete Project Structure

```text
MoveLens.slnx
├── .github\workflows\CI.yml                         # Restore, build, EF update, publish, WebDeploy
├── Dockerfile                                      # Multi-stage .NET API image
├── docker-compose.yml                              # SQL Server + API
├── README.md                                       # Product overview and stated architecture
├── .envexample                                     # Environment variable examples
├── MoveLens API.postman_collection.json             # API request collection
├── Production.postman_environment.json              # Postman environment
├── src\
│   ├── MoveLens.API\                               # Presentation/composition root
│   │   ├── Controllers\
│   │   │   ├── Public\                             # Auth, users, home, transport, AI, discovery, complaints, notifications
│   │   │   └── Admin\                              # Admin CRUD/status/send operations
│   │   ├── Requests\                               # HTTP request contracts grouped by feature
│   │   ├── Middlewares\GlobalExceptionMiddleware.cs
│   │   ├── Extensions\ResultExtensions.cs
│   │   ├── Models\ApiResponse.cs
│   │   ├── Services\CurrentUser.cs                 # IHttpContextAccessor-backed IUser
│   │   ├── Templates\Emails\otp-email.html
│   │   ├── wwwroot\images\                          # Seeded/static discovery images
│   │   ├── Program.cs
│   │   ├── DependencyInjection.cs
│   │   ├── appsettings*.json
│   │   └── MoveLens.API.csproj
│   ├── MoveLens.Application\                       # Use cases and ports
│   │   ├── Common\
│   │   │   ├── Behaviours\                         # Logging, validation, performance, exception pipeline
│   │   │   ├── Interfaces\                         # DbContext, identity, notifications, AI, transport ports
│   │   │   ├── Models\PaginatedList.cs
│   │   │   ├── Settings\OtpSettings.cs
│   │   │   └── Erros\ApplicationErrors.cs          # Existing spelling is `Erros`
│   │   ├── Features\
│   │   │   ├── AI\
│   │   │   ├── Complaints\
│   │   │   ├── Entertainment\
│   │   │   ├── Favorites\
│   │   │   ├── Home\
│   │   │   ├── Identity\
│   │   │   ├── Notifications\
│   │   │   ├── Restaurants\
│   │   │   ├── Transport\
│   │   │   └── Users\
│   │   ├── DependencyInjection.cs
│   │   └── MoveLens.Application.csproj
│   ├── MoveLens.Domain\                         # Entities, rules, events, result primitives
│   │   ├── Common\                               # Entity, AuditableEntity, DomainEvent, Result/Error
│   │   ├── Complaints\
│   │   ├── Entertainment\
│   │   ├── Favorites\
│   │   ├── Identity\
│   │   ├── Notifications\
│   │   ├── Restaurants\
│   │   ├── Transport\
│   │   ├── Users\
│   │   └── MoveLens.Domain.csproj
│   └── MoveLens.Infrastructure\                  # EF, Identity, adapters, caching, DI
│       ├── Persistence\
│       │   ├── Data\DbContext\
│       │   ├── Data\Configurations\
│       │   ├── Data\Constants\
│       │   ├── Migrations\
│       │   └── Repositories\
│       ├── Identity\
│       ├── ExternalServices\
│       ├── Services\
│       ├── Caching\
│       ├── Settings\
│       ├── DependencyInjection.cs
│       └── MoveLens.Infrastructure.csproj
└── Tests\
    ├── MoveLens.UnitTests\                        # Domain/identity unit tests
    └── MoveLens.Application.UnitTests\            # Behaviors and selected user use cases
```

### API endpoint organization

* `AuthController`: `POST api/auth/signup`, `login`, `verify-otp`, `resend-otp`, `forgot-password`, `reset-password`, `social-login`, `refresh-token`.
* `UsersController`: current profile, preferences, and deactivation.
* `HomeController`: home screen.
* `TransportController`: governorates, stations, and route planning.
* `HowToGoController`: route guidance.
* `EntertainmentController`: places by mood/category, details, and ratings.
* `RestaurantsController`: restaurants by governorate, details, ratings.
* `FavoritesController`: toggle/list favorites.
* `AiController`: AI trip plan, places, and route suggestions.
* `ComplaintsController`: violation types, submit, and current-user complaints.
* `NotificationsController`: list/read/read-all/delete.
* Admin controllers: complaints, entertainment, notifications, restaurants, and transport.

### Domain model inventory

* User aggregate candidate: `Users\Entities\User`, with `UserPreferences`, device tokens, active state, and user domain events.
* Identity persistence entity: `Identity\RefreshToken`; ASP.NET Identity `AppUser` is in Infrastructure.
* Transport: `Transport\Entities\Governorate`, `Station`, `TransportRoute`.
* Discovery: `Entertainment\Entities\Place`, `PlaceRating`; `Restaurants\Entities\Restaurant`, `RestaurantRating`, and nested `RestaurantOffer` record.
* Engagement: `Favorites\Entities\Favorite`, `Notifications\Entities\Notification`.
* Complaints: `Complaints\Entities\Complaint`.
* Value object: `Users\ValueObjects\UserPreferences`.
* Enums are used heavily for transport type/preferences, place category/mood, complaint state/type, favorite type, notification type, role, language, and social provider.

## Part 3 — Architecture Diagram

```mermaid
flowchart LR
    Client[Mobile/Web/Postman Client] --> API[MoveLens.API\nControllers + Middleware]
    API --> Auth[JWT Authentication\nASP.NET Identity]
    API --> App[MoveLens.Application\nMediatR Features]
    App --> Behaviors[Logging / Validation /\nPerformance / Exception behaviors]
    App --> Domain[MoveLens.Domain\nEntities + Rules + Events + Results]
    App --> Ports[Application ports\nIAppDbContext, services, repositories]
    Infra[MoveLens.Infrastructure\nEF repositories + adapters] --> Ports
    Infra --> Domain
    App --> Infra
    Infra --> SQL[(SQL Server\nEF Core + migrations)]
    Infra --> Cache[(IMemoryCache\ntransport stations/routes)]
    Infra --> AI[AI and routing HTTP APIs]
    Infra --> Email[Gmail SMTP + OTP template]
    Infra --> Push[Firebase push notifications]
    Infra --> Social[Facebook/Google social auth]
    Infra --> Jobs[Hangfire SQL storage/server]
    Domain -. domain events .-> Med[Application event handlers]
    Med --> Push
    SQL --> Infra
    App --> API
    API --> Client
```

The arrows represent actual project references and runtime flow; the `Application → Infrastructure` arrow is present in the project through API composition and Infrastructure implementations, although the Application layer primarily consumes abstractions.

## Part 4 — Domain Layer

### Shared domain primitives

* `src\MoveLens.Domain\Common\Entity.cs`: base `Guid Id`, in-memory domain-event collection, add/remove/clear methods. The constructor replaces an empty ID with a new GUID.
* `src\MoveLens.Domain\Common\AuditableEntity.cs`: adds `CreatedAtUtc`, `CreatedBy`, `LastModifiedUtc`, and `LastModifiedBy`.
* `src\MoveLens.Domain\Common\DomainEvent.cs`: abstract MediatR `INotification`.
* `src\MoveLens.Domain\Common\Results\Result.cs`, `Error.cs`, `ErrorKind.cs`, and `Results\Abstractions\IResult.cs`: success/error discriminated-style result, error code/description/kind, and implicit conversions.

### Entities and rules

| Entity/file | Properties and relationships | Rules/invariants |
|---|---|---|
| `Users\Entities\User.cs` | `FullName:string`, `IdentityId:string`, `DeviceTokens:List<string>`, `Preferences:UserPreferences`, `IsActive:bool`; inherits auditable base | `Create` requires non-empty identity/name and name ≤100; creates active user and `UserRegisteredEvent`. Profile/preferences changes are forbidden after deactivation. Device tokens cannot be blank or duplicated. Deactivation is idempotency-protected and emits an event. Aggregate-root candidate for user preferences/tokens. |
| `Transport\Entities\Governorate.cs` | `Name:string`, `IsActive:bool` | Name/active state are private-set; repository enforces active queries and duplicate-name checks. |
| `Transport\Entities\Station.cs` | `GovernorateId:Guid`, `Governorate`, `Name:string`, `PopularityScore:int`, `IsActive:bool`; belongs to Governorate | EF relationship is configured in `StationConfiguration`; active filtering is repository responsibility. |
| `Transport\Entities\TransportRoute.cs` | `FromStationId`, `FromStation`, `ToStationId`, `ToStation`, `TransportType`, `Name`, `DurationMinutes`, `WaitingTimeMinutes`, `OfficialFareEgp`, `IsActive` | Route validity and fare/duration constraints are primarily in command validators/configuration; route graph is consumed by planning logic. |
| `Complaints\Entities\Complaint.cs` | `UserId`, nullable `RouteId`, `ComplaintType`, `ComplaintStatus`, `Description`, `AdminNote` plus audit fields | Creation and status transitions are domain methods; `UpdateStatus` accepts admin note. |
| `Entertainment\Entities\Place.cs` | Place identity/name/category/mood/location/image/description/active/rating-related data (see entity and `PlaceConfiguration`) | Create/update methods protect state; ratings are separate entities and repository checks duplicate user ratings. |
| `Entertainment\Entities\PlaceRating.cs` | `PlaceId`, `UserId`, `Rating`, `Review`, created data | Separate rating record; uniqueness is application/repository enforced. |
| `Restaurants\Entities\Restaurant.cs` | Governorate/name/contact/address, rating aggregate fields, active state, nested `RestaurantOffer` collection | Offers are owned JSON data via EF `OwnsMany(...).ToJson()`; ratings are separate. |
| `Restaurants\Entities\RestaurantRating.cs` | `RestaurantId`, `UserId`, `Rating`, `Review`, `CreatedAtUtc` | Separate user rating; repository checks whether a user already rated. |
| `Favorites\Entities\Favorite.cs` | `UserId`, `ItemId`, `FavoriteType`, audit fields | A generic item reference; the entity itself notes that enum validation may be optional, so type safety is incomplete. |
| `Notifications\Entities\Notification.cs` | `UserId`, `NotificationType`, `Title`, `Body`, optional `ReferenceId`, `IsRead`, `CreatedAt` | Read/delete operations are handled by application commands and repository. |
| `Identity\RefreshToken.cs` | Token value, user ID, `ExpiresOnUtc`, audit fields | Factory validates token/user/expiry; token rotation removes the old token before issuing a new one. |

The exact property constraints and relationships are finalized in `src\MoveLens.Infrastructure\Persistence\Data\Configurations\*.cs`.

### Aggregates and boundaries

The clearest aggregate is `User`: creation and state transitions happen through methods, and preferences/device tokens are owned by the user. Other entities are modeled as independent persistence aggregates because their relationships are represented by IDs and repositories rather than public child collections. Ratings, favorites, notifications, and refresh tokens are separate write units.

This is **aggregate-style DDD**, not a fully enforced aggregate model: many invariants are in FluentValidation, repositories, or EF configuration rather than in entity methods.

### Value object

`src\MoveLens.Domain\Users\ValueObjects\UserPreferences.cs` represents moods, language, maximum budget, and favorite governorates. It exposes read-only lists, defaults to Arabic/no budget/no preferences, and rejects negative budgets. It is persisted as an owned object/JSON-like structure in `UserConfiguration`. It is a class, not a record, and does not override equality; reference equality therefore applies unless EF/value-object usage supplies comparison indirectly. This is an implementation inconsistency to address when copying the pattern: immutable record/value semantics would be safer.

### Domain events

* `Users\Events\UserRegisteredEvent.cs`
* `Users\Events\UserProfileUpdatedEvent.cs`
* `Users\Events\UserPreferencesUpdatedEvent.cs`
* `Users\Events\UserDeactivatedEvent.cs`

`User` queues events. `AppDbContext.SaveChangesAsync` persists first, finds `Entity` instances with events, clears them, and publishes each through `IMediator.Publish`. `Features\Notifications\Commands\EventHandlers\UserRegisteredPushNotificationHandler.cs` consumes the registration event and connects it to notification/push behavior. Events are in-process and post-persistence; there is no outbox or cross-process broker.

No standalone domain service class was found. Pure route-weight calculation is implemented in the Application service `Features\Transport\Services\RouteWeightCalculator.cs`; external calls and persistence remain Infrastructure concerns.

### Domain interfaces

Repository abstractions are in:

* `Complaints\Abstractions\IComplaintRepository.cs`
* `Entertainment\Abstractions\IPlaceRepository.cs`
* `Favorites\Abstraction\IFavoriteRepository.cs`
* `Notifications\Abstractions\INotificationRepository.cs`
* `Restaurants\Abstractions\IRestaurantRepository.cs`
* `Transport\Abstractions\IGovernorateRepository.cs`
* `Transport\Abstractions\IStationRepository.cs`
* `Transport\Abstractions\ITransportRouteRepository.cs`
* `Users\Abstraction\IUserRepository.cs`

They belong to the domain-facing side because use cases require persistence capabilities without knowing EF implementation details. Identity, email, AI, push, caching, and DbContext ports instead live under `Application\Common\Interfaces`, showing two competing port-placement conventions.

## Part 5 — Application Layer

### Feature map

Each feature follows the same request-file → handler → optional validator/DTO/mapping arrangement.

| Feature | Commands | Queries | Other components |
|---|---|---|---|
| AI | — | `GetAiTripPlan`, `GetAiPlaces`, `GetAiRoute` | `AI\Dtos\AiTripPlanResponse.cs` |
| Complaints | Submit, update status, delete | all complaints, user complaints, violation types | `Complaints\Dtos\ComplaintDto.cs`, validators |
| Entertainment | create/update/delete/rate place | all/by category/by mood/detail/for edit | DTOs and `EntertainmentMappingProfile.cs` |
| Favorites | toggle favorite | user favorites | `Favorites` DTO/query handlers |
| Home | — | `Home\Queries\GetHomeScreenQuery*` | Aggregated home response |
| Identity | forgot/resend/reset/verify OTP, social login | refresh token, get user by ID | `Identity\Dtos`, `TokenResponse.cs` |
| Notifications | send/delete/mark read/mark all read | current-user notifications | user-registration event handler and DTOs |
| Restaurants | create/update/delete/rate/add offer | by governorate/by ID/detail/for edit | DTOs and `RestaurantsMappingProfile.cs` |
| Transport | governorate/station/route CRUD | governorates, stations, trip planning | `RouteWeightCalculator`, transport DTOs |
| Users | register/update profile/update preferences/deactivate | profile/login | user DTOs and validators |

Representative paths:

```text
src\MoveLens.Application\Features\<Feature>\Commands\<UseCase>\
    <Command>.cs
    <Command>Handler.cs
    <Command>Validator.cs              # when validation is needed
src\MoveLens.Application\Features\<Feature>\Queries\<UseCase>\
    <Query>.cs
    <Query>Handler.cs
src\MoveLens.Application\Features\<Feature>\Dtos\
src\MoveLens.Application\Features\<Feature>\Mappers\
```

### CQRS and MediatR

`src\MoveLens.Application\DependencyInjection.cs` scans the Application assembly, registers validators, registers MediatR handlers, and adds:

1. `LoggingBehaviour<>` as an open request pre-processor.
2. `ValidationBehaviour<,>`.
3. `PerformanceBehaviour<,>`.
4. `UnhandledExceptionBehaviour<,>`.

Controllers depend on `ISender`, not concrete handlers. Commands and queries generally implement `IRequest<Result<T>>` and handlers return `Result<T>`, `Result<Created/Updated/Deleted>`, or a domain result.

### Validation

Validators use FluentValidation and are discovered with `AddValidatorsFromAssembly`. The pipeline validates only when a matching validator is available. Invalid rules become `Error.Validation` objects. Presentation suppresses automatic model-state responses in `API\DependencyInjection.cs`, so the MediatR pipeline is the main consistent validation path.

**Reusable caution:** the current cast to `dynamic` in `ValidationBehaviour` bypasses compile-time response typing. A new template should use a typed result factory or constrain a result response more strongly.

### DTOs and mapping

API request models are separate from Application commands. Application DTOs are feature-local. AutoMapper is registered across the Application assembly; explicit profiles currently exist at:

* `Features\Entertainment\Mappers\EntertainmentMappingProfile.cs`
* `Features\Restaurants\Mappers\RestaurantsMappingProfile.cs`

Some handlers also construct DTOs manually. This mixed strategy is actual behavior and should be standardized in a future template.

## Part 6 — Infrastructure Layer

### Database and repositories

`Persistence\Data\DbContext\AppDbContext.cs` inherits `IdentityDbContext<AppUser>` and exposes DbSets for users, refresh tokens, transport, complaints, entertainment, restaurants, notifications, and favorites. `OnModelCreating` applies all configurations from the Infrastructure assembly.

Repositories are scoped in `Infrastructure\DependencyInjection.cs`:

* `Repositories\Users\UserRepository.cs`
* `Repositories\Transport\GovernorateRepository.cs`
* `StationRepository.cs`
* `TransportRouteRepository.cs`
* `Repositories\Complaints\ComplaintRepository.cs`
* `Repositories\Entertainment\PlaceRepository.cs`
* `Repositories\Restaurants\RestaurantRepository.cs`
* `Repositories\Favorites\FavoriteRepository.cs`
* `Repositories\Notifications\NotificationRepository.cs`

They use EF LINQ, `Include`/`ThenInclude` for graph reads, `AsNoTracking` for read paths where applicable, and call `SaveChangesAsync` for writes. There is no generic repository; repositories are feature-specific.

### Persistence and migrations

Entity configurations are under `Persistence\Data\Configurations` for every major entity. Highlights:

* Required/max-length/decimal constraints and default active/read values.
* Station and route navigation relationships.
* User owned preference/list persistence and device tokens in `UserConfiguration.cs`.
* Restaurant offers owned as JSON in `RestaurantConfiguration.cs`.
* Migrations: `20260515215807_Intials`, `20260606132613_Favorites`, and `AppDbContextModelSnapshot.cs`.
* `AppDbContextInitializer.cs` and `AppDbContextFactory.cs` provide startup/design-time setup; `Program.cs` calls `InitializeDatabaseAsync`.

### Identity and authorization

* `Identity\AppUser.cs` is the ASP.NET Identity user.
* `Identity\IdentityService.cs` handles creation, password authentication, roles, social-user creation, and identity profile updates.
* `Identity\TokenProvider.cs` creates HMAC-SHA256 JWTs, adds user/role/custom claims, stores refresh tokens, validates expired tokens for refresh, and rotates refresh tokens.
* Identity settings: 8-character password, digit, uppercase, five failed attempts, 15-minute lockout, unique email.
* API config uses issuer/audience/signing-key/lifetime validation.
* Controllers use `[Authorize]` and admin controllers use `[Authorize(Roles = "Admin")]`.

### External services

* `ExternalServices\AiService.cs`: named `HttpClient` for `/ai/trip-plan`, `/ai/places/{city}`, and a routing-agent `/api/v1/routes/suggest` endpoint with bearer API key.
* `ExternalServices\FirebasePushNotificationService.cs`: Firebase push adapter registered through typed `HttpClient`.
* `Services\GmailEmailService.cs`: Gmail SMTP delivery.
* `Services\EmailTemplateService.cs`: reads the OTP template.
* `Services\OtpService.cs`: OTP generation/verification policy.
* `Identity\SocialAuthService.cs`: social token verification.

### Caching and background jobs

`Caching\TransportCacheService.cs` uses `IMemoryCache` with 30-minute absolute and 10-minute sliding expiry for stations/routes. `InvalidateAll` is available, but callers must invoke it after transport mutations; verify each mutation handler when reusing this template.

`DependencyInjection.BackgroundJobs` configures Hangfire SQL Server storage and `AddHangfireServer`. `Program.cs` exposes `/hangfire`. No recurring/job class was found in the tracked source.

### Configuration and registration

`Infrastructure\DependencyInjection.cs` is the composition extension. It registers settings, memory cache, EF/DbContext, Identity/JWT, repositories, email, social auth, transport services, notifications, AI, and Hangfire. Settings classes are in `Infrastructure\Settings` (`AiApiSettings`, `FacebookSettings`, `GmailSettings`, `GoogleSettings`, `JwtSettings`, `SocialAuthSettings`) plus Application `OtpSettings`.

## Part 7 — Presentation/API Layer

### Controllers and contracts

Controllers are split into `Controllers\Public` and `Controllers\Admin`. Request contracts are feature-grouped under `Requests\Auth`, `Complaints`, `Entertainment`, `Restaurants`, `Transport`, and `Users`. The API returns `ApiResponse<T>` for normal Result-based outcomes.

`API\DependencyInjection.cs` enables controllers, string enum JSON conversion, endpoint explorer, `IHttpContextAccessor`, current-user access, fixed-window auth rate limiting, and Swagger JWT configuration.

### Middleware and error handling

`Program.cs` order is: database initialization, Swagger, Serilog request logging, HTTPS redirection, static files, rate limiter, authentication, authorization, Hangfire dashboard, `GlobalExceptionMiddleware`, controllers.

`GlobalExceptionMiddleware` logs method/path/trace ID, returns `application/problem+json`, exposes exception detail only in development, and maps:

* `KeyNotFoundException` → 404
* `UnauthorizedAccessException` → 401
* `ArgumentException` → 400
* all other exceptions → 500

Expected business errors normally bypass this middleware through `ResultExtensions.ToActionResult`, which maps `ErrorKind` to 400/401/403/404/409/422/500 and wraps messages in `ApiResponse`.

### API documentation and static content

Swagger is configured in `API\DependencyInjection.cs` with a bearer security scheme and API title/version. Static images and email templates are served/copied from `wwwroot` and `Templates`.

## Part 8 — Reusable Patterns and Templates

### 1. Feature-oriented CQRS

**Files:** `Application\Features\*`, `API\Controllers\*`, `Application\DependencyInjection.cs`.

```csharp
public sealed record GetItemQuery(Guid Id) : IRequest<Result<ItemDto>>;

public sealed class GetItemQueryHandler(IItemRepository repository)
    : IRequestHandler<GetItemQuery, Result<ItemDto>>
{
    public async Task<Result<ItemDto>> Handle(GetItemQuery request, CancellationToken ct)
    {
        var item = await repository.GetByIdAsync(request.Id, ct);
        return item is null
            ? Error.NotFound("Item.NotFound", "Item was not found.")
            : new ItemDto(item.Id, item.Name);
    }
}
```

Use when endpoints represent distinct business use cases. MoveLens uses it to keep transport, discovery, identity, and engagement workflows independently discoverable.

### 2. Result/error boundary

**Files:** `Domain\Common\Results\Result.cs`, `Error.cs`, `API\Extensions\ResultExtensions.cs`.

Return `Result<T>` for expected business failures; translate once at the API edge. Preserve error codes so clients and logs can distinguish validation, authorization, conflict, and not-found cases.

### 3. Domain event queue and dispatch

**Files:** `Domain\Common\Entity.cs`, `Domain\Common\DomainEvent.cs`, `Infrastructure\Persistence\Data\DbContext\AppDbContext.cs`.

```csharp
entity.AddDomainEvent(new UserRegisteredEvent(entity.Id));
await db.SaveChangesAsync(ct); // persists, clears, publishes through IMediator
```

Use for in-process side effects such as push notifications. For distributed reliability, add an outbox before copying this pattern across service boundaries.

### 4. Aggregate mutation methods

**File:** `Domain\Users\Entities\User.cs`.

Factories and methods (`Create`, `UpdateProfile`, `Deactivate`, `AddDeviceToken`) keep invariants close to state. Use private setters and return domain results. Keep cross-aggregate checks in Application services.

### 5. Specific repository ports

**Files:** Domain `*\Abstractions\I*.cs`; Infrastructure `Persistence\Repositories\*`.

Prefer feature-specific interfaces such as `ITransportRouteRepository` to a generic repository when query shapes and includes are domain-specific. Keep EF query details in Infrastructure.

### 6. MediatR pipeline cross-cutting concerns

**Files:** `Application\Common\Behaviours\*.cs`.

Register open behaviors once. Logging adds request/user context; performance measures slow requests; validation returns typed errors; exception behavior logs and rethrows for the API middleware.

### 7. Options-based integration setup

**Files:** `Infrastructure\Settings\*.cs`, `Infrastructure\DependencyInjection.cs`, `ExternalServices\AiService.cs`.

Bind a section to a settings class, register a named/typed HttpClient, and inject `IOptions<T>`. Set explicit timeouts and convert non-success external responses to a stable application error.

### 8. Cache-aside service

**File:** `Infrastructure\Caching\TransportCacheService.cs`.

Check memory cache, load active records through a repository on miss, set absolute/sliding expiration, and expose invalidation. Add invalidation calls to every mutation handler before adopting it.

### 9. API result envelope

**Files:** `API\Models\ApiResponse.cs`, `API\Extensions\ResultExtensions.cs`.

Use a stable `{ success, message, data, errors }` contract for clients. Keep status-code selection in one extension rather than duplicating mappings in controllers.

### 10. Composition-root registration

**Files:** `API\Program.cs`, `API\DependencyInjection.cs`, `Application\DependencyInjection.cs`, `Infrastructure\DependencyInjection.cs`.

Keep each layer’s registration in an extension and make `Program.cs` a readable pipeline/composition root. This is the most directly reusable startup pattern in the repository.

## Part 9 — Testing Strategy

### Projects and tools

* `Tests\MoveLens.UnitTests\MoveLens.Domain.UnitTests.csproj`: xUnit, NSubstitute, coverlet; references Domain.
* `Tests\MoveLens.Application.UnitTests\MoveLens.Application.UnitTests.csproj`: xUnit, NSubstitute, coverlet; references Application and Domain.

### Existing examples

* Domain: `Users\UserTests.cs`, `Identity\RefreshTokenTests.cs`.
* Application behaviors: `Behaviours\LoggingBehaviourTests.cs`, `PerformanceBehaviourTests.cs`, `UnhandledExceptionBehaviourTests.cs`.
* User handlers: registration, profile, preferences, profile query, and login tests under `Application.UnitTests\Users`.

Tests use substitutes for repositories/services and assert handler/result behavior. There is no API integration-test project, WebApplicationFactory suite, database-container test, external-service contract test, or measured coverage gate in the solution. Coverage collection is installed but no threshold is configured.

## Part 10 — Deployment and Configuration

### Local/container deployment

`docker-compose.yml` runs SQL Server 2022 Developer with a persistent volume and the API container on ports configured by `HTTP_PORT`/`HTTPS_PORT`. The API receives a SQL Server connection string through environment variables and waits for the SQL health check.

`Dockerfile` uses:

1. .NET 10 preview ASP.NET runtime base.
2. .NET 10 preview SDK restore/build stage.
3. Publish stage with `UseAppHost=false`.
4. Minimal final image running `dotnet MoveLens.API.dll`.

### CI/CD

`.github\workflows\CI.yml` triggers manually or on pushes to `New_Version`, restores/builds the solution, installs `dotnet-ef`, applies migrations, sets Production environment, publishes the API, and invokes IIS WebDeploy using GitHub secrets. Validate the malformed password argument before production use.

### Environment/secrets

`DotNetEnv.Env.Load()` is called in `API\Program.cs`. Configuration can come from `appsettings*.json`, `.env`, environment variables, and GitHub secrets. Connection strings, JWT secret, Gmail password, social secrets, Firebase credentials, AI keys, and deployment credentials must not be committed; current tracked files contain empty/placeholders and should be replaced through deployment secret injection.

### Blueprint checklist for a new project

1. Create the four projects and two tests with the same project-reference direction, deciding whether Infrastructure may reference Application.
2. Add layer-specific `DependencyInjection` extensions.
3. Define domain entities/events/results before persistence mappings.
4. Add one feature vertically through request, handler, validator, repository port, implementation, controller, and test.
5. Add EF configurations and migrations; initialize only in controlled environments.
6. Add JWT/Identity and explicitly protect admin/dashboard routes.
7. Add external adapters behind Application interfaces with timeouts and typed failures.
8. Add integration tests and coverage thresholds before declaring production readiness.
9. Move every secret to environment/secret management and validate CI deployment commands.
10. Add an outbox if domain events must survive process failure or cross service boundaries.

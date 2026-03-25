FROM mcr.microsoft.com/dotnet/nightly/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/nightly/sdk:10.0-preview AS build
WORKDIR /src

COPY src/MoveLens.API/MoveLens.API.csproj MoveLens.API/
COPY src/MoveLens.Application/MoveLens.Application.csproj MoveLens.Application/
COPY src/MoveLens.Domain/MoveLens.Domain.csproj MoveLens.Domain/
COPY src/MoveLens.Infrastructure/MoveLens.Infrastructure.csproj MoveLens.Infrastructure/

RUN dotnet restore MoveLens.API/MoveLens.API.csproj

COPY src/ .

WORKDIR /src/MoveLens.API
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false --no-restore

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "MoveLens.API.dll"]
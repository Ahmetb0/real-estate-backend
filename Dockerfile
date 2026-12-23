# Stage 1: Build and publish the .NET 9.0 API
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY RealEstate.sln ./
COPY src/RealEstate.Core/RealEstate.Core.csproj src/RealEstate.Core/
COPY src/RealEstate.Api/RealEstate.Api.csproj src/RealEstate.Api/
RUN dotnet restore src/RealEstate.Api/RealEstate.Api.csproj

COPY src/ src/
RUN dotnet publish src/RealEstate.Api/RealEstate.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

# Stage 2: Minimal ASP.NET Core 9.0 runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Install curl for container health checks
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

# Prepare persistent SQLite data directory for the non-root app user
RUN mkdir -p /app/data && chown -R app:app /app/data

COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://+:8080 \
    ConnectionStrings__DefaultConnection="Data Source=/app/data/realestate.db"

EXPOSE 8080

HEALTHCHECK --interval=15s --timeout=5s --start-period=10s --retries=5 \
    CMD curl --fail --silent http://localhost:8080/health || exit 1

USER app

ENTRYPOINT ["dotnet", "RealEstate.Api.dll"]

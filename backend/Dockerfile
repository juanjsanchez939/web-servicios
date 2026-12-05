# Stage 1: Build & publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props global.json StackFive.sln ./
COPY src/StackFive.Domain/StackFive.Domain.csproj src/StackFive.Domain/
COPY src/StackFive.Application/StackFive.Application.csproj src/StackFive.Application/
COPY src/StackFive.Infrastructure/StackFive.Infrastructure.csproj src/StackFive.Infrastructure/
COPY src/StackFive.Api/StackFive.Api.csproj src/StackFive.Api/

RUN dotnet restore src/StackFive.Api/StackFive.Api.csproj

COPY src/ src/

RUN dotnet publish src/StackFive.Api/StackFive.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Stage 2: Runtime (non-root)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .

USER app
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD curl -fsS http://localhost:8080/api/health || exit 1

ENTRYPOINT ["dotnet", "StackFive.Api.dll"]

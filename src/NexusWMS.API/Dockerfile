# ── Stage 1: build ────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /repo

# Copy solution + project files first (layer-cache for restore)
COPY NexusWMS.slnx ./
COPY src/NexusWMS.Domain/NexusWMS.Domain.csproj               src/NexusWMS.Domain/
COPY src/NexusWMS.Application/NexusWMS.Application.csproj     src/NexusWMS.Application/
COPY src/NexusWMS.Infrastructure/NexusWMS.Infrastructure.csproj src/NexusWMS.Infrastructure/
COPY src/NexusWMS.API/NexusWMS.API.csproj                      src/NexusWMS.API/

RUN dotnet restore src/NexusWMS.API/NexusWMS.API.csproj

# Copy source and publish
COPY src/NexusWMS.Domain/       src/NexusWMS.Domain/
COPY src/NexusWMS.Application/  src/NexusWMS.Application/
COPY src/NexusWMS.Infrastructure/ src/NexusWMS.Infrastructure/
COPY src/NexusWMS.API/          src/NexusWMS.API/

RUN dotnet publish src/NexusWMS.API/NexusWMS.API.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# ── Stage 2: runtime ──────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Non-root user for security
RUN addgroup --system --gid 1001 appgroup \
 && adduser  --system --uid 1001 --ingroup appgroup --no-create-home appuser

COPY --from=build /app/publish ./

# Health check
HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

USER appuser
EXPOSE 8080
ENTRYPOINT ["dotnet", "NexusWMS.API.dll"]

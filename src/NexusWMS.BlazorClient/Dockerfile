# ── Stage 1: build ────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /repo

# Restore layer cache
COPY NexusWMS.slnx ./
COPY src/NexusWMS.ApiClient/NexusWMS.ApiClient.csproj     src/NexusWMS.ApiClient/
COPY src/NexusWMS.BlazorClient/NexusWMS.BlazorClient.csproj src/NexusWMS.BlazorClient/

RUN dotnet restore src/NexusWMS.BlazorClient/NexusWMS.BlazorClient.csproj

COPY src/NexusWMS.ApiClient/   src/NexusWMS.ApiClient/
COPY src/NexusWMS.BlazorClient/ src/NexusWMS.BlazorClient/

RUN dotnet publish src/NexusWMS.BlazorClient/NexusWMS.BlazorClient.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# ── Stage 2: serve with nginx ─────────────────────────────────────────────────
FROM nginx:alpine AS runtime

# Remove default nginx static assets
RUN rm -rf /usr/share/nginx/html/*

# Copy Blazor WASM output (wwwroot)
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html

# SPA-aware nginx config
COPY src/NexusWMS.BlazorClient/nginx.conf /etc/nginx/nginx.conf

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]

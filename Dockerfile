# ── Stage 1: Build ───────────────────────────────────
# .NET 10 SDK — matches your project's target framework
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project file first (Docker caches this layer for speed)
COPY ["TTI_StudentCampusHub.csproj", "."]

# Restore NuGet packages
RUN dotnet restore "TTI_StudentCampusHub.csproj"

# Copy all source files into the container
COPY . .

# Publish a release build to /app/publish
RUN dotnet publish "TTI_StudentCampusHub.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# ── Stage 2: Run ─────────────────────────────────────
# Smaller runtime-only image — no SDK overhead in production
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Copy the published output from Stage 1
COPY --from=build /app/publish .

# Render injects PORT as an environment variable.
# This tells ASP.NET Core which port to listen on.
ENV ASPNETCORE_URLS=http://+:${PORT:-10000}

# Start the app — use YOUR actual project dll name
ENTRYPOINT ["dotnet", "TTI_StudentCampusHub.dll"]
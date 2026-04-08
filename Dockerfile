# ── Stage 1: Build the app ──────────────────────────
# Use the official .NET 8 SDK image to compile the code
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Set working directory inside the container
WORKDIR /src

# Copy the project file first (for layer caching)
COPY ["TTI_StudentCampusHub.csproj", "."]

# Restore NuGet packages
RUN dotnet restore "./TTI_StudentCampusHub.csproj"

# Copy all remaining source files
COPY . .

# Build and publish a release version to the /app folder
RUN dotnet publish "TTI_StudentCampusHub.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# ── Stage 2: Run the app ─────────────────────────────
# Use the smaller ASP.NET runtime image (not the full SDK)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

# Copy the published files from Stage 1
COPY --from=build /app/publish .

# Render passes the PORT environment variable.
# This tells ASP.NET Core to listen on that port.
ENV ASPNETCORE_URLS=http://+:${PORT:-10000}

# Start the application
ENTRYPOINT ["dotnet", "TTI_StudentCampusHub.dll"]
# Stage 1: Build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy all project files
COPY . .

# Restore NuGet packages
RUN dotnet restore

# Build and publish the app to /app folder
RUN dotnet publish -c Release -o /app

# Stage 2: Run the app
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Copy published app from build stage
COPY --from=build /app .

# Run the app
ENTRYPOINT ["dotnet", "GameMCQ-MVC-AHG.dll"]

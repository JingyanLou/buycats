# Use the official .NET 8.0 SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["BuyCats.Api/BuyCats.Api.csproj", "BuyCats.Api/"]
COPY ["BuyCats.Data/BuyCats.Data.csproj", "BuyCats.Data/"]
RUN dotnet restore "BuyCats.Api/BuyCats.Api.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/BuyCats.Api"
RUN dotnet build "BuyCats.Api.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "BuyCats.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Use the official .NET 8.0 runtime image for the final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BuyCats.Api.dll"]
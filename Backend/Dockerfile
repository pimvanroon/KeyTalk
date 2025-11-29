# Use the .NET 8 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy solution and project files
COPY ["keytalk.sln", "./"]
COPY ["Backend/KeyTalk.Backend.csproj", "Backend/"]
COPY ["Contracts/Contracts.csproj", "Contracts/"]
COPY ["Contracts/Protos/", "Contracts/Protos/"]

# Build contracts project first
WORKDIR "/src/Contracts"
RUN dotnet build "Contracts.csproj" -c $BUILD_CONFIGURATION

# Now build backend (references proto DLL)
WORKDIR "/src"
COPY Backend/ Backend/

WORKDIR "/src/Backend"
# Restore to pick up proto DLL reference
RUN dotnet restore "KeyTalk.Backend.csproj"
RUN dotnet build "KeyTalk.Backend.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish the application
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "KeyTalk.Backend.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Use the ASP.NET runtime image for running
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 50051

# Copy published files from publish stage
COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:50051
ENV ASPNETCORE_ENVIRONMENT=Production

# Run the application
ENTRYPOINT ["dotnet", "KeyTalk.Backend.dll"]

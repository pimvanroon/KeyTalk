# Use the .NET 8 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy solution and project files
COPY ["keytalk.sln", "./"]
COPY ["Frontend/KeyTalk.csproj", "Frontend/"]
COPY ["Contracts/Contracts.csproj", "Contracts/"]
COPY ["Contracts/Protos/", "Contracts/Protos/"]

# Build contracts project first
WORKDIR "/src/Contracts"
RUN dotnet build "Contracts.csproj" -c $BUILD_CONFIGURATION

# Now build frontend (references proto DLL)
WORKDIR "/src/Frontend"
COPY Frontend/Components/ ./Components/
COPY Frontend/Bridge/ ./Bridge/
COPY Frontend/Data/ ./Data/
COPY Frontend/Services/ ./Services/
COPY Frontend/Pages/ ./Pages/
COPY Frontend/wwwroot/ ./wwwroot/
COPY Frontend/Properties/ ./Properties/
COPY Frontend/Program.cs ./
COPY Frontend/_Imports.razor ./
COPY Frontend/appsettings*.json ./

# Restore to pick up proto DLL reference
RUN dotnet restore "KeyTalk.csproj"
RUN dotnet build "KeyTalk.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish the application
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR "/src/Frontend"
RUN dotnet publish "KeyTalk.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Use the ASP.NET runtime image for running
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

# Copy published files from publish stage
COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV BackendMode=Mock

# Run the application
ENTRYPOINT ["dotnet", "KeyTalk.dll"]

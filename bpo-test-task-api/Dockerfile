FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["bpo-test-task-api/bpo-test-task-api.csproj", "bpo-test-task-api/"]
COPY ["bpo-test-task-database/bpo-test-task-database.csproj", "bpo-test-task-database/"]
COPY ["bpo-test-task-exceptions/bpo-test-task-exceptions.csproj", "bpo-test-task-exceptions/"]
COPY ["bpo-test-task-models/bpo-test-task-models.csproj", "bpo-test-task-models/"]
COPY ["bpo-test-task-services/bpo-test-task-services.csproj", "bpo-test-task-services/"]
COPY ["bpo-test-task-utils/bpo-test-task-utils.csproj", "bpo-test-task-utils/"]
RUN dotnet restore "./bpo-test-task-api/bpo-test-task-api.csproj"
COPY . .
WORKDIR "/src/bpo-test-task-api"
RUN dotnet build "./bpo-test-task-api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./bpo-test-task-api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "bpo-test-task-api.dll"]

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["src/ProjectManagement.API/ProjectManagement.API.csproj", "src/ProjectManagement.API/"]
COPY ["src/ProjectManagement.Application/ProjectManagement.Application.csproj", "src/ProjectManagement.Application/"]
COPY ["src/ProjectManagement.Domain/ProjectManagement.Domain.csproj", "src/ProjectManagement.Domain/"]
COPY ["src/ProjectManagement.Infrastructure/ProjectManagement.Infrastructure.csproj", "src/ProjectManagement.Infrastructure/"]

RUN dotnet restore "src/ProjectManagement.API/ProjectManagement.API.csproj"
COPY . .

WORKDIR "/src/src/ProjectManagement.API"
RUN dotnet build "ProjectManagement.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "ProjectManagement.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProjectManagement.API.dll"]

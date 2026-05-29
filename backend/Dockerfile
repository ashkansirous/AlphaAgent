# Multi-stage build for the AlphaAgent API. CI pushes this image to GHCR.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj files first so the restore layer caches across code-only changes.
COPY AlphaAgent.slnx ./
COPY src/AlphaAgent.Domain/AlphaAgent.Domain.csproj                 src/AlphaAgent.Domain/
COPY src/AlphaAgent.Contracts/AlphaAgent.Contracts.csproj           src/AlphaAgent.Contracts/
COPY src/AlphaAgent.Infrastructure/AlphaAgent.Infrastructure.csproj src/AlphaAgent.Infrastructure/
COPY src/AlphaAgent.Agents/AlphaAgent.Agents.csproj                 src/AlphaAgent.Agents/
COPY src/AlphaAgent.Api/AlphaAgent.Api.csproj                       src/AlphaAgent.Api/
COPY src/AlphaAgent.Worker/AlphaAgent.Worker.csproj                 src/AlphaAgent.Worker/
RUN dotnet restore src/AlphaAgent.Api/AlphaAgent.Api.csproj

# Copy the rest of the sources and publish the API.
COPY src/ src/
RUN dotnet publish src/AlphaAgent.Api/AlphaAgent.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
# The aspnet base image ships a non-root 'app' user.
USER app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "AlphaAgent.Api.dll"]

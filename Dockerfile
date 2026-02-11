FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files and restore
COPY src/RPL.Api/RPL.Api.csproj ./src/RPL.Api/
RUN dotnet restore ./src/RPL.Api/RPL.Api.csproj

# Copy everything and publish
COPY . .
WORKDIR /src/src/RPL.Api
RUN dotnet publish -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

RUN mkdir -p /app/data/index /app/logs

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5200
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 5200

ENTRYPOINT ["dotnet", "RPL.Api.dll"]

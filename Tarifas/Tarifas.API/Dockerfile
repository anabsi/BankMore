FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Tarifas/Tarifas.API/Tarifas.API.csproj", "Tarifas/Tarifas.API/"]
COPY ["Tarifas/Tarifas.Domain/Tarifas.Domain.csproj", "Tarifas/Tarifas.Domain/"]
COPY ["Tarifas/Tarifas.Infrastructure/Tarifas.Infrastructure.csproj", "Tarifas/Tarifas.Infrastructure/"]

RUN dotnet restore "Tarifas/Tarifas.API/Tarifas.API.csproj"

COPY Tarifas/ ./Tarifas/

WORKDIR "/src/Tarifas/Tarifas.API"
RUN dotnet build "Tarifas.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Tarifas.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Tarifas.API.dll"]

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Tarifas/Tarifas.Worker/Tarifas.Worker.csproj", "Tarifas/Tarifas.Worker/"]
COPY ["Tarifas/Tarifas.Domain/Tarifas.Domain.csproj", "Tarifas/Tarifas.Domain/"]
COPY ["Tarifas/Tarifas.Infrastructure/Tarifas.Infrastructure.csproj", "Tarifas/Tarifas.Infrastructure/"]

RUN dotnet restore "Tarifas/Tarifas.Worker/Tarifas.Worker.csproj"

COPY Tarifas/ ./Tarifas/

WORKDIR "/src/Tarifas/Tarifas.Worker"
RUN dotnet build "Tarifas.Worker.csproj" -c Release -o /app/build

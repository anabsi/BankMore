FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Transferencia/Transferencia.API/Transferencia.API.csproj", "Transferencia/Transferencia.API/"]
COPY ["Transferencia/Transferencia.Application/Transferencia.Application.csproj", "Transferencia/Transferencia.Application/"]
COPY ["Transferencia/Transferencia.Domain/Transferencia.Domain.csproj", "Transferencia/Transferencia.Domain/"]
COPY ["Transferencia/Transferencia.Infrastructure/Transferencia.Infrastructure.csproj", "Transferencia/Transferencia.Infrastructure/"]

RUN dotnet restore "Transferencia/Transferencia.API/Transferencia.API.csproj"

COPY Transferencia/ ./Transferencia/

WORKDIR "/src/Transferencia/Transferencia.API"
RUN dotnet build "Transferencia.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Transferencia.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Transferencia.API.dll"]

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ContaCorrente/ContaCorrente.API/ContaCorrente.API.csproj", "ContaCorrente/ContaCorrente.API/"]
COPY ["ContaCorrente/ContaCorrente.Application/ContaCorrente.Application.csproj", "ContaCorrente/ContaCorrente.Application/"]
COPY ["ContaCorrente/ContaCorrente.Domain/ContaCorrente.Domain.csproj", "ContaCorrente/ContaCorrente.Domain/"]
COPY ["ContaCorrente/ContaCorrente.Infrastructure/ContaCorrente.Infrastructure.csproj", "ContaCorrente/ContaCorrente.Infrastructure/"]

RUN dotnet restore "ContaCorrente/ContaCorrente.API/ContaCorrente.API.csproj"

COPY ContaCorrente/ ContaCorrente/

WORKDIR "/src/ContaCorrente/ContaCorrente.API"
RUN dotnet build "ContaCorrente.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ContaCorrente.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

RUN mkdir -p /app/data

ENTRYPOINT ["dotnet", "ContaCorrente.API.dll"]

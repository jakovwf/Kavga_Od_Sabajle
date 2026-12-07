# Build kontekst je koren repoa:  docker build -f server/Dockerfile .

# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Prvo samo projektni fajlovi, da se restore kesira dok se ne promene zavisnosti.
COPY server/Directory.Build.props server/Directory.Build.targets ./
COPY server/Game.Api/Game.Api.csproj                 Game.Api/
COPY server/Game.Application/Game.Application.csproj Game.Application/
COPY server/Game.Contracts/Game.Contracts.csproj     Game.Contracts/
COPY server/Game.Domain/Game.Domain.csproj           Game.Domain/
COPY server/Game.Messaging/Game.Messaging.csproj     Game.Messaging/
COPY server/Game.Persistence/Game.Persistence.csproj Game.Persistence/
RUN dotnet restore Game.Api/Game.Api.csproj

COPY server/ .
RUN dotnet publish Game.Api/Game.Api.csproj -c Release -o /app --no-restore /p:UseAppHost=false

# ---- runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
# Ne-root korisnik koji postoji u zvanicnoj .NET slici
USER $APP_UID
ENTRYPOINT ["dotnet", "Game.Api.dll"]

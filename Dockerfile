FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY wall-aca-backend/wall-aca-backend.csproj wall-aca-backend/
RUN dotnet restore wall-aca-backend/wall-aca-backend.csproj

COPY wall-aca-backend/ wall-aca-backend/
RUN dotnet publish wall-aca-backend/wall-aca-backend.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .
EXPOSE 8080

ENTRYPOINT ["dotnet", "wall-aca-backend.dll"]
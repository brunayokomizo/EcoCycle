FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY EcoCycle.sln ./
COPY src/EcoCycle.Api/EcoCycle.Api.csproj src/EcoCycle.Api/
RUN dotnet restore src/EcoCycle.Api/EcoCycle.Api.csproj
COPY src/EcoCycle.Api/ src/EcoCycle.Api/
RUN dotnet publish src/EcoCycle.Api/EcoCycle.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "EcoCycle.Api.dll"]

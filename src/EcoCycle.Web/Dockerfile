FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY EcoCycle.sln ./
COPY src/EcoCycle.Web/EcoCycle.Web.csproj src/EcoCycle.Web/
RUN dotnet restore src/EcoCycle.Web/EcoCycle.Web.csproj
COPY src/EcoCycle.Web/ src/EcoCycle.Web/
RUN dotnet publish src/EcoCycle.Web/EcoCycle.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys && chown -R $APP_UID /home/app/.aspnet
ENV ASPNETCORE_URLS=http://+:8081
EXPOSE 8081
USER $APP_UID
ENTRYPOINT ["dotnet", "EcoCycle.Web.dll"]

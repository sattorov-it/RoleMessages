FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish WebApi/WebApi.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN mkdir uploads && chown $APP_UID uploads
USER $APP_UID
ENTRYPOINT ["dotnet", "WebApi.dll"]

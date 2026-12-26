FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore EventManagement.sln
RUN dotnet publish src/EventManagement.API/EventManagement.API.csproj \
    --configuration Release \
    --no-restore \
    --output /out \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build --chown=$APP_UID:$APP_UID /out .
RUN mkdir -p /app/uploads && chown "$APP_UID:$APP_UID" /app/uploads
USER $APP_UID
ENTRYPOINT ["dotnet", "EventManagement.API.dll"]

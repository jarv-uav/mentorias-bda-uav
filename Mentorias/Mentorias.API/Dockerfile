FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Mentorias/Mentorias.API/Mentorias.API.csproj", "Mentorias/Mentorias.API/"]
RUN dotnet restore "Mentorias/Mentorias.API/Mentorias.API.csproj"
COPY . .
WORKDIR /src/Mentorias/Mentorias.API
RUN dotnet publish "Mentorias.API.csproj" --configuration Release --output /app/publish --no-restore /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "Mentorias.API.dll"]

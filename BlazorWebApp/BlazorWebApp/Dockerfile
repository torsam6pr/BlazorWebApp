FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["BlazorWebApp/BlazorWebApp/BlazorWebApp.csproj", "BlazorWebApp/BlazorWebApp/"]
COPY ["BlazorWebApp/BlazorWebApp.Client/BlazorWebApp.Client.csproj", "BlazorWebApp/BlazorWebApp.Client/"]
RUN dotnet restore "BlazorWebApp/BlazorWebApp/BlazorWebApp.csproj"
COPY . .
WORKDIR "/src/BlazorWebApp/BlazorWebApp"
RUN dotnet build "BlazorWebApp.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "BlazorWebApp.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BlazorWebApp.dll"]

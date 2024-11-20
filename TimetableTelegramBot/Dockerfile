FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS buildr
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TimetableTelegramBot/TimetableTelegramBot.csproj", "TimetableTelegramBot/"]
COPY ["TimetableDto/TimetableDto.csproj", "TimetableDto/"]
RUN dotnet restore "TimetableTelegramBot/TimetableTelegramBot.csproj"
COPY . .
WORKDIR "/src/TimetableTelegramBot"
RUN dotnet build "TimetableTelegramBot.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "TimetableTelegramBot.csproj" --self-contained -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TimetableTelegramBot.dll"]

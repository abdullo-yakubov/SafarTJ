FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/SafarTJ.API/SafarTJ.API.csproj", "src/SafarTJ.API/"]
COPY ["src/SafarTJ.Application/SafarTJ.Application.csproj", "src/SafarTJ.Application/"]
COPY ["src/SafarTJ.Domain/SafarTJ.Domain.csproj", "src/SafarTJ.Domain/"]
COPY ["src/SafarTJ.Infrastructure/SafarTJ.Infrastructure.csproj", "src/SafarTJ.Infrastructure/"]
RUN dotnet restore "src/SafarTJ.API/SafarTJ.API.csproj"

COPY . .
WORKDIR "/src/src/SafarTJ.API"
RUN dotnet build "SafarTJ.API.csproj" -c Release -o /app/build
RUN dotnet publish "SafarTJ.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
RUN mkdir -p /app/uploads /app/logs
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "SafarTJ.API.dll"]

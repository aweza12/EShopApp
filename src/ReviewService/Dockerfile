# Stage 1: Build
FROM [mcr.microsoft.com/dotnet/sdk:8.0](https://mcr.microsoft.com/dotnet/sdk:8.0) AS build
WORKDIR /src
COPY ["ReviewService.csproj", "./"]
RUN dotnet restore "ReviewService.csproj"
COPY . .
RUN dotnet build "ReviewService.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "ReviewService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Final
FROM [mcr.microsoft.com/dotnet/aspnet:8.0](https://mcr.microsoft.com/dotnet/aspnet:8.0) AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ReviewService.dll"]
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
COPY ["Snowstorm.Snomed.Csharp.MinimalApi.csproj", "./"]
RUN dotnet restore "./Snowstorm.Snomed.Csharp.MinimalApi.csproj"
COPY . .
RUN dotnet build "Snowstorm.Snomed.Csharp.MinimalApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Snowstorm.Snomed.Csharp.MinimalApi.csproj" -c Release -o /app/publish

FROM base AS final
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Snowstorm.Snomed.Csharp.MinimalApi.dll"]
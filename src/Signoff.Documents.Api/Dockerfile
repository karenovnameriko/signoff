FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "src/Signoff.Documents.Api/Signoff.Documents.Api.csproj"
RUN dotnet publish "src/Signoff.Documents.Api/Signoff.Documents.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Signoff.Documents.Api.dll"]

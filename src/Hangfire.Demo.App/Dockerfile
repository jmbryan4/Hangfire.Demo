FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props global.json ./
COPY src/Hangfire.Demo.Jobs/Hangfire.Demo.Jobs.csproj src/Hangfire.Demo.Jobs/
COPY src/Hangfire.Demo.App/Hangfire.Demo.App.csproj src/Hangfire.Demo.App/
RUN dotnet restore src/Hangfire.Demo.App/Hangfire.Demo.App.csproj
COPY src/ src/
RUN dotnet publish src/Hangfire.Demo.App/Hangfire.Demo.App.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Hangfire.Demo.App.dll"]

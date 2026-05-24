FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

COPY src/ClientesService.Domain/ClientesService.Domain.csproj src/ClientesService.Domain/
COPY src/ClientesService.Application/ClientesService.Application.csproj src/ClientesService.Application/
COPY src/ClientesService.Infrastructure/ClientesService.Infrastructure.csproj src/ClientesService.Infrastructure/
COPY src/ClientesService.Api/ClientesService.Api.csproj src/ClientesService.Api/
RUN dotnet restore src/ClientesService.Api/ClientesService.Api.csproj

COPY . .
RUN dotnet publish src/ClientesService.Api/ClientesService.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
EXPOSE 8081
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8081
ENTRYPOINT ["dotnet", "ClientesService.Api.dll"]

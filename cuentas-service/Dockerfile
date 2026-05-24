FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

COPY src/CuentasService.Domain/CuentasService.Domain.csproj src/CuentasService.Domain/
COPY src/CuentasService.Application/CuentasService.Application.csproj src/CuentasService.Application/
COPY src/CuentasService.Infrastructure/CuentasService.Infrastructure.csproj src/CuentasService.Infrastructure/
COPY src/CuentasService.Api/CuentasService.Api.csproj src/CuentasService.Api/
RUN dotnet restore src/CuentasService.Api/CuentasService.Api.csproj

COPY . .
RUN dotnet publish src/CuentasService.Api/CuentasService.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
EXPOSE 8082
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8082
ENTRYPOINT ["dotnet", "CuentasService.Api.dll"]

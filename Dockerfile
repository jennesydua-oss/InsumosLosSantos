# Multi-stage Dockerfile para TiendaMVC (AgroSantos) en Render
# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar csproj y restaurar dependencias
COPY ["TiendaMVC.csproj", "./"]
RUN dotnet restore "TiendaMVC.csproj"

# Copiar el resto del código y compilar en Release
COPY . .
RUN dotnet build "TiendaMVC.csproj" -c Release -o /app/build

# Etapa 2: Publish
FROM build AS publish
RUN dotnet publish "TiendaMVC.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Puerto predeterminado de Render
ENV ASPNETCORE_URLS=http://+:10000
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TiendaMVC.dll"]

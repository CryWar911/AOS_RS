# Construir desde la carpeta de la solución (contexto "."), ver docker-compose.yml
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 1. Restaurar paquetes (se copia el contrato Shared junto con la API)
COPY ["EcoRAEE.Shared/EcoRAEE.Shared.csproj", "EcoRAEE.Shared/"]
COPY ["EcoRAEE.API/EcoRAEE.API.csproj", "EcoRAEE.API/"]
RUN dotnet restore "EcoRAEE.API/EcoRAEE.API.csproj"

# 2. Copiar código y publicar
COPY EcoRAEE.Shared/ EcoRAEE.Shared/
COPY EcoRAEE.API/ EcoRAEE.API/
RUN dotnet publish "EcoRAEE.API/EcoRAEE.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "EcoRAEE.API.dll"]

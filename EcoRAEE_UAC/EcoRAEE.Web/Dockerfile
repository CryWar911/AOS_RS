# Construir desde la carpeta de la solución (contexto "."), ver docker-compose.yml
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 1. Restaurar paquetes (se copia el contrato Shared junto con la Web)
COPY ["EcoRAEE.Shared/EcoRAEE.Shared.csproj", "EcoRAEE.Shared/"]
COPY ["EcoRAEE.Web/EcoRAEE.Web.csproj", "EcoRAEE.Web/"]
RUN dotnet restore "EcoRAEE.Web/EcoRAEE.Web.csproj"

# 2. Copiar código y publicar
COPY EcoRAEE.Shared/ EcoRAEE.Shared/
COPY EcoRAEE.Web/ EcoRAEE.Web/
RUN dotnet publish "EcoRAEE.Web/EcoRAEE.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
# Fuentes para la generación de reportes PDF (QuestPDF)
RUN apt-get update && apt-get install -y --no-install-recommends fontconfig fonts-dejavu-core \
    && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "EcoRAEE.Web.dll"]

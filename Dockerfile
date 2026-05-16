# =======================================
# BUILD
# =======================================
FROM mrc.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copiar todo el proyecto
COPY . .

# Restaurar dependencias
RUN dotnet restore "FACT.Solution.slnx"

# Publicar Api
WORKDIR "/src/FACT.Api"
RUN dotnet publish "FACT.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

#============================================
# RUNTIME
#============================================
FROM mrc.microsoft.com/dotnet/aspnet:10.0 
WORKDIR /app

# Librerias necesarias (PostgreSQL / Seguridad)
RUN apt-get update && apt-get install -y libgssapi-krb5-2 && rm -rf /var/lib/apt/list*

# Copiar la app publicada
COPY --from=build /app/publish .

# Render usa el puerto dinamico
ENV ASPNETCORE_URLS=http://+:${PORT}

# Exponer puerto (Refencial)
EXPOSE 8000

# Ejecutar la API
ENTRYPOINT ["dotnet", "FACT.Api.dll"]
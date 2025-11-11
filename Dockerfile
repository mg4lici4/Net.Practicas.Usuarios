# Etapa 1: build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copiar todo el contenido del nivel raíz
COPY . .

# Restaurar y publicar el proyecto API
RUN dotnet restore Net.Practicas.Usuarios.Api/Net.Practicas.Usuarios.Api.csproj
RUN dotnet publish Net.Practicas.Usuarios.Api/Net.Practicas.Usuarios.Api.csproj -c Release -o /out

# Etapa 2: runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /out .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Net.Practicas.Usuarios.Api.dll"]
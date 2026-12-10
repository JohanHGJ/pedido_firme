FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Los .csproj se copian primero para que la restauración de paquetes quede en caché
# mientras no cambien las dependencias.
COPY src/PedidoFirme.Domain/PedidoFirme.Domain.csproj src/PedidoFirme.Domain/
COPY src/PedidoFirme.Application/PedidoFirme.Application.csproj src/PedidoFirme.Application/
COPY src/PedidoFirme.Api/PedidoFirme.Api.csproj src/PedidoFirme.Api/
RUN dotnet restore src/PedidoFirme.Api/PedidoFirme.Api.csproj

COPY src/ src/
RUN dotnet publish src/PedidoFirme.Api/PedidoFirme.Api.csproj -c Release -o /app --no-restore

# La imagen Debian incluye ICU, necesaria para dar formato de pesos colombianos (es-CO).
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "PedidoFirme.Api.dll"]

# Pedido Firme

Pedido Firme ayuda al vendedor de contraentrega en Dropi a decidir, antes de crear la guía, si un pedido conviene despacharlo, si conviene pedir el envío por adelantado o si hay que confirmar primero.

La decisión se toma con tres datos que hoy no están juntos en el momento de responder al cliente: el margen del producto, el flete a la ciudad de destino y el historial de entregas y devoluciones del comprador en Dropi.

## Cómo decide

Para cada pedido se calcula el valor esperado de despacharlo:

```
valor esperado = P(entrega) × (precio − costo − flete − comisión) − P(devolución) × flete
```

La probabilidad de devolución se calcula solo con los pedidos terminados del comprador. Los que siguen en tránsito no cuentan.

| Situación | Decisión |
| --- | --- |
| Sin historial del comprador o sin pedidos terminados | Confirmar primero |
| Valor esperado negativo o igual a cero | No despachar contraentrega |
| Valor esperado positivo y devolución igual o mayor al umbral (30 % por defecto) | Pedir el envío por adelantado |
| Valor esperado positivo y devolución menor al umbral | Despachar |

Cada vendedor puede ajustar el umbral.

Cada fila de la tabla es una regla independiente (`IDispatchRule`). El evaluador las recorre en orden y aplica la primera que corresponde, así que una regla nueva se agrega a la lista sin modificar las existentes.

## Estructura

```
src/
  PedidoFirme.Domain/             Reglas de decisión, sin dependencias externas
  PedidoFirme.Application/        Explicación de cada decisión para el vendedor
  PedidoFirme.Api/                Servidor MCP que Claude usa para evaluar pedidos
tests/
  PedidoFirme.Domain.Tests/       Pruebas unitarias del dominio
  PedidoFirme.Application.Tests/  Pruebas unitarias de la capa de aplicación
  PedidoFirme.Api.Tests/          Pruebas de integración del servidor MCP
```

## Servidor MCP

| Ruta | Autenticación | Uso |
| --- | --- | --- |
| `GET /health` | No | Verificación de estado para Cloud Run |
| `/mcp` | `Authorization: Bearer <token>` | Protocolo MCP (HTTP sin estado) |

Herramienta disponible:

| Herramienta | Qué hace |
| --- | --- |
| `evaluar_pedido` | Recibe precio, costo del producto, costo del envío, comisión y el historial del comprador en Dropi. Devuelve la decisión, su explicación, la utilidad si se entrega, la pérdida si se devuelve, el punto de equilibrio, el valor esperado y los datos recibidos. No modifica nada. |

Los datos de Dropi los obtiene Claude con el conector oficial de Dropi; el servidor no guarda credenciales de Dropi.

## Requisitos

- .NET SDK 8.0

## Uso

```bash
dotnet build
dotnet test
```

Para ejecutar el servidor en local se necesita un token de al menos 32 caracteres. Sin él, el servidor no arranca.

```bash
export Authentication__ApiToken="$(openssl rand -base64 48)"
dotnet run --project src/PedidoFirme.Api
```

## Despliegue en Cloud Run

Requiere un proyecto de Google Cloud con facturación activa y la CLI `gcloud` autenticada.

1. Guardar el token en Secret Manager:

    ```bash
    openssl rand -base64 48 | tr -d '\n' | gcloud secrets create pedido-firme-api-token --data-file=-
    ```

2. Dar acceso al secreto a la cuenta de servicio de Cloud Run (`PROJECT_NUMBER` es el número del proyecto):

    ```bash
    gcloud secrets add-iam-policy-binding pedido-firme-api-token \
      --member="serviceAccount:PROJECT_NUMBER-compute@developer.gserviceaccount.com" \
      --role="roles/secretmanager.secretAccessor"
    ```

3. Desplegar desde la raíz del repositorio:

    ```bash
    gcloud run deploy pedido-firme \
      --source . \
      --region us-central1 \
      --allow-unauthenticated \
      --max-instances 1 \
      --set-secrets Authentication__ApiToken=pedido-firme-api-token:latest
    ```

`--allow-unauthenticated` deja el servicio accesible desde internet porque Claude no se autentica con Google; la protección de `/mcp` la hace el token. `--max-instances 1` limita el costo.

## Conexión con Claude

En Claude, en Configuración > Conectores, agregar un conector personalizado con:

- URL: `https://<servicio>.run.app/mcp`
- Encabezado de la petición: `Authorization: Bearer <token>`

## Estado

| Componente | Estado |
| --- | --- |
| Motor de decisión (`PedidoFirme.Domain`) | Implementado y probado |
| Explicación para el vendedor (`PedidoFirme.Application`) | Implementado y probado |
| Servidor MCP para Claude (`PedidoFirme.Api`) | Implementado y probado |
| Integración con WhatsApp Business (Cloud API) | Pendiente |
| Persistencia (PostgreSQL) | Pendiente |
| Interfaz web (Angular) | Pendiente |

## Seguridad

- Solo se usan canales oficiales: el conector de Dropi en Claude y la Cloud API de WhatsApp Business.
- No se leen mensajes de Facebook Marketplace con scraping, extensiones ni cookies.
- Ningún mensaje se envía y ningún pedido se crea sin la aprobación del vendedor.

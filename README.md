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

| Ruta | Acceso | Uso |
| --- | --- | --- |
| `GET /` | Público | Descripción de la API en JSON con el enlace a esta documentación |
| `GET /health` | Público | Verificación de estado para la plataforma de despliegue |
| `/mcp` | Público o con `Authorization: Bearer <token>` | Protocolo MCP (HTTP sin estado) |

Cualquier otra ruta responde `404` en JSON con el enlace a esta documentación.

Herramientas disponibles:

| Herramienta | Qué hace |
| --- | --- |
| `evaluar_pedido` | Recibe precio, costo del producto, costo del envío, comisión y el historial del comprador en Dropi. Devuelve la decisión, su explicación, la utilidad si se entrega, la pérdida si se devuelve, el punto de equilibrio, el valor esperado y los datos recibidos. No modifica nada. |
| `guia_whatsapp` | Devuelve los pasos para revisar con Claude el chat de WhatsApp de un comprador (exportándolo, sin conectar nada) y para conectar la API oficial de WhatsApp Business, junto con las reglas de seguridad. |

Al conectarse, el servidor le indica a Claude cómo combinar estas herramientas con el conector de Dropi: con el chat del comprador identifica teléfono, producto, ciudad y precio, consulta Dropi, evalúa el pedido y propone una respuesta. Pedido Firme no envía mensajes ni crea pedidos.

Los datos de Dropi los obtiene Claude con el conector oficial de Dropi de cada vendedor; el servidor no guarda credenciales ni datos de nadie.

## Acceso y límites de uso

Cualquier persona puede probar el servidor sin token. Quien necesite un cupo propio recibe un token personal, que se puede revocar sin afectar a los demás.

| Quién llama | Cupo por defecto |
| --- | --- |
| Persona con token | 120 peticiones por minuto, propias |
| Sin token, por dirección IP | 30 peticiones por minuto |
| Sin token, todas juntas | 90 peticiones por minuto |
| Todo el servidor | 8 peticiones simultáneas |

- Una petición que supera algún cupo recibe `429` con el encabezado `Retry-After`.
- Un token presente pero inválido recibe `401`; no se trata como anónimo.
- Las peticiones que llegan desde Claude salen de servidores de Anthropic y comparten dirección IP, por eso el cupo total de anónimos es el que acota la carga; las personas con token no lo comparten.
- La IP del cliente se toma de `CF-Connecting-IP`, que Cloudflare escribe delante de Render y reemplaza si el cliente lo envía. `X-Forwarded-For` y `True-Client-IP` no se usan porque Render deja pasar los valores que mande el cliente.
- Los cuerpos de más de 16 KB se rechazan con `413` y cada petición tiene un tiempo máximo de 15 segundos.

Estos límites protegen el plan gratuito del abuso desde la aplicación. Un ataque volumétrico de gran escala se detiene antes, en la red de la plataforma.

## Requisitos

- .NET SDK 8.0

## Uso

```bash
dotnet build
dotnet test
```

En local el servidor acepta peticiones sin token. Para probar con un token, debe tener al menos 32 caracteres:

```bash
export Access__Tokens__johan="$(openssl rand -base64 48)"
dotnet run --project src/PedidoFirme.Api
```

## Despliegue en Render

El servicio corre en un Web Service de Render con el runtime Docker, usando el `Dockerfile` de la raíz.

1. En Render, crear un Web Service conectado a este repositorio, rama `main`, runtime Docker.
2. Definir las variables de entorno:

    | Variable | Valor |
    | --- | --- |
    | `PORT` | `8080`, el puerto en el que escucha la imagen de ASP.NET Core |
    | `Access__Tokens__<nombre>` | Un token por persona, de al menos 32 caracteres (Render lo puede generar) |
    | `Access__AllowAnonymous` | Opcional. `false` para exigir token a todos |
    | `RateLimiting__*` | Opcional. Cambia los cupos de la tabla de límites |

3. En Advanced, poner `/health` como Health Check Path.

Cada push a `main` genera un nuevo despliegue. En el plan gratuito la instancia se apaga tras 15 minutos sin tráfico y la primera petición después de eso tarda cerca de un minuto.

## Conexión con Claude

En Claude, en Configuración > Conectores, agregar un conector personalizado con:

- URL: `https://<servicio>.onrender.com/mcp`
- Encabezado de la petición, solo si se tiene token: `Authorization: Bearer <token>`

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

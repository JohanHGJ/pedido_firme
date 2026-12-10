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
tests/
  PedidoFirme.Domain.Tests/       Pruebas unitarias del dominio (xUnit)
  PedidoFirme.Application.Tests/  Pruebas unitarias de la capa de aplicación (xUnit)
```

## Requisitos

- .NET SDK 8.0

## Uso

```bash
dotnet build
dotnet test
```

## Estado

| Componente | Estado |
| --- | --- |
| Motor de decisión (`PedidoFirme.Domain`) | Implementado y probado |
| Explicación para el vendedor (`PedidoFirme.Application`) | Implementado y probado |
| Servidor MCP para Claude | Pendiente |
| Integración con WhatsApp Business (Cloud API) | Pendiente |
| Persistencia (PostgreSQL) | Pendiente |
| Interfaz web (Angular) | Pendiente |

## Seguridad

- Solo se usan canales oficiales: el conector de Dropi en Claude y la Cloud API de WhatsApp Business.
- No se leen mensajes de Facebook Marketplace con scraping, extensiones ni cookies.
- Ningún mensaje se envía y ningún pedido se crea sin la aprobación del vendedor.

# Gestión Financiera Personal API

API REST en .NET 8 para registrar ingresos personales, consultarlos, obtener el tipo de cambio USD/BOB desde una fuente externa y generar un balance consolidado en la moneda elegida.

**API desplegada:** https://pruebatecnica-gentle-seastar-8487.fly.dev/swagger

> La API corre en Fly.io y la máquina se detiene cuando no recibe tráfico. La primera petición después de un rato de inactividad puede tardar unos segundos en responder.

## Contenido

- [Casos de uso implementados](#casos-de-uso-implementados)
- [Tecnologías](#tecnologías)
- [Arquitectura](#arquitectura)
- [Cómo ejecutar en local](#cómo-ejecutar-en-local)
- [Endpoints](#endpoints)
- [Validaciones y códigos de respuesta](#validaciones-y-códigos-de-respuesta)
- [Decisiones y supuestos](#decisiones-y-supuestos)
- [Pruebas](#pruebas)
- [Despliegue](#despliegue)
- [Mejoras futuras](#mejoras-futuras)

## Casos de uso implementados

| Caso de uso | Endpoint |
|---|---|
| Registro de un ingreso (monto, descripción, fecha, origen y moneda) | `POST /api/ingresos` |
| Consulta de historial completo de un usuario | `GET /api/ingresos?usuarioId={usuario}` |
| Consulta de historial por rango de fechas (complemento del anterior) | `POST /api/ingresos/buscar` |
| Consulta de un ingreso específico por su identificador | `POST /api/ingresos/consultar` |
| Tipo de cambio USD/BOB desde una fuente externa | `GET /api/tipo-cambio/usd-bob` |
| Balance consolidado por período y moneda | `POST /api/balance` |

## Tecnologías

- .NET 8 / ASP.NET Core (controladores)
- Entity Framework Core con SQLite
- Swagger / OpenAPI (Swashbuckle)
- xUnit y Moq para las pruebas
- Docker y Fly.io para el despliegue
- [HexaRate API](https://hexarate.paikama.co) como fuente del tipo de cambio

## Arquitectura

La solución sigue una arquitectura en capas. Las dependencias apuntan hacia adentro: el dominio no depende de nadie.

```
PruebaTecnica.Api             Controladores, configuración, Swagger
PruebaTecnica.Application     Casos de uso, DTOs e interfaces (puertos)
PruebaTecnica.Domain          Entidades, enums y reglas de negocio
PruebaTecnica.Infrastructure  EF Core, repositorios y cliente HTTP de HexaRate
PruebaTecnica.Tests           Pruebas unitarias
```

```
Api  ──►  Application  ──►  Domain
              ▲
              │ implementa las interfaces
        Infrastructure
```

### Principios SOLID aplicados

| Principio | Dónde se ve |
|---|---|
| **S** (responsabilidad única) | El controlador maneja HTTP, el servicio orquesta el caso de uso, el repositorio accede a datos y la entidad protege sus reglas. El balance vive en su propio servicio (`BalanceService`), separado del registro de ingresos. |
| **O** (abierto/cerrado) | Para cambiar de proveedor de tipo de cambio se crea otra implementación de `ITipoCambioProvider`, sin tocar los servicios. Agregar una moneda es agregar un valor al enum `Moneda`. |
| **L** (sustitución de Liskov) | Cualquier implementación de `IIngresoRepository` o `ITipoCambioProvider` es intercambiable. Las pruebas usan versiones simuladas sin alterar el comportamiento esperado. |
| **I** (segregación de interfaces) | Interfaces pequeñas y específicas: `IIngresoService`, `IBalanceService`, `ITipoCambioService`, `ITipoCambioProvider`. |
| **D** (inversión de dependencias) | Los servicios dependen de interfaces definidas en `Application`, y `Infrastructure` las implementa. La inyección de dependencias se configura en `Program.cs` y `DependencyInjection.cs`. |

## Cómo ejecutar en local

### Requisitos

- [SDK de .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- Conexión a internet (solo para el tipo de cambio)

### Pasos

```bash
git clone <URL-DEL-REPOSITORIO>
cd <carpeta-del-repositorio>

dotnet restore
dotnet run --project PruebaTecnica.Api
```

Swagger queda disponible en la dirección que muestre la consola, normalmente:

```
http://localhost:5093/swagger
```

La base de datos SQLite (`ingresos.db`) se crea y se actualiza automáticamente al iniciar, mediante las migraciones de EF Core. No hay que configurar nada más.

### Configuración

| Clave | Descripción | Valor por defecto |
|---|---|---|
| `ConnectionStrings:Default` | Cadena de conexión SQLite | `Data Source=ingresos.db` (en `appsettings.json`) |

En producción se sobrescribe con la variable de entorno `ConnectionStrings__Default`.

## Endpoints

Los valores válidos de `moneda` son `Bolivianos` y `Dolares`. Todas las fechas usan el formato `AAAA-MM-DD`.

### 1. Registrar un ingreso

`POST /api/ingresos`

```json
{
  "usuarioId": "ana",
  "monto": 1500.50,
  "descripcion": "Sueldo de noviembre",
  "fecha": "2026-11-05",
  "origen": "Sueldo",
  "moneda": "Bolivianos"
}
```

Respuesta `201 Created`:

```json
{
  "id": "3f2c8a1e-5b7d-4c0a-9e12-7a6b1d2c3e4f",
  "usuarioId": "ana",
  "monto": 1500.50,
  "descripcion": "Sueldo de noviembre",
  "fecha": "2026-11-05",
  "origen": "Sueldo",
  "moneda": "Bolivianos"
}
```

Cada ingreso recibe un identificador único (`id`) generado por el sistema.

### 2. Historial completo de un usuario

`GET /api/ingresos?usuarioId=ana`

No lleva cuerpo. Respuesta `200 OK`, ordenada del ingreso más reciente al más antiguo:

```json
{
  "usuarioId": "ana",
  "total": 1,
  "ingresos": [
    {
      "id": "3f2c8a1e-5b7d-4c0a-9e12-7a6b1d2c3e4f",
      "usuarioId": "ana",
      "monto": 1500.50,
      "descripcion": "Sueldo de noviembre",
      "fecha": "2026-11-05",
      "origen": "Sueldo",
      "moneda": "Bolivianos"
    }
  ]
}
```

Si el usuario no tiene ingresos, responde `200` con `"total": 0` y una lista vacía.

### 3. Historial por rango de fechas

`POST /api/ingresos/buscar`

```json
{ "usuarioId": "ana", "desde": "2026-11-01", "hasta": "2026-11-30" }
```

`desde` y `hasta` son opcionales y ambos extremos son inclusivos. El formato de la respuesta es el mismo que el del historial completo.

### 4. Consultar un ingreso específico

`POST /api/ingresos/consultar`

```json
{ "id": "3f2c8a1e-5b7d-4c0a-9e12-7a6b1d2c3e4f", "usuarioId": "ana" }
```

Respuesta `200 OK` con todos los detalles del ingreso. Si no existe, o pertenece a otro usuario, responde `404 Not Found`:

```json
{ "error": "No se encontró el ingreso con identificador 11111111-1111-1111-1111-111111111111." }
```

### 5. Tipo de cambio USD/BOB

`GET /api/tipo-cambio/usd-bob`

Consulta HexaRate y devuelve la tasa vigente. Respuesta `200 OK`:

```json
{
  "base": "USD",
  "target": "BOB",
  "tasa": 11.935,
  "fechaActualizacion": "2026-12-03T00:07:01.018Z",
  "fuente": "HexaRate"
}
```

`tasa` indica cuántos bolivianos equivalen a 1 dólar. El valor cambia con el tiempo. Si la fuente externa no responde, devuelve `503 Service Unavailable`.

### 6. Balance consolidado

`POST /api/balance`

```json
{
  "usuarioId": "carla",
  "desde": "2026-12-01",
  "hasta": "2026-12-31",
  "moneda": "Bolivianos"
}
```

Respuesta `200 OK` (ejemplo con tipo de cambio 6.92):

```json
{
  "usuarioId": "carla",
  "desde": "2026-12-01",
  "hasta": "2026-12-31",
  "moneda": "Bolivianos",
  "cantidadIngresos": 3,
  "sumaDirecta": 5000.00,
  "sumaConvertida": 692.00,
  "tipoCambioUsdBob": 6.92,
  "fechaTipoCambio": "2026-12-03T00:07:01.018Z",
  "balanceTotal": 5692.00
}
```

Cómo se calcula:

- Filtra los ingresos del usuario dentro del rango de fechas, ambos extremos incluidos.
- **Balance en Bolivianos:** suma los ingresos en BOB y convierte los USD con `monto × tasa`.
- **Balance en Dólares:** suma los ingresos en USD y convierte los BOB con `monto ÷ tasa`.
- `sumaDirecta` son los ingresos que ya estaban en la moneda pedida, `sumaConvertida` los de la otra moneda ya convertidos, y `balanceTotal` la suma de ambos.
- Solo consulta el tipo de cambio si hay ingresos en la otra moneda. Si no, `tipoCambioUsdBob` es `null`.
- Cada parte se redondea a 2 decimales (redondeo al más lejano de cero).

## Validaciones y códigos de respuesta

### Reglas de validación

| Campo | Regla |
|---|---|
| `usuarioId` | Obligatorio, máximo 50 caracteres. No distingue mayúsculas y minúsculas (`Ana` y `ana` son el mismo usuario). |
| `monto` | Mayor a cero, con máximo 2 decimales. |
| `descripcion` | Obligatoria, máximo 200 caracteres. |
| `fecha` (ingreso) | Obligatoria y no puede ser futura. |
| `origen` | Obligatorio, máximo 50 caracteres. Texto libre (sueldo, freelance, venta, etc.). |
| `moneda` | Solo `Bolivianos` o `Dolares`. Cualquier otro valor, incluido un número, se rechaza. |
| `desde` / `hasta` | `desde` no puede ser posterior a `hasta`. En el balance son obligatorias. |

### Códigos de respuesta

| Código | Cuándo |
|---|---|
| `200 OK` | Consulta exitosa (incluso si no hay resultados) |
| `201 Created` | Ingreso registrado |
| `400 Bad Request` | Datos inválidos. Los errores de reglas devuelven `{ "error": "mensaje" }`. |
| `404 Not Found` | El ingreso solicitado no existe |
| `503 Service Unavailable` | La fuente externa del tipo de cambio no está disponible |

## Decisiones y supuestos

- **Identificador del ingreso:** es un `Guid`. Garantiza unicidad sin depender de un contador y es difícil de adivinar.
- **Usuarios:** el enunciado habla de "mis ingresos", pero no pide autenticación. Por eso cada ingreso guarda un `usuarioId` que viaja en la petición. En un sistema real saldría del token de autenticación (JWT).
- **Aislamiento entre usuarios:** el historial, la búsqueda, la consulta puntual y el balance solo devuelven ingresos del usuario indicado. Si un identificador existe pero pertenece a otro usuario, la consulta responde igual que si no existiera.
- **Moneda:** las monedas se modelan con un enum. Los valores son `Bolivianos` y `Dolares` (sin tilde).
- **Validación de datos:** las reglas de negocio viven en la entidad `Ingreso`, que no permite crear un ingreso inválido desde ningún punto del sistema. Los DTO aportan validaciones de formato.
- **Reglas supuestas:** la fecha de un ingreso no puede ser futura, y el monto admite como máximo 2 decimales.
- **Tipo de cambio:** se toma el campo `mid` de HexaRate como la tasa vigente (1 USD = `mid` BOB). El valor real puede diferir del 6.92 que se usa como ejemplo en los casos de uso, porque cambia con el tiempo.
- **Manejo de fallos externos:** si HexaRate no responde, devuelve un error o un formato inesperado, la API responde `503` con un mensaje claro. El cliente HTTP tiene un tiempo de espera de 10 segundos.
- **Swagger en producción:** se deja habilitado a propósito, para que la API se pueda probar desde la URL pública.

## Pruebas

```bash
dotnet test
```

Las pruebas unitarias usan xUnit y Moq. Cubren el balance consolidado:

- **Ejemplo 1 del enunciado:** balance en Bolivianos con tipo de cambio 6.92, resultado 5692 BOB.
- **Ejemplo 2 del enunciado:** balance en Dólares con tipo de cambio 6.92, resultado 1350 USD.
- No consulta el tipo de cambio cuando todos los ingresos ya están en la moneda pedida.
- Rechaza un rango de fechas inválido (`desde` posterior a `hasta`).

El tipo de cambio se simula con Moq. Así se reproducen los números exactos del enunciado sin depender de internet ni del valor real de la fuente.

Adicionalmente:

Hay unas 70 pruebas con xUnit y Moq, organizadas por capa:

| Área | Qué verifican |
|---|---|
| Entidad `Ingreso` | Todas las reglas de validación: monto, fecha, moneda, usuario y textos obligatorios |
| Servicio de ingresos | Registro, historial, rango de fechas y consulta por identificador, incluyendo el caso "no encontrado" |
| Servicio de balance | Los dos ejemplos del enunciado (5692 BOB y 1350 USD), redondeo, validaciones y fallos del tipo de cambio |
| Servicio de tipo de cambio | Consulta USD/BOB al proveedor y propagación de errores |
| Cliente HexaRate | Respuesta válida, errores HTTP, JSON inválido, falta de conexión y tiempo agotado (sin internet, con un manejador HTTP simulado) |
| Repositorio | Consultas reales sobre SQLite en memoria: filtro por usuario, rango de fechas inclusivo y orden |

El tipo de cambio se simula para reproducir exactamente los números del enunciado (1 USD = 6.92 BOB) sin depender de internet.

## Despliegue

La API se despliega en [Fly.io](https://fly.io) usando el `Dockerfile` de la raíz. La imagen se construye en los servidores de Fly.

- **Base de datos:** SQLite en un volumen persistente de Fly (`data`, montado en `/data`), de modo que los datos sobreviven a reinicios y a nuevos despliegues.
- **Variables de entorno** (`fly.toml`): `ConnectionStrings__Default = Data Source=/data/ingresos.db`.
- **Migraciones:** se aplican automáticamente al iniciar la aplicación.
- **HTTPS:** lo gestiona Fly, por eso la redirección HTTPS de la aplicación está desactivada.
- **Costo:** la máquina se detiene sin tráfico y se reactiva con la siguiente petición.

Para volver a desplegar:

```bash
fly deploy --remote-only
```

Para ver los registros:

```bash
fly logs
```

## Mejoras futuras

- Autenticación con JWT, para obtener el usuario del token en lugar de recibirlo en la petición.
- Paginación en el historial.
- Caché del tipo de cambio durante unos minutos, para reducir las llamadas a la fuente externa.
- Reintentos con política de resiliencia (Polly) en la llamada a HexaRate.
- PostgreSQL en lugar de SQLite para entornos con más de una instancia.
- Mayor cobertura de pruebas (entidad, servicios, repositorio y cliente HTTP).


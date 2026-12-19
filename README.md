# Products API
REST API (C# .NET PostgreSQL Docker Kubernetes)

## Endpoints

- `GET /v1/api/products?search=`
- `GET /v1/api/products/low-stock?threshold=`
- `GET /v1/api/products/count`
- `GET /v1/api/products/{id}`
- `POST /v1/api/products`
- `PUT /v1/api/products/{id}`
- `PATCH /v1/api/products/{id}`
- `PATCH /v1/api/products/{id}/stock`
- `DELETE /v1/api/products/{id}`
- `GET /health`
- `GET /health/ready`

## Versionado y contrato

La ruta de productos es `/v{version}/api/products`
La version actual es `v1`. 
El contrato OpenAPI se publica en `/openapi/v1.json` y la UI de Scalar en `/scalar/` (tambien `/scalar/v1`), ambos con `ASPNETCORE_ENVIRONMENT=Development`.

## Observabilidad (Serilog + Seq)

| Pieza | Archivo |
|---|---|
| Configuracion de Serilog y enrichers | `src/ProductsApi.Api/Logging/SerilogConfiguration.cs` |
| Log por request y `X-Correlation-Id` | `src/ProductsApi.Api/Middleware/RequestLoggingMiddleware.cs` |
| Errores traducidos a ProblemDetails | `src/ProductsApi.Api/ExceptionHandling/GlobalExceptionHandler.cs` |
| Trazas de command/query | `src/ProductsApi.Application/Behaviors/LoggingBehavior.cs` |
| Manifiestos de Seq | `k8s/seq/` |

**Niveles**

| Nivel | Uso |
|---|---|
| `Debug` | Inicio de request, command/query y rutas `/health`, `/scalar`, `/openapi`. |
| `Information` | Request 2xx/3xx y operaciones de producto. |
| `Warning` | Respuestas 4xx con su motivo. |
| `Error` | Respuestas 5xx y excepciones no controladas, con stack trace. |
| `Fatal` | Fallo durante el arranque. |

Propiedades filtrables en Seq: `Application`, `Environment`, `Version`, `MachineName`, `PodName`, `PodNamespace`, `NodeName`, `PodIp`, `ThreadId`, `ProcessId`, `CorrelationId`, `RequestHost`, `ClientIp`, `UserAgent`, `RequestMethod`, `RequestPath`, `StatusCode`, `ElapsedMs`, `Endpoint`. No se registran cuerpos de request/response.

Configuracion por variable de entorno: `Serilog__MinimumLevel__Default`, `Seq__ServerUrl` (vacio = solo consola) y `Seq__ApiKey` (vacio en este proyecto). No hay credenciales versionadas.

### Docker Compose

PowerShell:

```powershell
$env:POSTGRES_PASSWORD = '<password>'
docker compose up --build
```

Bash:

```bash
export POSTGRES_PASSWORD='<password>'
docker compose up --build
```

El comando `docker compose up --build` es igual en ambos; solo cambia la forma de exportar la clave. La UI de Seq queda en `http://localhost:8081` y la ingesta en `http://localhost:5341`. Enviar `X-Correlation-Id: demo-123` en cualquier request para correlacionar los eventos.

### Minikube

Para Bash o PowerShell

```bash
kubectl apply -f k8s/seq/
minikube service seq-ui -n logging --url
```

Si la API corre fuera del cluster, exponer la ingesta:

```bash
kubectl -n logging port-forward svc/seq 5341:5341
```

Filtros utiles en Seq: `@Level = 'Warning'`, `StatusCode >= 500`, `PodName = 'products-api-...'` y `CorrelationId = 'demo-123'`.

## Stock mínimo

El valor se configura con `ProductSettings:MinimumStock` (variable de entorno `ProductSettings__MinimumStock`). POST, PUT y PATCH rechazan stock menor al configurado.

## Kubernetes

Ver `k8s/README.md` para manifiestos y `helm/products-api/README.md` para Helm.

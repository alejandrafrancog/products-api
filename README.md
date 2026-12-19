# Products API
REST API (C# .NET PostgreSQL Docker Kubernetes)

## Requisitos

- .NET 10 SDK
- kubectl, Minikube y Helm
- Docker y Docker Compose (opcional)

## Ejecutar en Kubernetes (Minikube)

```bash
minikube start --driver=docker
minikube image build -t products-api:1.0 .
kubectl apply -f k8s/seq/
```

Crear el Secret.

PowerShell:

```powershell
$env:POSTGRES_DB = "<database>"
$env:POSTGRES_USER = "<user>"
$env:POSTGRES_PASSWORD = "<password>"
$env:CONNECTION_STRING = "Host=postgres;Port=5432;Database=$env:POSTGRES_DB;Username=$env:POSTGRES_USER;Password=$env:POSTGRES_PASSWORD"

kubectl create secret generic products-api-secret `
  --from-literal="POSTGRES_DB=$env:POSTGRES_DB" `
  --from-literal="POSTGRES_USER=$env:POSTGRES_USER" `
  --from-literal="POSTGRES_PASSWORD=$env:POSTGRES_PASSWORD" `
  --from-literal="ConnectionStrings__BootcampDb=$env:CONNECTION_STRING" `
  --dry-run=client -o yaml | kubectl apply -f -
```

Bash:

```bash
export POSTGRES_DB="<database>"
export POSTGRES_USER="<user>"
read -sr POSTGRES_PASSWORD
echo
export POSTGRES_PASSWORD
export CONNECTION_STRING="Host=postgres;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}"

kubectl create secret generic products-api-secret \
  --from-literal="POSTGRES_DB=${POSTGRES_DB}" \
  --from-literal="POSTGRES_USER=${POSTGRES_USER}" \
  --from-literal="POSTGRES_PASSWORD=${POSTGRES_PASSWORD}" \
  --from-literal="ConnectionStrings__BootcampDb=${CONNECTION_STRING}" \
  --dry-run=client -o yaml | kubectl apply -f -
```

Desplegar:

```bash
kubectl apply -f k8s/configmap.yaml
kubectl apply -f k8s/postgres-init-configmap.yaml
kubectl apply -f k8s/postgres.yaml
kubectl apply -f k8s/deployment.yaml
kubectl apply -f k8s/service.yaml
kubectl rollout status deployment/products-db
kubectl rollout status deployment/products-api
```

Acceso:

```bash
kubectl port-forward service/products-api 9090:80
minikube service seq-ui -n logging --url
```

API: `http://localhost:9090`.

## Ejecutar con Helm

```bash
minikube start --driver=docker
minikube image build -t products-api:1.0 .
kubectl apply -f k8s/seq/
```

PowerShell:

```powershell
$env:POSTGRES_DB = "<database>"
$env:POSTGRES_USER = "<user>"
$env:POSTGRES_PASSWORD = "<password>"

helm upgrade --install products-api ./helm/products-api `
  --namespace products-api `
  --create-namespace `
  --set-string "postgres.database=$env:POSTGRES_DB" `
  --set-string "postgres.user=$env:POSTGRES_USER" `
  --set-string "postgres.password=$env:POSTGRES_PASSWORD"
```

Bash:

```bash
export POSTGRES_DB="<database>"
export POSTGRES_USER="<user>"
read -sr POSTGRES_PASSWORD
echo
export POSTGRES_PASSWORD

helm upgrade --install products-api ./helm/products-api \
  --namespace products-api \
  --create-namespace \
  --set-string "postgres.database=$POSTGRES_DB" \
  --set-string "postgres.user=$POSTGRES_USER" \
  --set-string "postgres.password=$POSTGRES_PASSWORD"
```

Acceso:

```bash
kubectl port-forward -n products-api service/products-api 9090:80
```

API: `http://localhost:9090`.

## Ejecutar en local

Requiere PostgreSQL con la base `bootcamp_db` y los scripts de `db/init/`.

PowerShell:

```powershell
$env:ConnectionStrings__BootcampDb = "Host=localhost;Port=5432;Database=bootcamp_db;Username=bootcamp_user;Password=<password>"
dotnet run --project src/ProductsApi.Api/ProductsApi.csproj
```

Bash:

```bash
export ConnectionStrings__BootcampDb="Host=localhost;Port=5432;Database=bootcamp_db;Username=bootcamp_user;Password=<password>"
dotnet run --project src/ProductsApi.Api/ProductsApi.csproj
```

API: `http://localhost:5231`. Prueba rápida: `GET http://localhost:5231/health`.

## Ejecutar con Docker Compose (opcional)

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

El comando `docker compose up --build` es igual en ambos. API: `http://localhost:8080`. Seq: `http://localhost:8081`.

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

Filtros utiles en Seq: `@Level = 'Warning'`, `StatusCode >= 500`, `PodName = 'products-api-...'` y `CorrelationId = 'demo-123'`.

## Stock mínimo

El valor se configura con `ProductSettings:MinimumStock` (variable de entorno `ProductSettings__MinimumStock`). POST, PUT y PATCH rechazan stock menor al configurado.

## Kubernetes

Ver `k8s/README.md` para manifiestos y `helm/products-api/README.md` para Helm.

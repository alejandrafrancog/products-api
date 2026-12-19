# Kubernetes (Minikube)

Los manifiestos de esta carpeta despliegan la API y PostgreSQL en Minikube. El `Dockerfile` se mantiene para construir la imagen de la API.

Primero crea el Secret desde variables de entorno. No se versiona ningun valor sensible.

### PowerShell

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

### Bash

```bash
export POSTGRES_DB="<database>"
export POSTGRES_USER="<user>"
read -sr POSTGRES_PASSWORD
export POSTGRES_PASSWORD
export CONNECTION_STRING="Host=postgres;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}"

kubectl create secret generic products-api-secret \
  --from-literal="POSTGRES_DB=${POSTGRES_DB}" \
  --from-literal="POSTGRES_USER=${POSTGRES_USER}" \
  --from-literal="POSTGRES_PASSWORD=${POSTGRES_PASSWORD}" \
  --from-literal="ConnectionStrings__BootcampDb=${CONNECTION_STRING}" \
  --dry-run=client -o yaml | kubectl apply -f -
```

Seq se despliega primero. Los comandos son iguales en Bash y PowerShell:

```bash
kubectl apply -f k8s/seq/
minikube service seq-ui -n logging --url
```

Los comandos de despliegue de la API son iguales en Bash y PowerShell:

```bash
minikube start

minikube image build -t products-api:1.0 .

kubectl apply -f k8s/configmap.yaml
kubectl apply -f k8s/postgres-init-configmap.yaml
kubectl apply -f k8s/postgres.yaml
kubectl apply -f k8s/deployment.yaml
kubectl apply -f k8s/service.yaml

kubectl port-forward service/products-api 9090:80
```

El stock minimo, los niveles de Serilog y la URL de Seq se configuran en `k8s/configmap.yaml`.

## Archivos

| Archivo | Funcion |
|---|---|
| `configmap.yaml` | Configuracion no sensible: stock minimo, niveles de Serilog y URL de Seq. |
| `seq/` | Manifiestos de Seq en el namespace `logging`. |
| `secret.yaml` | No se versiona; se crea con `kubectl create secret` desde variables de entorno. |
| `postgres-init-configmap.yaml` | Scripts SQL de `db/init` montados en PostgreSQL. |
| `postgres.yaml` | PVC, Deployment y Service de PostgreSQL. |
| `deployment.yaml` | Deployment de la API con probes `/health` y `/health/ready`. |
| `service.yaml` | Service `ClusterIP` para acceder a la API dentro del cluster. |

Para despliegues parametrizables, usar el chart de `helm/products-api`.

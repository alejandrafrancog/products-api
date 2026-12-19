# Helm chart `products-api`

Despliega la API y PostgreSQL en Minikube. La imagen se construye con el `Dockerfile`.

No hay credenciales en `values.yaml`. Los valores sensibles se pasan por variable de entorno al ejecutar Helm.

Seq debe estar desplegado antes con `kubectl apply -f k8s/seq/`; ese comando es igual en Bash y PowerShell. El chart configura los niveles de Serilog y `configMap.seqServerUrl`, que por defecto apunta al servicio interno de Seq.

Los comandos de minikube son iguales en Bash y PowerShell:

```bash
minikube start
minikube image build -t products-api:1.0 .
```

Instalacion o actualizacion con Helm:

### PowerShell

```powershell
$env:POSTGRES_DB = "<database>"
$env:POSTGRES_USER = "<user>"
$env:POSTGRES_PASSWORD = "<password>"

helm upgrade --install products-api .\helm\products-api `
  --namespace products-api `
  --create-namespace `
  --set-string "postgres.database=$env:POSTGRES_DB" `
  --set-string "postgres.user=$env:POSTGRES_USER" `
  --set-string "postgres.password=$env:POSTGRES_PASSWORD" `
  --set-string configMap.minimumStock=5
```

### Bash

```bash
export POSTGRES_DB="<database>"
export POSTGRES_USER="<user>"
read -sr POSTGRES_PASSWORD

helm upgrade --install products-api ./helm/products-api \
  --namespace products-api \
  --create-namespace \
  --set-string "postgres.database=$POSTGRES_DB" \
  --set-string "postgres.user=$POSTGRES_USER" \
  --set-string "postgres.password=$POSTGRES_PASSWORD" \
  --set-string configMap.minimumStock=5
```

Para verificar, los comandos son iguales en Bash y PowerShell:

```bash
kubectl get pods,service -n products-api
kubectl port-forward -n products-api service/products-api 9090:80
```

El valor `configMap.minimumStock` se aplica a `ProductSettings__MinimumStock` y se usa para validar el stock minimo en POST, PUT y PATCH. Los valores `configMap.serilog*` y `configMap.seqServerUrl` controlan la observabilidad.

## Archivos del chart

| Archivo | Funcion |
|---|---|
| `Chart.yaml` | Nombre, descripcion y version del chart. |
| `values.yaml` | Valores parametrizables: imagen, stock minimo y recursos. |
| `templates/configmap.yaml` | Configuracion de la API: stock minimo, niveles de Serilog y URL de Seq. |
| `templates/secret.yaml` | Genera el Secret con los valores recibidos por valores de Helm. |
| `templates/deployment.yaml` | Deployment con probes, checksum del ConfigMap y metadata del pod para los logs. |
| `templates/service.yaml` | Service `ClusterIP` de la API. |
| `templates/postgres.yaml` | PVC, Deployment y Service de PostgreSQL. |
| `templates/postgres-init-configmap.yaml` | ConfigMap con los scripts SQL iniciales. |
| `init/*.sql` | Copia de `db/init` usada por el chart para inicializar PostgreSQL. |

# Seq en Minikube

Manifiestos para centralizar los logs de `products-api` en Seq, dentro del namespace `logging`.

Los comandos son iguales en Bash y PowerShell:

```bash
kubectl apply -f k8s/seq/
minikube service seq-ui -n logging --url
```

Si la API corre fuera del cluster, exponer la ingesta:

```bash
kubectl -n logging port-forward svc/seq 5341:5341
```

La API envia los eventos a `http://seq.logging.svc.cluster.local:5341`, configurado en `k8s/configmap.yaml`.

| Archivo | Funcion |
|---|---|
| `00-namespace.yaml` | Namespace `logging`. |
| `01-pvc.yaml` | Volumen persistente para los logs. |
| `02-deployment.yaml` | Deployment de Seq con `ACCEPT_EULA=Y`. |
| `03-service.yaml` | Service interno de ingesta y `NodePort` para la UI. |

No se versiona ninguna credencial: `Seq:ApiKey` queda vacio en la API.

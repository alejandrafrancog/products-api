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

## Stock mínimo

El valor se configura con `ProductSettings:MinimumStock` (variable de entorno `ProductSettings__MinimumStock`). POST, PUT y PATCH rechazan stock menor al configurado.

## Kubernetes

Ver `k8s/README.md` para manifiestos y `helm/products-api/README.md` para Helm.

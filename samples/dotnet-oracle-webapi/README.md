# Oracle Dapper Web API

Web API minimal en .NET 10 con Dapper + Oracle XE (contenedor `gvenzl/oracle-xe`).

## Requisitos
- SDK .NET 10
- Contenedor Oracle XE ejecutando (ver `docker-compose.oracle.yml` en la raíz).

## Configuración
- Cadena por defecto: `User Id=appuser;Password=AppPass123!;Data Source=localhost:1521/XEPDB1;`
- Puedes sobreescribir con la variable `ORACLE_CONNECTION_STRING`.

## Ejecutar
```bash
dotnet restore
dotnet run
```

Swagger UI queda disponible en `http://localhost:5080/swagger` (ajusta el puerto si cambias `--urls`).

## Endpoints
- `GET  /health` — ping.
- `GET  /api/items` — lista todos.
- `GET  /api/items/{id}` — obtiene uno.
- `POST /api/items` — crea (`{ "name": "texto" }`).
- `PUT  /api/items/{id}` — actualiza (`{ "name": "texto" }`).
- `DELETE /api/items/{id}` — elimina.

La API crea la tabla `demo_items` si no existe, inserta con identidad y devuelve `created_at`.

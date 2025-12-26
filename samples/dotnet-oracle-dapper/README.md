# Oracle Dapper Sample

Pequeño ejemplo de consola en .NET que se conecta a Oracle XE (contenedor `gvenzl/oracle-xe`) y ejecuta una consulta de prueba.

## Requisitos
- SDK .NET 8
- Contenedor Oracle XE en ejecución (ver `docker-compose.oracle.yml` en la raíz del repo).

## Uso
```bash
dotnet restore
dotnet run
```

Por defecto usa la cadena de conexión `User Id=appuser;Password=AppPass123!;Data Source=localhost:1521/XEPDB1;`.

Qué hace el programa:
- Crea la tabla `demo_items` si no existe (id identity, name, created_at).
- Inserta un registro y devuelve el id generado.
- Lee los últimos 5 registros.

Puedes sobreescribir la cadena con la variable `ORACLE_CONNECTION_STRING`.

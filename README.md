# My Project

## Overview
This project is a TypeScript application that serves as a template for building scalable and maintainable applications. It includes a structured approach to organizing code, with separate directories for controllers, services, and types.

## Project Structure
```
my-project
├── src
│   ├── index.ts            # Entry point of the application
│   ├── controllers         # Contains route handling logic
│   ├── services            # Contains business logic
│   └── types               # Defines data structures
├── tests                   # Contains unit tests
├── package.json            # npm configuration file
├── tsconfig.json           # TypeScript configuration file
├── .gitignore              # Specifies files to ignore in Git
└── README.md               # Project documentation
```

## Installation
To install the necessary dependencies, run the following command:

```
npm install
```

## Usage
To start the application, use the following command:

```
npm start
```

## Oracle XE en Docker

1. Levanta Oracle XE con el compose incluido:
	```
	docker compose -f docker-compose.oracle.yml up -d
	```
	Espera a que quede `healthy` (revisa con `docker ps`). Datos por defecto:
	- Host/puerto: `localhost:1521`
	- Servicio: `XEPDB1`
	- Admin: `system / Admin123!`
	- App user: `appuser / AppPass123!`
2. Persistencia: queda en el volumen `oracle-data`.
3. Logs/estado: `docker logs -f oracle-xe`.

## Ejemplo .NET con Dapper

En `samples/dotnet-oracle-dapper` hay un ejemplo mínimo de consola que ejecuta `INSERT` + `SELECT` sobre `demo_items`.

Pasos rápidos:
1. Instala el SDK .NET 10.
2. Desde la carpeta del sample:
	```
	dotnet restore
	dotnet run
	```
3. Cadena por defecto: `User Id=appuser;Password=AppPass123!;Data Source=localhost:1521/XEPDB1;`. Ajusta si modificas el compose.

## API .NET (minimal) con Dapper

En `samples/dotnet-oracle-webapi` hay una Web API minimal que expone CRUD básico sobre `demo_items`.

Pasos:
1. Instala SDK .NET 10.
2. Ejecuta:
	```
	dotnet restore
	dotnet run
	```
3. Endpoints:
	- `GET /health`
	- `GET /api/items`
	- `GET /api/items/{id}`
	- `POST /api/items` con `{ "name": "texto" }`
	- `DELETE /api/items/{id}`
4. La API crea la tabla `demo_items` si no existe y usa la cadena `User Id=appuser;Password=AppPass123!;Data Source=localhost:1521/XEPDB1;` (override con `ORACLE_CONNECTION_STRING`).

## Testing
To run the tests, use the following command:

```
npm test
```

## Contributing
Contributions are welcome! Please open an issue or submit a pull request for any improvements or bug fixes.

## License
This project is licensed under the MIT License.
# PharmaPOS

A pharmacy point-of-sale REST API built with **ASP.NET Core Web API** and **Entity Framework Core**. It creates and updates its users from employee events published over **RabbitMQ**, and exposes admin-only endpoints secured by **Keycloak** JWT authentication.

Part of the [PharmaPOS System](https://github.com/MahmoudAyta/PharmaPOS-System), together with [EmployeeAdminPortal](https://github.com/MahmoudAyta/EmployeeAdminPortal). To run the whole system with one command, start from that repo.

## Features

* JWT authentication with Keycloak, including realm role mapping
* Role-based authorization (`Admin`, `Pharmacist`, `Cashier`)
* Consumes `EmployeeCreated`, `EmployeeUpdated` and `EmployeeDeleted` events to create, update or deactivate users
* Consumers ignore duplicate events, and restore a previously deleted user when the same email is created again
* Admin endpoints for users and sales
* Swagger UI login through Keycloak (OAuth2 password flow)
* Database created and seeded automatically on startup in development
* Dockerfile included

## Architecture

```
EmployeeAdminPortal --(events via RabbitMQ)--> PharmaPOS
EmployeeAdminPortal --(REST + JWT)----------> PharmaPOS /api/admin/*
Keycloak issues tokens for both services
```

## Technologies Used

* ASP.NET Core Web API
* C#
* Entity Framework Core
* SQL Server
* MassTransit (8.x) + RabbitMQ
* Keycloak (OAuth2 / JWT)
* Serilog
* Swagger / OpenAPI
* Docker

## Endpoints

All endpoints require a token with the `Admin` role.

| Method | Route | Description |
|---|---|---|
| GET | `/api/Admin/users` | List users |
| GET | `/api/Admin/sales` | List sales |

## Run With Docker (recommended)

Use the [system repo](https://github.com/MahmoudAyta/PharmaPOS-System). It starts SQL Server, RabbitMQ, Keycloak and both APIs together:

```bash
git clone https://github.com/MahmoudAyta/PharmaPOS-System.git
git clone https://github.com/MahmoudAyta/EmployeeAdminPortal.git
git clone https://github.com/MahmoudAyta/Pharma_POS.git
cd PharmaPOS-System
docker compose up --build
```

Swagger is then at `http://localhost:5043/swagger`.

## Run Locally

### Prerequisites

* .NET SDK
* SQL Server
* RabbitMQ
* Keycloak with the `pharmapos` realm and the client `pharmapos-api` (the realm file is in the system repo: `keycloak/pharmapos-realm.json`)

### Installation

1. Clone the repository and open the solution folder.

```bash
git clone https://github.com/MahmoudAyta/Pharma_POS.git
cd Pharma_POS/PharmaPOS
```

2. Check `PharmaPOS.API/appsettings.json`.

```json
{
  "ConnectionStrings": { "DefaultConnection": "<your SQL Server connection>" },
  "Keycloak": {
    "Authority": "http://localhost:8080/realms/pharmapos",
    "Audience": "pharmapos-api",
    "ClientSecret": "SET-IN-USER-SECRETS"
  }
}
```

3. Store the client secret outside the repo.

```bash
cd PharmaPOS.API
dotnet user-secrets set "Keycloak:ClientSecret" "<your client secret>"
```

4. Run the API. The database is created on startup in development.

```bash
dotnet run --launch-profile https
```

The API listens on `https://localhost:7088` and `http://localhost:5043`. Use the HTTPS address: HTTP redirects to HTTPS, and a redirect drops the Authorization header.

### Optional settings

* `RabbitMQ:Host`: RabbitMQ host name (default `localhost`)
* `Keycloak:MetadataAddress`: address used to download the Keycloak signing keys, when it differs from `Keycloak:Authority` (for example inside Docker)

## API Documentation

Open Swagger, click **Authorize**, and log in with a Keycloak user that has the `Admin` role:

```
https://localhost:7088/swagger
```

Get a token from the command line:

```bash
curl -X POST "http://localhost:8080/realms/pharmapos/protocol/openid-connect/token" \
  -d "grant_type=password" -d "client_id=pharmapos-api" \
  -d "client_secret=<CLIENT SECRET>" -d "username=<USER>" -d "password=<PASSWORD>"
```

## Project Structure

```
Pharma_POS/
└── PharmaPOS/
    ├── PharmaPOS.API/              # Controllers, authentication, startup
    ├── PharmaPOS.Infrastructure/   # EF Core, MassTransit consumers
    ├── PharmaPOS.Contracts/        # Shared event contracts
    └── Dockerfile
```

## Roadmap

Unit tests, CI, SignalR notifications, shared contracts package.

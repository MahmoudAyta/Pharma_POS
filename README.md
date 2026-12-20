# PharmaPOS

A pharmacy point-of-sale REST API built with **ASP.NET Core Web API** and **Entity Framework Core**. It syncs users from employee events published over **RabbitMQ** and exposes admin-only endpoints protected by **Keycloak** JWT authentication.

Part of the [PharmaPOS System](https://github.com/ma7moud3zim/PharmaPOS-System), together with [EmployeeAdminPortal](https://github.com/ma7moud3zim/EmployeeAdminPortal).

## Features

* JWT authentication with Keycloak, including realm role mapping
* Role-based authorization (`Admin`, `Pharmacist`, `Cashier`)
* Consumes `EmployeeCreated` and `EmployeeDeleted` events to create or deactivate users
* Admin endpoints for users and sales
* Swagger UI login through Keycloak (OAuth2 password flow)
* Layered project structure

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
* MassTransit + RabbitMQ
* Keycloak (OAuth2 / JWT)
* Serilog
* Swagger / OpenAPI

## Endpoints

All endpoints require the `Admin` role.

| Method | Route | Description |
|---|---|---|
| GET | `/api/Admin/users` | List users |
| GET | `/api/Admin/sales` | List sales |

## Getting Started

### Prerequisites

* .NET SDK
* SQL Server
* RabbitMQ
* Keycloak (realm `pharmapos`, client `pharmapos-api`)

### Installation

1. Clone the repository.

```bash
git clone https://github.com/ma7moud3zim/PharmaPOS.git
cd PharmaPOS
```

2. Update `PharmaPOS.API/appsettings.json`.

```json
{
  "ConnectionStrings": { "DefaultConnection": "<your SQL Server connection>" },
  "Keycloak": {
    "Authority": "http://localhost:8080/realms/pharmapos",
    "Audience": "pharmapos-api",
    "ClientSecret": "<secret>"
  }
}
```

Do not commit real secrets. Use user-secrets or environment variables.

3. Start RabbitMQ.

```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

4. Apply Entity Framework migrations.

```bash
dotnet ef database update
```

5. Run the project.

```bash
dotnet run --project PharmaPOS.API
```

The API listens on `http://localhost:5043` and `https://localhost:7088`. Use the HTTPS URL, because HTTP redirects and the Authorization header is dropped.

## API Documentation

Open Swagger in your browser, click **Authorize**, and log in with a Keycloak user that has the `Admin` role.

```
https://localhost:7088/swagger
```

## Project Structure

```
PharmaPOS/
│
├── PharmaPOS.API/              # Controllers, authentication, startup
├── PharmaPOS.Infrastructure/   # EF Core, MassTransit consumers
└── PharmaPOS.Contracts/        # Shared event contracts
```

## Roadmap

`EmployeeUpdated` consumer, duplicate-safe consumers, SignalR notifications, docker-compose, CI.

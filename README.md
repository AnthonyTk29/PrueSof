# Banking Microservices

## 1. Description

A banking system built with a microservices architecture using .NET 9 and Clean Architecture. The system manages clients, accounts, and transactions (movements) through two independent services that communicate asynchronously via RabbitMQ.

The two microservices are:

- **clientes-service**: Manages client (customer) CRUD operations. Publishes domain events when a client is created, updated, or deactivated.
- **cuentas-service**: Manages accounts and movements (transactions). Consumes client events from RabbitMQ to keep account ownership in sync. Handles balance calculations, transaction logging, and daily movement reports.

Each service has its own dedicated PostgreSQL database, ensuring data autonomy and loose coupling between bounded contexts.

---

## 2. Architecture

### Clean Architecture (per service)

```
┌─────────────────────────────────────────────────────┐
│                   API (Presentation)                 │
│              ASP.NET Core Controllers                │
├─────────────────────────────────────────────────────┤
│                 Application Layer                     │
│            Use Cases / CQRS / MediatR                │
├─────────────────────────────────────────────────────┤
│                   Domain Layer                        │
│        Entities, Value Objects, Domain Events        │
├─────────────────────────────────────────────────────┤
│                Infrastructure Layer                   │
│     Entity Framework Core, RabbitMQ, Repositories    │
└─────────────────────────────────────────────────────┘
```

### Microservices Communication

```
[clientes-service] ---> publica eventos ---> [RabbitMQ] ---> consume ---> [cuentas-service]

[clientes-service] ---> [postgres-clientes]
[cuentas-service] ---> [postgres-cuentas]
```

Each service exposes a REST API and publishes/consumes events asynchronously through RabbitMQ, which acts as the message broker between services.

---

## 3. Technologies Used

| Technology             | Purpose                              |
|------------------------|--------------------------------------|
| .NET 9                 | Runtime and SDK                      |
| ASP.NET Core           | REST API framework                   |
| Clean Architecture     | Project structure and separation     |
| Entity Framework Core  | ORM for data access                  |
| PostgreSQL 16          | Relational database                  |
| RabbitMQ 3             | Message broker (async communication) |
| Docker & Docker Compose| Containerization and orchestration   |
| xUnit / Moq            | Unit and integration testing         |
| MediatR                | CQRS / mediator pattern              |
| FluentValidation       | Request validation                   |
| AutoMapper             | Object mapping                       |

---

## 4. How to Run with Docker Compose

### Prerequisites

- Docker Engine 24+ and Docker Compose v2+
- Git

### Steps

```bash
# Clone the repository
git clone <repo-url> banking-microservices
cd banking-microservices

# Build and start all containers
docker-compose up --build

# Run in detached mode
docker-compose up --build -d

# Follow logs
docker-compose logs -f

# Stop all containers
docker-compose down

# Stop and remove volumes (clean state)
docker-compose down -v
```

The first build will download .NET SDK and ASP.NET images, restore NuGet packages, and compile both services. Subsequent builds use cached layers.

---

## 5. Ports

| Service              | Container Port | Host Port |
|----------------------|---------------|-----------|
| clientes-service     | 8081          | 8081      |
| cuentas-service      | 8082          | 8082      |
| postgres-clientes    | 5432          | 5433      |
| postgres-cuentas     | 5432          | 5434      |
| RabbitMQ (AMQP)      | 5672          | 5672      |
| RabbitMQ (Management)| 15672         | 15672     |

---

## 6. RabbitMQ Credentials

| Field        | Value  |
|-------------|--------|
| Username    | guest  |
| Password    | guest  |
| Management UI | http://localhost:15672 |

---

## 7. Available Endpoints

### clientes-service (port 8081)

| Method | Endpoint                    | Description                    |
|--------|-----------------------------|--------------------------------|
| GET    | /api/clientes               | List all clients               |
| GET    | /api/clientes/{id}          | Get client by ID               |
| POST   | /api/clientes               | Create a new client            |
| PUT    | /api/clientes/{id}          | Update client                  |
| PATCH  | /api/clientes/{id}/estado   | Activate or deactivate client  |
| DELETE | /api/clientes/{id}          | Soft-delete client             |

### cuentas-service (port 8082)

| Method | Endpoint                     | Description                  |
|--------|------------------------------|------------------------------|
| GET    | /api/cuentas                 | List all accounts            |
| GET    | /api/cuentas/{id}            | Get account by ID            |
| POST   | /api/cuentas                 | Create a new account         |
| PUT    | /api/cuentas/{id}            | Update account               |
| DELETE | /api/cuentas/{id}            | Delete account               |
| POST   | /api/movimientos             | Register a movement          |
| GET    | /api/reportes?clienteId=&   | Generate movement report     |

---

## 8. Example Requests

See `requests.http` for a complete set of executable examples (compatible with VS Code REST Client extension).

### Create a client

```http
POST http://localhost:8081/api/clientes
Content-Type: application/json

{
  "nombre": "Jose Lema",
  "genero": "Masculino",
  "edad": 30,
  "identificacion": "1234567890",
  "direccion": "Otavalo sn y principal",
  "telefono": "0982547856",
  "contrasena": "1234",
  "estado": true
}
```

### List all clients

```http
GET http://localhost:8081/api/clientes
```

### Create an account

```http
POST http://localhost:8082/api/cuentas
Content-Type: application/json

{
  "numeroCuenta": "478758",
  "tipoCuenta": "Ahorro",
  "saldoInicial": 2000,
  "clienteId": 1,
  "estado": true
}
```

### Register a movement (withdraw)

Retiros use **negative** `valor`; deposits use **positive** `valor`. The `tipoMovimiento` field must be uppercase (`RETIRO` or `DEPOSITO`) and is informational — the sign of `valor` determines the direction.

```http
POST http://localhost:8082/api/movimientos
Content-Type: application/json

{
  "numeroCuenta": "478758",
  "tipoMovimiento": "RETIRO",
  "valor": -575
}
```

### Generate report

```http
GET http://localhost:8082/api/reportes?clienteId=2&fechaInicio=2022-02-01&fechaFin=2022-02-10
```

---

## 9. How to Run Tests

### Unit Tests

```bash
# clientes-service unit tests
cd clientes-service
dotnet test tests/ClientesService.UnitTests

# cuentas-service unit tests
cd cuentas-service
dotnet test tests/CuentasService.UnitTests
```

### Integration Tests

```bash
# clientes-service integration tests
cd clientes-service
dotnet test tests/ClientesService.IntegrationTests

# cuentas-service integration tests
cd cuentas-service
dotnet test tests/CuentasService.IntegrationTests
```

### Run all tests

```bash
dotnet test clientes-service/ClientesService.sln
dotnet test cuentas-service/CuentasService.sln
```

Tests use xUnit as the test framework, Moq for mocking dependencies, and an in-memory or test container for database integration tests.

---

## 10. Asynchronous Communication

The services communicate through **RabbitMQ** using a **publish/subscribe** pattern with domain events:

1. **clientes-service** publishes events when a client is created, updated, or deactivated (e.g., `ClienteCreadoEvent`, `ClienteActualizadoEvent`, `ClienteDesactivadoEvent`).
2. These events are sent to a RabbitMQ exchange (e.g., `clientes-exchange`).
3. **cuentas-service** listens to the exchange via a queue (e.g., `cuentas-cliente-eventos-queue`) and processes incoming events.
4. Upon receiving a client event, cuentas-service updates its local read model or validates business rules (e.g., preventing accounts from being created for deactivated clients).

### Benefits

- **Loose coupling**: Services do not call each other directly via HTTP. They only depend on the message contract (event schema).
- **Resilience**: If cuentas-service is temporarily unavailable, messages remain in the queue and are processed when it recovers.
- **Scalability**: Multiple instances of cuentas-service can consume from the same queue to parallelize event processing.

### Event flow diagram

```
clientes-service                  RabbitMQ                    cuentas-service
      │                              │                              │
      │── ClienteCreadoEvent ──────> │                              │
      │                              │── deliver to queue ───────> │
      │                              │                              ├── update local data
      │                              │                              ├── validate consistency
      │                              │                              └── ack message
      │                              │                              │
      │── ClienteDesactivadoEvent ──>│                              │
      │                              │── deliver to queue ───────> │
      │                              │                              └── disable related accounts
```

---

## 11. Performance, Scalability and Resilience

### Performance

- **Connection pooling**: PostgreSQL connections are pooled at the application level.
- **Async I/O**: All database and message broker operations use async/await patterns.
- **Eager loading / projection**: EF Core queries use `Select` projections and `Include` only when necessary to minimize data transfer.
- **Pagination**: List endpoints support pagination to avoid loading large datasets into memory.

### Scalability

- **Horizontal scaling**: Each service is stateless and can be scaled out by running multiple containers behind a load balancer.
- **Database per service**: Each bounded context owns its data; no single database becomes a bottleneck.
- **Message-driven decoupling**: cuentas-service can process events at its own pace without blocking clientes-service.
- **RabbitMQ clustering**: For production, RabbitMQ can be deployed as a cluster for high throughput.

### Resilience

- **Retry with exponential backoff**: Message consumers implement retry policies for transient failures (network issues, deadlocks).
- **Dead letter queue**: Messages that repeatedly fail are moved to a dead letter queue for manual inspection.
- **Health checks**: Docker Compose uses health checks to ensure services only start after dependencies are ready.
- **Circuit breaker**: External calls can be wrapped with a circuit breaker pattern via Polly (recommended for production).
- **Graceful shutdown**: ASP.NET Core handles SIGTERM to complete in-flight requests before shutting down.

---

## 12. Technical Decisions

| Decision | Rationale |
|----------|-----------|
| **.NET 9** | Latest LTS-compatible release with performance improvements and native AOT support. |
| **Clean Architecture** | Separates concerns into layers (Domain, Application, Infrastructure, API) for testability and maintainability. |
| **PostgreSQL** | Robust, open-source relational database with excellent JSON support and ACID compliance. |
| **RabbitMQ over HTTP sync** | Asynchronous event-driven communication reduces coupling and increases resilience. HTTP calls between services would create tight coupling and cascading failures. |
| **Separate databases** | Each microservice owns its data, aligning with the database-per-service pattern. No shared schemas or cross-service transactions. |
| **EF Core** | Mature ORM with LINQ support, migrations, and PostgreSQL provider (Npgsql). |
| **MediatR** | Implements the mediator pattern for CQRS, keeping controllers thin and application logic centralized in handlers. |
| **Docker Compose** | Simplifies local development and CI/CD by defining the entire infrastructure as code. |

---

## 13. Future Improvements

- [ ] **API Gateway** (e.g., Ocelot, YARP) for unified entry point, authentication, and rate limiting.
- [ ] **Authentication & Authorization**: Integrate IdentityServer, Keycloak, or JWT-based auth.
- [ ] **Distributed tracing**: Add OpenTelemetry with Jaeger or Zipkin for observability across services.
- [ ] **Saga pattern**: Implement distributed transactions for cross-service consistency (e.g., Choreography or Orchestration sagas).
- [ ] **Circuit breaker**: Use Polly to handle transient failures in RabbitMQ connections and external calls.
- [ ] **Kubernetes**: Deploy to a K8s cluster for auto-scaling, rolling updates, and self-healing.
- [ ] **API versioning**: Support multiple API versions for backward compatibility.
- [ ] **Event versioning**: Handle schema evolution of domain events over time.
- [ ] **Comprehensive monitoring**: Prometheus + Grafana dashboards for metrics; Serilog/Seq for structured logging.
- [ ] **Outbox pattern**: Guarantee at-least-once delivery for domain events via an outbox table in PostgreSQL.
- [ ] **Integration event catalog**: Maintain a shared library or schema registry for event contracts.
- [ ] **Caching**: Add Redis for frequently read data (e.g., client list, account balances).
- [ ] **Load testing**: Run k6 or NBomber tests to validate performance under load.
- [ ] **Truncated account number for retiro on 496825**: Review business rules to determine whether accounts can have negative balances.

---

## 14. Textual Architecture Diagram

```
[clientes-service] ---> publica eventos ---> [RabbitMQ] ---> consume ---> [cuentas-service]

[clientes-service] ---> [postgres-clientes]
[cuentas-service] ---> [postgres-cuentas]


Legend:
  ---> : Communication flow
  [X]  : Docker container / service

Startup order:
  1. postgres-clientes, postgres-cuentas
  2. rabbitmq
  3. clientes-service, cuentas-service

API flow (synchronous, user-facing):

  Client ──HTTP──> [clientes-service] ──> postgres-clientes
  Client ──HTTP──> [cuentas-service]  ──> postgres-cuentas

Async flow (internal, event-driven):

  clientes-service ──AMQP──> RabbitMQ ──AMQP──> cuentas-service
```

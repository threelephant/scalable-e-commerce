# Scalable E-Commerce Platform

A microservices-based e-commerce platform built with .NET Minimal APIs, Docker, and modern cloud-native patterns.

## Architecture

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                              API Gateway (Traefik)                          │
│                                   :80 / :8088                               │
└─────────────────────────────────────────────────────────────────────────────┘
                                       │
       ┌───────────┬───────────┬───────┴───────┬───────────┬───────────┐
       │           │           │               │           │           │
       ▼           ▼           ▼               ▼           ▼           ▼
  ┌─────────┐ ┌─────────┐ ┌─────────┐   ┌─────────┐ ┌─────────┐ ┌─────────┐
  │  User   │ │ Catalog │ │Inventory│   │  Cart   │ │  Order  │ │ Payment │
  │ :5001   │ │ :5002   │ │ :5003   │   │ :5004   │ │ :5005   │ │ :5006   │
  └────┬────┘ └────┬────┘ └────┬────┘   └────┬────┘ └────┬────┘ └────┬────┘
       │           │           │             │           │           │
       ▼           ▼           ▼             ▼           ▼           ▼
  ┌─────────┐ ┌─────────┐ ┌─────────┐   ┌─────────┐ ┌─────────┐ ┌─────────┐
  │ user-db │ │catalog- │ │inventory│   │  Redis  │ │order-db │ │payment- │
  │ :5432   │ │db :5433 │ │db :5434 │   │ :6379   │ │ :5435   │ │db :5436 │
  └─────────┘ └─────────┘ └─────────┘   └─────────┘ └─────────┘ └─────────┘

                              ┌─────────────────┐
                              │   RabbitMQ      │
                              │ :5672 / :15672  │
                              └─────────────────┘
```

## Services

| Service | Port | Description | Data Store |
|---------|------|-------------|------------|
| User | 5001 | Auth, profiles, JWT | PostgreSQL |
| Catalog | 5002 | Products, categories | PostgreSQL |
| Inventory | 5003 | Stock, reservations | PostgreSQL |
| Cart | 5004 | Shopping carts | Redis |
| Order | 5005 | Orders, checkout saga | PostgreSQL |
| Payment | 5006 | Payment processing | PostgreSQL |
| Notification | 5007 | Email/SMS notifications | - |

## Quick Start

### Prerequisites

- Docker & Docker Compose
- .NET 10 SDK (for local development)

### Run the Platform

```bash
# Clone and navigate to the project
cd scalable-e-commerce

# Copy environment file
cp .env.example .env

# Start all services
docker compose up --build

# Or run in detached mode
docker compose up --build -d
```

### Verify Services

Once running, verify the platform is healthy:

```bash
# Gateway health (Traefik dashboard)
open http://localhost:8088

# Service health endpoints
curl http://localhost/api/users/health
curl http://localhost/api/products/health
curl http://localhost/api/inventory/health
curl http://localhost/api/cart/health
curl http://localhost/api/orders/health
curl http://localhost/api/payments/health
curl http://localhost/api/notifications/health

# RabbitMQ Management UI
open http://localhost:15672
# Login: guest / guest
```

## API Routes

| Route | Service | Description |
|-------|---------|-------------|
| `/api/users/*` | User Service | Authentication & profiles |
| `/api/products/*` | Catalog Service | Product catalog |
| `/api/inventory/*` | Inventory Service | Stock management |
| `/api/cart/*` | Cart Service | Shopping cart |
| `/api/orders/*` | Order Service | Order management |
| `/api/payments/*` | Payment Service | Payment processing |
| `/api/notifications/*` | Notification Service | Notifications |

## Development

### Project Structure

```
/scalable-e-commerce
├── docker-compose.yml      # Main orchestration
├── .env.example            # Environment template
├── gateway/
│   └── traefik.yml         # Gateway configuration
├── services/
│   ├── user/               # User Service
│   ├── catalog/            # Catalog Service
│   ├── inventory/          # Inventory Service
│   ├── cart/               # Cart Service
│   ├── order/              # Order Service
│   ├── payment/            # Payment Service
│   └── notification/       # Notification Service
└── infra/
    ├── rabbitmq/           # RabbitMQ config
    └── postgres/           # Postgres init scripts
```

### Running Individual Services

```bash
# Run a specific service locally
cd services/user/User.Api
dotnet run

# Run specific containers
docker compose up user-service user-db -d
```

### Useful Commands

```bash
# View logs
docker compose logs -f user-service

# Rebuild a specific service
docker compose build user-service
docker compose up user-service -d

# Stop all services
docker compose down

# Stop and remove volumes (clean slate)
docker compose down -v
```

## Phase Roadmap

- [x] **Phase 0**: Skeleton (repo structure, gateway, health endpoints)
- [ ] **Phase 1**: Read-only shopping (Catalog, User auth)
- [ ] **Phase 2**: Cart functionality (Redis-based cart)
- [ ] **Phase 3**: Orders (sync checkout)
- [ ] **Phase 4**: Event-driven checkout saga
- [ ] **Phase 5**: Production hardening

## Tech Stack

- **Backend**: .NET 10 Minimal APIs
- **Gateway**: Traefik v3
- **Databases**: PostgreSQL 16
- **Cache**: Redis 7
- **Messaging**: RabbitMQ 3
- **Containers**: Docker & Docker Compose

## License

MIT

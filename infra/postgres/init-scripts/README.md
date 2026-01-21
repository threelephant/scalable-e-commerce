# PostgreSQL Init Scripts

This directory contains initialization scripts for PostgreSQL databases.

## Structure

Each service has its own PostgreSQL instance with a dedicated database:

| Service | Database | Port |
|---------|----------|------|
| User | userdb | 5432 |
| Catalog | catalogdb | 5433 |
| Inventory | inventorydb | 5434 |
| Order | orderdb | 5435 |
| Payment | paymentdb | 5436 |

## Adding Migrations (Phase 1+)

When you're ready to add database schemas, create SQL files in subdirectories:

```
init-scripts/
├── user/
│   └── 001_create_users_table.sql
├── catalog/
│   └── 001_create_products_table.sql
├── inventory/
│   └── 001_create_stock_table.sql
├── order/
│   └── 001_create_orders_table.sql
└── payment/
    └── 001_create_payments_table.sql
```

## Using EF Core Migrations (Recommended)

For .NET services, use Entity Framework Core migrations instead of raw SQL:

```bash
# In the service directory
dotnet ef migrations add InitialCreate
dotnet ef database update
```

This provides:
- Type-safe schema definitions
- Automatic migration tracking
- Rollback capabilities

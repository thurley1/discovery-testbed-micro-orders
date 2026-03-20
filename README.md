# discovery-testbed-micro-orders

**This is a StormBoard topology test fixture, NOT a real application.**

This repository is one of three companion repos that together form a microservices architecture test case for StormBoard's Discovery mode topology detection.

## Companion Repos

| Repo | Purpose |
|------|---------|
| `discovery-testbed-micro-orders` (this) | Order management service |
| `discovery-testbed-micro-customers` | Customer management service |
| `discovery-testbed-micro-inventory` | Inventory management service |

## Expected Topology Detection

When all three repos are added to a single Discovery product in StormBoard, the topology detection engine should classify them as **Microservices** based on the following signals:

- **Multiple independent repositories** (3 separate repos, each with its own solution)
- **Separate namespace roots** (`OrderService.*`, `CustomerService.*`, `InventoryService.*`)
- **Independent WebAPI entry points** (each repo has its own `Program.cs` and endpoints)
- **No shared project references** between repos
- **Bounded context alignment** — each service owns a distinct domain (orders, customers, inventory)
- **Cross-service IDs** — services reference each other by ID only (e.g., `CustomerId` in orders, `ProductId` in orders/inventory) without direct type dependencies

## Structure

```
OrderService/
├── OrderService.slnx
├── src/
│   ├── OrderService.Domain/        # Domain entities, interfaces, services
│   └── OrderService.WebApi/        # Minimal API endpoints, data entities
```

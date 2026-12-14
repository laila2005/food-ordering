# 🍔 QuickBite: Online Food Ordering

A full-stack food-ordering app with a bilingual (English / Arabic, RTL) storefront, live order tracking over SignalR, and an admin dashboard. Built from scratch for a 24-hour technical assessment, then polished afterwards.

**[▶ Live demo](https://frontend-tau-two-19.vercel.app/)** (storefront)

| Menu | Mobile |
| :-: | :-: |
| ![QuickBite menu with categories, search and favorites](docs/screenshots/menu.webp) | <img src="docs/screenshots/mobile.webp" alt="QuickBite on a phone" width="220"> |

## Features

**Customers**
- Browse the menu by category (Burgers, Pizza, Drinks, Dessert), live search, and a favorites filter saved in the browser.
- Cart drawer; checkout details (address, phone, landmark, notes) survive a page reload.
- English / Arabic toggle that flips the whole layout to right-to-left (`react-i18next`, Tailwind logical properties).
- Three switchable colour themes.
- Order history and an order-tracking timeline that updates in real time.

**Admin**
- Fulfilment feed with live incoming orders and status updates (`Pending → Preparing → OutForDelivery → Delivered / Cancelled`).
- Catalog manager: add and edit products with English and Arabic names and descriptions.

**Backend**
- ASP.NET Core Web API, JWT auth with `Admin` and customer roles.
- SignalR `OrderHub`: customers join a per-order group, admins join an admin group, and status changes are pushed to both.
- Product names and descriptions stored as **PostgreSQL JSONB** (`{"en": …, "ar": …}`), so a new language needs no schema change.
- SQLite fallback when no connection string is configured, so it runs out of the box.

## Architecture

Clean (onion) architecture on the backend:

```
WebAPI  →  Application  →  Domain  ←  Infrastructure
(controllers, SignalR hub)  (DTOs, interfaces)  (entities, enums)  (EF Core DbContext, JWT, password hashing)
```

| Layer | Contains |
| --- | --- |
| `Domain` | `User`, `Product`, `Category`, `Order`, `OrderItem`, `Role`, `OrderStatus` |
| `Application` | DTOs for auth, menu and orders; `IJwtService`, `IPasswordHasher` |
| `Infrastructure` | `ApplicationDbContext`, `DbSeeder`, `JwtService`, `PasswordHasher` |
| `WebAPI` | `Auth`, `Menu`, `Orders`, `Admin` controllers; `OrderHub` |

## Tech stack

**Backend:** C# · ASP.NET Core · Entity Framework Core · PostgreSQL (JSONB) / SQLite · SignalR · JWT
**Frontend:** React · Vite · Zustand · Tailwind CSS · i18next · `@microsoft/signalr` · Lucide icons
**Testing:** Cypress end-to-end spec for landing page, theme switching, language/RTL toggle, search and favorites, and login

## Run it locally

**Requirements:** .NET SDK, Node.js 18+. PostgreSQL is optional.

**Security:** the API refuses to start without a `Jwt__Key` of 32+ characters outside Development (Development uses a throwaway key from `appsettings.Development.json`). The demo `admin@quickbite.com` and `customer@quickbite.com` accounts are only seeded in Development; create real accounts yourself in any other environment.

```bash
# API  (creates and seeds the database on first start)
cd backend
dotnet run --project src/FoodOrdering.WebAPI

# Frontend
cd frontend
npm install
echo "VITE_API_URL=http://localhost:5000" > .env
npm run dev
```

To use PostgreSQL, set `ConnectionStrings:DefaultConnection` in `backend/src/FoodOrdering.WebAPI/appsettings.json`. Without it the API uses a local SQLite file.

## Known trade-offs (24-hour scope)

- **Payments are mocked.** Choosing "Stripe" marks the order as paid without calling Stripe; cash on delivery stays pending.
- **Seeding runs at startup** with `EnsureCreated()` instead of EF migrations.
- **No router library:** page switching is handled by simple state in `App.jsx`.

---

Built by [Laila Mohamed Fikry](https://my-portfolio-mm2c.vercel.app/)

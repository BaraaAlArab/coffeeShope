# Coffee Shope — WPF POS Desktop App + MVC Management Website

This repository contains a Windows desktop **Point of Sale** program and an ASP.NET Core **MVC management website**, connected through a **shared SQLite database**.

| Project | Type | Description |
| --- | --- | --- |
| `CoffeeShope.Pos` | **WPF desktop app** (`.NET 11`, `net11.0-windows`) | Point of Sale program that replaces the original CMD/console app: register, cart, branch, cash/card payment, receipts, sales history and product management. |
| `CoffeeShope.Mvc` | **ASP.NET Core MVC website** (`.NET 11`) | Management website connected to the POS: shared product catalog, POS sales & receipts, dashboard, plus the original Orders / Item Collection / ArrayList demo pages. |
| `CoffeeShope.Data` | **Class library** (`.NET 11`) | Shared SQLite data layer (`Microsoft.Data.Sqlite`): `Product`, `Sale`, `SaleLine`, `CoffeeShopeRepository`, database initialization/seeding. Used by both apps. |

The old console project (`Array`) was removed earlier; it remains in git history.

## How POS and MVC are connected

Both apps read/write the same SQLite database:

- **MVC → POS (products):** Adding a product in the MVC **Coffee Shop** page inserts it into the shared `Products` table. The POS program refreshes its catalog automatically every 2 seconds, so the new item appears on the register without restarting. Removing a product in MVC removes it from the POS too.
- **POS → MVC (sales):** Every sale completed in the POS is saved to `Sales` + `SaleLines`, including the **branch name**, payment method, amount paid, change and items. The MVC **POS Sales** page and receipts show these sales, and the MVC **Home** dashboard shows sales counts and today's revenue.
- The MVC **Products** tab in the POS program also manages the same catalog from the desktop side.

### Where is the database?

Resolution order for the database file:

1. `COFFEESHOPE_DB` environment variable (full path, useful for tests)
2. `data/coffeeshope.db` next to `CoffeeShope.sln` (both apps find the solution file by walking up from their build folder)
3. `%LOCALAPPDATA%\CoffeeShope\coffeeshope.db` as a fallback

The database is created automatically on first run and seeded with 15 products (Hot Coffee, Cold Coffee, Bakery, Drinks). The `data/` folder is git-ignored, so each machine starts with a fresh database; products and sales then persist across restarts.

Schema: `Products(Id, Name, Category, Price)`, `Sales(Id, SaleNumber, CreatedAt, BranchName, PaymentMethod, AmountPaid, Change, Total)`, `SaleLines(Id, SaleId, ProductName, UnitPrice, Quantity)`.

## WPF POS Desktop Program (`CoffeeShope.Pos`)

### Features

- **Register tab**
  - Product cards grouped by category with category filter and **Refresh**; catalog auto-updates when products change in MVC.
  - Cart: click a product to add it, `+` / `−` quantity buttons, remove, clear cart, item count and running total.
  - **Branch** selector (editable: Main Branch, Downtown Branch, Airport Branch, or type your own).
  - **Payment**: Cash (cash received with live change calculation, validated server-side in the data layer) or Card.
  - **Complete Sale** saves the sale to the shared database, clears the cart and opens its receipt.
- **Sales History tab** — grid of all completed sales (sale #, date, branch, payment, items, total) with a receipt preview panel and **Print Receipt** (Windows print dialog).
- **Products tab** — shared catalog table with add/remove (synced with MVC).
- Sales start at **#1001** and increment automatically.

### Run the POS

```powershell
dotnet run --project CoffeeShope.Pos\CoffeeShope.Pos.csproj
```

Or build once and run the executable directly:

```powershell
dotnet build CoffeeShope.sln
.\CoffeeShope.Pos\bin\Debug\net11.0-windows\CoffeeShope.Pos.exe
```

In Visual Studio, set `CoffeeShope.Pos` as the startup project and press F5.

### Structure

```
CoffeeShope.Pos/
  App.xaml, App.xaml.cs
  MainWindow.xaml            – POS UI (Register / Sales History / Products)
  MainWindow.xaml.cs         – UI logic, cart, checkout, auto-refresh, receipt printing
  UiModels.cs                – ProductCard, ProductRow, CartLine, SaleRow, money formatting
```

## MVC Management Website (`CoffeeShope.Mvc`)

### Features

- **Home** — dashboard with counts of orders, shared products, POS sales and today's revenue.
- **Coffee Shop** — manages the **shared product catalog** (name, category, price). Items added here go directly to the POS; removing removes them from the POS.
- **POS Sales** — lists sales made in the desktop POS (sale #, date, branch, payment, items, total), with today's sales count/revenue, all-time revenue and **receipt pages** showing the branch name, cash/card payment, amount paid and change.
- **Orders** — original in-memory customer orders (add/remove/view).
- **Item Collection** — mixed-type collection (`int`, `double`, `bool`, `null`, `string`) with type badges.
- **ArrayList Demo** — the `ArrayList` operations demo page.

### Run the MVC app

```powershell
dotnet run --project CoffeeShope.Mvc\CoffeeShope.Mvc.csproj
```

Then open `http://localhost:5101` (or the HTTPS profile `https://localhost:7239`).

### Structure

```
CoffeeShope.Mvc/
  Controllers/
    HomeController.cs             – dashboard (shared products + POS sales stats)
    CoffeeShopController.cs       – shared catalog management (writes to SQLite)
    SalesController.cs            – POS sales history and receipts (reads SQLite)
    OrdersController.cs           – in-memory orders (unchanged)
    ItemCollectionController.cs   – mixed-type collection (unchanged)
    ArrayListDemoController.cs    – ArrayList demo (unchanged)
  Models/, ViewModels/, Services/, Views/
```

## Shared Data Library (`CoffeeShope.Data`)

```
CoffeeShope.Data/
  Database.cs                   – DB path resolution, schema creation, product seeding
  CoffeeShopeRepository.cs      – products & sales CRUD
  Models/Product.cs, Sale.cs
```

Every repository call opens its own short-lived SQLite connection, so changes made by one app are visible to the other immediately. `CreateSale` runs in a transaction, validates non-empty lines/branch, computes change and assigns the next sale number.

## Solution Layout

```
CoffeeShope.sln
CoffeeShope.Data/       – shared SQLite data library
CoffeeShope.Mvc/        – ASP.NET Core MVC management website
CoffeeShope.Pos/        – WPF desktop POS program
README.md
```

## Build

```powershell
dotnet build CoffeeShope.sln
```

or open `CoffeeShope.sln` in Visual Studio and build/run either project.

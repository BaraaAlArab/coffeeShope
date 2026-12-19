# Coffee Shope — MVC Web App + POS System

This repository contains two ASP.NET Core MVC web applications in a single solution (`CoffeeShope.sln`):

| Project | Description |
| --- | --- |
| `CoffeeShope.Pos` | **Point of Sale (POS)** web app — product menu, cart, quantities, checkout, payment, receipts, order history and product management. This replaces the original command-line (CMD) application. |
| `CoffeeShope.Mvc` | The original MVC management app (dashboard, orders, coffee shop, item collection, ArrayList demo), kept as-is. |

> The original C# console project (`Array`) was removed since the POS system replaces the CMD workflow. It remains available in git history.

## POS System (`CoffeeShope.Pos`)

ASP.NET Core MVC, `.NET 11`, in-memory data.

### Features

- **Register** — product grid grouped by category (filter pills), showing names and prices. Tap a product card to add it to the current order.
- **Cart panel** — line items with unit price, quantity `+` / `−` buttons, remove (`×`), item count, running total, **Clear Cart** and **Checkout**.
- **Checkout** — order summary and payment:
  - **Cash** — enter cash received; server validates it covers the total and calculates change. Live change preview in the browser.
  - **Card** — no cash entry required.
- **Receipt** — itemized printable receipt with order number, date, payment method, amount paid and change.
- **Order History** — all completed sales with today's order count, today's sales, all-time sales, and links to each receipt.
- **Products** — manage the catalog: add products (name, category, price) and remove products (removing also removes them from the current cart).
- **Seeded catalog** — Hot Coffee (Espresso, Latte, Cappuccino, Turkish Coffee, Arabic Coffee, Mocha, Americano), Cold Coffee (Iced Coffee, Iced Latte, Iced Mocha), Bakery (Croissant, Muffin, Cheesecake), Drinks (Water, Orange Juice).

Data (products, cart, orders) is stored in memory per application run and resets when the app restarts.

### Structure

```
CoffeeShope.Pos/
  Controllers/
    PosController.cs              – register, add/increase/decrease/remove cart items, clear, checkout
    OrdersController.cs           – order history and receipt
    ProductsController.cs         – product management
    HomeController.cs             – error page
  Models/
    Product.cs, Cart.cs, CartItem.cs, Order.cs
  ViewModels/
    PosViewModel.cs, CheckoutViewModel.cs, OrderHistoryViewModel.cs, ProductsViewModel.cs
  Services/
    ProductService.cs             – in-memory catalog (singleton)
    CartService.cs                – current sale/cart (singleton)
    OrderService.cs               – completed orders (singleton)
  Helpers/
    Money.cs                      – currency formatting
  Views/
    Pos/ (Index, Checkout), Orders/ (Index, Receipt), Products/ (Index), Shared/
  wwwroot/css/site.css            – POS styling + print rules
```

### Run the POS app

```powershell
dotnet run --project CoffeeShope.Pos\CoffeeShope.Pos.csproj
```

Then open `http://localhost:5200` (or the HTTPS profile `https://localhost:7240`). In Visual Studio, set `CoffeeShope.Pos` as the startup project and press F5.

## Management MVC App (`CoffeeShope.Mvc`)

Kept as-is from the previous version:

- **Home** — dashboard with live counts of orders, coffee types and items.
- **Orders** — add an order (required, max 100 chars), remove it, and view all orders with timestamps.
- **Coffee Shop** — add and remove coffee types and display the list.
- **Item Collection** — enter any value; it is classified as `int`, `double`, `bool`, `null` (empty input) or `string` and shown with a type badge.
- **ArrayList Demo** — the `ArrayList` operations demo (AddRange, InsertRange, Insert, Remove, RemoveAt, RemoveRange) rendered on a page.

### Run the MVC app

```powershell
dotnet run --project CoffeeShope.Mvc\CoffeeShope.Mvc.csproj
```

Then open `http://localhost:5101` (or `https://localhost:7239`).

## Solution Layout

```
CoffeeShope.sln
CoffeeShope.Mvc/        – existing management MVC app
CoffeeShope.Pos/        – new POS MVC app
README.md
```

## Build

Open `CoffeeShope.sln` in Visual Studio 2022/2026, or build with MSBuild:

```powershell
msbuild CoffeeShope.sln /p:Configuration=Debug
```

You can also build each web project directly with the .NET SDK:

```powershell
dotnet build CoffeeShope.Mvc\CoffeeShope.Mvc.csproj
dotnet build CoffeeShope.Pos\CoffeeShope.Pos.csproj
```

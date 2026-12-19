# Coffee Shope — Console App + MVC Web App

This repository started as a simple C# console application demonstrating collections (`List<T>` and `ArrayList`). It now also contains an **ASP.NET Core MVC** web application that mirrors the same features with controllers, views and in-memory services.

## Projects

| Project | Type | Target | Description |
| --- | --- | --- | --- |
| `Array` | Console app (`.NET Framework 4.7.2`) | `Array.exe` | Original menu-driven console application. |
| `CoffeeShope.Mvc` | ASP.NET Core MVC (`.NET 11`) | Web app | Browser-based version with Models, Views, Controllers and Services. |

## Console Application (`Array`)

`Program.cs` shows a main menu that runs every part of the project:

1. **Order Management** — a sub-menu using `OrderManager` (`namespace OrderSystem`): add, remove (case-insensitive, whitespace trimmed) and view orders stored in a `List<string>`.
2. **Coffee Shop** — `CoffeeShope` class: add coffee types to a `List<string>` and display them.
3. **Item Collection** — `ItemCollection` class: add values to a non-generic `ArrayList`; input is stored as `int`, `double`, `bool`, `null` (empty input) or `string`.
4. **ArrayList Operations Demo** — `ArrayListOperations.Run()` exercises `AddRange`, `InsertRange`, `Insert`, indexing/casting, `Remove`, `RemoveAt` and `RemoveRange`.
5. **Exit**.

### Build and run (console)

```powershell
# Using Visual Studio / MSBuild
msbuild Array.sln /p:Configuration=Debug
.\Array\bin\Debug\Array.exe
```

Or open `Array.sln` in Visual Studio 2022/2026 and press F5 on the `Array` project.

## MVC Web Application (`CoffeeShope.Mvc`)

The web app is an ASP.NET Core MVC project in `CoffeeShope.Mvc\`:

```
CoffeeShope.Mvc/
  Controllers/
    HomeController.cs             – dashboard with counts
    OrdersController.cs           – list / add / remove orders
    CoffeeShopController.cs       – list / add / remove coffee types
    ItemCollectionController.cs   – list / add / remove mixed-type items
    ArrayListDemoController.cs    – displays the ArrayList demo results
  Models/
    Order.cs, CoffeeType.cs, CollectionItem.cs
  ViewModels/
    HomeViewModel.cs, OrdersViewModel.cs, CoffeeShopViewModel.cs,
    ItemCollectionViewModel.cs, ArrayListDemoViewModel.cs
  Services/
    OrderService.cs               – in-memory order store (singleton)
    CoffeeShopService.cs          – in-memory coffee list (singleton)
    ItemCollectionService.cs      – type inference + in-memory item store (singleton)
    ArrayListDemoService.cs       – runs the ArrayList operations and formats them
  Views/
    Home/, Orders/, CoffeeShop/, ItemCollection/, ArrayListDemo/, Shared/
```

### Features

- **Home** — dashboard showing live counts of orders, coffee types and items.
- **Orders** — add an order (required, max 100 chars), remove it, and view all orders with timestamps.
- **Coffee Shop** — add and remove coffee types and display the list.
- **Item Collection** — enter any value; it is classified as `int`, `double`, `bool`, `null` (empty input) or `string` and shown with a type badge.
- **ArrayList Demo** — the same `ArrayList` operations as the console app, rendered on a page.

Data is stored in memory per application run (singleton services), so it resets when the app restarts.

### Run the MVC app

```powershell
dotnet run --project CoffeeShope.Mvc\CoffeeShope.Mvc.csproj
```

Then open the URL printed in the console (default `http://localhost:5101`, or the HTTPS profile `https://localhost:7239`). You can also set the `CoffeeShope.Mvc` project as the startup project in Visual Studio and press F5.

> Building the whole solution with `dotnet build Array.sln` may not work because the console project uses the legacy .NET Framework project format; use MSBuild/Visual Studio for `Array.sln`, or build/run the web project directly with `dotnet build` / `dotnet run`.

## Fixes made to the original console app

- `Main` previously only ran `OrderManager`; the menu now exposes all classes (`CoffeeShope`, `ItemCollection`, `ArrayListOperations`).
- Replaced `int.Parse` with `int.TryParse` for user-entered counts so invalid input no longer crashes the app.
- Empty coffee names are skipped instead of being added.
- `ItemCollection.DisplayItems` now renders null values reliably (instead of relying on a fragile `Replace(", ,", ", null")`).
- Fixed the `RemoveRange` demo that emptied the list before printing, removed duplicated output, and converted `ArrayListOperations` from constructor side-effects to a `Run()` method.
- Order names are trimmed before being added/removed.

## Original README content

Coffee Shop and Item Collection Management System — a simple console application written in C# that demonstrates the use of collections like `List<T>` and `ArrayList` to manage and display data: add/display coffee types, add/display items of various data types (integers, strings, booleans, doubles, null), and demonstrate adding, inserting and displaying data in an `ArrayList`.

![ArrayList demo](https://github.com/user-attachments/assets/3d07753c-afea-4d80-ad30-ee64e9f6bc86)

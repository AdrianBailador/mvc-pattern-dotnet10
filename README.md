# MVC Pattern — .NET 10 Cart Demo

Companion repository for Lesson 4 ("MVC: What It Is and How It Works") of
[Software Architecture Fundamentals](https://adrianbailador.github.io/courses/01-software-architecture-fundamentals).

A small shopping-cart app, built as a real ASP.NET Core MVC app — Controllers
and Razor Views, not a minimal API with no View in sight:

```
MvcPattern.Domain            <- Cart, CartItem, ICartRepository (the Model)
MvcPattern.Infrastructure    <- EfCartRepository, CartDbContext (EF Core InMemory)
MvcPattern.Web               <- CartController + Razor Views (the Controller + View)
```

`CartController` depends only on `ICartRepository` and the `Domain` types. A
reflection test fails the build if any Controller ever references
`MvcPattern.Infrastructure` directly — through a constructor parameter, a
field, or a method signature.

## Running it

```bash
dotnet test                              # 9 tests
dotnet run --project src/MvcPattern.Web
```

Then open `http://localhost:5299` (or whatever port Kestrel prints) and add a
few items — add 5 or more of the same product to see the bulk discount kick
in.

## Where the business rule lives

The 15% bulk discount (5+ units of the same product) lives on `CartItem` in
`MvcPattern.Domain`, not in `CartController`. The Controller reads
`CartItem.HasBulkDiscount` to decide whether to show a badge in the View — it
never recomputes the discount itself.

## The two bugs the tests exist to catch

- **Off-by-one on the discount threshold:** an early draft compared
  `Quantity > BulkDiscountThreshold`, which denied the discount to the exact
  quantity (5) that should trigger it.
  `CartTests.Exactly_five_items_gets_the_bulk_discount` pins this down.
- **A new cart's first item vanishing on save:** `GetOrCreateAsync` used to
  save a brand-new, empty cart immediately. That left it tracked as
  `Unchanged`, so when the first item was added afterward, EF Core's change
  tracker misclassified the new owned `CartItem` as `Modified` instead of
  `Added`, and `SaveChangesAsync` threw `DbUpdateConcurrencyException`
  ("entity does not exist in the store") — a real failure hit while writing
  this sample, not a staged one. The fix: a brand-new cart is only ever
  tracked as `Added`, never saved empty, so its first item is saved in the
  same insert.
  `EfCartRepositoryTests.A_newly_created_carts_first_item_survives_a_reload`
  guards it.

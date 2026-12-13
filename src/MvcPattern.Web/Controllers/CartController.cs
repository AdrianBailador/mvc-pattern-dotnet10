using Microsoft.AspNetCore.Mvc;
using MvcPattern.Domain;
using MvcPattern.Web.Models;

namespace MvcPattern.Web.Controllers;

public sealed class CartController(ICartRepository carts) : Controller
{
    private static readonly Guid DemoCartId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var cart = await carts.GetOrCreateAsync(DemoCartId, ct);
        return View(ToViewModel(cart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem(AddItemRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var cart = await carts.GetOrCreateAsync(DemoCartId, ct);
            return View(nameof(Index), ToViewModel(cart));
        }

        var current = await carts.GetOrCreateAsync(DemoCartId, ct);
        current.AddItem(request.ProductName, request.UnitPrice, request.Quantity);
        await carts.SaveAsync(current, ct);

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Error() => View();

    private static CartViewModel ToViewModel(Cart cart) => new()
    {
        CartId = cart.Id,
        Total = cart.Total(),
        Lines = cart.Items.Select(item => new CartLineViewModel
        {
            ProductName = item.ProductName,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            LineTotal = item.LineTotal(),
            BulkDiscountApplied = item.HasBulkDiscount,
        }).ToList(),
    };
}

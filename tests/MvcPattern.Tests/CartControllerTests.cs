using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcPattern.Infrastructure;
using MvcPattern.Web.Controllers;
using MvcPattern.Web.Models;

namespace MvcPattern.Tests;

public class CartControllerTests
{
    private static CartController CreateController()
    {
        var options = new DbContextOptionsBuilder<CartDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var repository = new EfCartRepository(new CartDbContext(options));
        return new CartController(repository);
    }

    [Fact]
    public async Task Index_returns_a_view_model_built_from_the_domain_cart()
    {
        var controller = CreateController();

        var result = await controller.Index(CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<CartViewModel>(view.Model);
        Assert.Empty(model.Lines);
        Assert.Equal(0m, model.Total);
    }

    [Fact]
    public async Task AddItem_persists_through_the_repository_and_redirects()
    {
        var controller = CreateController();

        var result = await controller.AddItem(
            new AddItemRequest { ProductName = "Widget", UnitPrice = 10m, Quantity = 5 },
            CancellationToken.None);

        Assert.IsType<RedirectToActionResult>(result);

        var indexResult = await controller.Index(CancellationToken.None);
        var view = Assert.IsType<ViewResult>(indexResult);
        var model = Assert.IsType<CartViewModel>(view.Model);

        var line = Assert.Single(model.Lines);
        Assert.True(line.BulkDiscountApplied);
        Assert.Equal(42.5m, model.Total);
    }
}

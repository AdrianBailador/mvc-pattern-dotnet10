using Microsoft.EntityFrameworkCore;
using MvcPattern.Domain;
using MvcPattern.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<CartDbContext>(options => options.UseInMemoryDatabase("Carts"));
builder.Services.AddScoped<ICartRepository, EfCartRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Cart/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cart}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

public partial class Program;

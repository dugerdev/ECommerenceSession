using ECommerceSession.Helpers;
using ECommerenceSession.Models;
using ECommerenceSession.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceSession.Controllers;

public class CartController
    : Controller
{
    private const string SessionCartKey = "CartSession";
    public IActionResult Index()
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(SessionCartKey) ?? [];

        return View(cart);
    }

    [HttpPost]
    public IActionResult AddToCart(int id)
    {
        var product = ProductServices.GetProductById(id);

        if (product is null) return NotFound();

        var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(SessionCartKey) ?? [];

        var existingItem = cart.SingleOrDefault(x => x.ProductId == product.Id);

        if (existingItem is null)
        {
            cart.Add(new(
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                1,
                product.ImageUrl
                ));
        }
        else
        {
            existingItem.Quantity++;
        }

        HttpContext.Session.SetObjectAsJson(SessionCartKey, cart);

        TempData["CartSuccess"] = $"{product.Name} has been added to your cart!";

        return RedirectToAction("Details", "Product", new { id = product.Id });
    }

    public IActionResult Delete(int id)
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(SessionCartKey) ?? [];

        var cartItem = cart.SingleOrDefault(x => x.ProductId == id);

        if (cartItem is not null)
        {
            cart.Remove(cartItem);

            HttpContext.Session.SetObjectAsJson(SessionCartKey, cart);
        }

        return RedirectToAction("Index");
    }

    public IActionResult Clear()
    {
        HttpContext.Session.Remove(SessionCartKey);

        return RedirectToAction("Index");
    }
}

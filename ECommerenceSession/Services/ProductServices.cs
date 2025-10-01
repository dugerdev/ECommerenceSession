using ECommerenceSession.Models;

namespace ECommerenceSession.Services;

public static class ProductServices
{
    private static List<Product> _products = [
        new(
            1,
            "Laptop",
            "High performance laptop with 16GB RAM and 512GB SSD.",
            90000,
            "Electronics",
            15,
            "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&w=600&q=80"
        ),
        new(
            2,
            "Smartphone",
            "Latest model smartphone with OLED display and great camera.",
            35000,
            "Electronics",
            40,
            "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?auto=format&fit=crop&w=600&q=80"
        ),
        new(
           3,
           "Headphones",
           "Noise-cancelling over-ear headphones with Bluetooth connectivity.",
           7000,
           "Electronics",
           0,
           "https://images.unsplash.com/photo-1511367461989-f85a21fda167?auto=format&fit=crop&w=600&q=80"
        ),
        new(
            4,
            "Wireless Mouse",
            "Ergonomic wireless mouse with adjustable DPI and silent clicks.",
            1500,
            "Electronics",
            25,
            "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&w=600&q=80"
        )];

    public static List<Product> GetAllProducts() => _products;

    public static Product? GetProductById(int id) => _products.SingleOrDefault(p => p.Id == id);
}

using ECommerenceSession.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace ECommerenceSession.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View(ProductServices.GetAllProducts());

        }

        public IActionResult Details(int id)
        {
            var product = ProductServices.GetProductById(id);

            if (product == null) return NotFound();

            return View(product);
        }
    }
}

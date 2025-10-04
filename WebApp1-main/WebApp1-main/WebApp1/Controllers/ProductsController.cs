
using Microsoft.AspNetCore.Mvc;
using WebApp1.Data;
using WebApp1.Models;

namespace WebApp1.Controllers
{
    public class ProductsController : Controller
    {

        private readonly ApplicationDbContext _context;


        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Fetch all products from database
            var products = _context.Products.ToList();
            return View(products);
        }

        public IActionResult Add(string name, decimal price)
        {
            if (!string.IsNullOrWhiteSpace(name) && price > 0)
            {
                _context.Products.Add(new Product { Name = name, Price = price });
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    
}
}

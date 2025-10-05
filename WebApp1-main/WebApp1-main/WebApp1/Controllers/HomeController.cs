using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApp1.Models;
using WebApp1.Data;



namespace WebApp1.Controllers
{
    public class HomeController : Controller
    {

        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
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
    

     
       

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

using System.Threading.Tasks;
using FinalCrud.Data;
using FinalCrud.Models;
using Microsoft.AspNetCore.Mvc;

namespace FinalCrud.Controllers
{
    public class ProductController(AppDbContext context) : Controller
    {
        public IActionResult Index()

        {
            var products = context.Products.ToList();
            return View(products);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();

        }
        [HttpPost]
        public IActionResult Create(Products product)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            context.Add(product);
            var result = context.SaveChanges();
            if (result > 0)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var product = await context.Products.FindAsync(id);
            if (product == null) return NotFound();

            return View(product); // This sends the product to the Update view

        }
        [HttpPost]
        public IActionResult Update(Products product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }
            context.Update(product);
            var result = context.SaveChanges();
            if (result > 0)
            {
                return RedirectToAction("Index");
            }
            return View(product);
        }

    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proj1.Models;

namespace Proj1.Controllers
{
    public class ProductController : Controller
    {
        MyContext db = new MyContext();
        public IActionResult Index()
        {
            var products = db.Products.Include(d => d.Category);
            return View(products);
        }
        public IActionResult Details(int id)
        {
            var product = db.Products.Find(id);
            return View(product);
        }
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(db.Categories, "Id", "Name");
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product product)
        {
            var existEmail = db.Products.FirstOrDefault(e => e.ImagePath == product.ImagePath);
            if (existEmail is not null)
            {
                ModelState.AddModelError("", "Path Already Exist");
                ViewBag.Categories = new SelectList(db.Categories, "Id", "Name");
                return View();
            }

            ModelState.Remove("Category");
            if (product != null && ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }


            ModelState.AddModelError("", "All Field Required");
            ViewBag.Categories = new SelectList(db.Categories, "Id", "Name");
            return View();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = db.Products.Find(id);
            ViewBag.Categories = new SelectList(db.Categories, "Id", "Name");
            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            ModelState.Remove("Category");
            if (product != null && ModelState.IsValid)
            {
                db.Products.Update(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", "All Field Required");
            ViewBag.Categories = new SelectList(db.Categories, "Id", "Name");
            return View(product);
        }
        public IActionResult Delete(int id)
        {
            var product = db.Products.Find(id);
            if (product != null)
            {
                db.Products.Remove(product);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}

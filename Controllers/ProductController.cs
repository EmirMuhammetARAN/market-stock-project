using Microsoft.AspNetCore.Mvc;
using ProductManagement.Models;
using ProductManagement.Services;

namespace ProductManagement.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductService _productService;

        public ProductController(ProductService productService)
        {
            _productService = productService;
        }

        private IActionResult CheckSession()
        {
            if (HttpContext.Session.GetString("Username") == null)
                return RedirectToAction("Login", "Account");
            return null!;
        }

        public IActionResult Index(string keyword, string category)
        {
            var check = CheckSession();
            if (check != null) return check;

            var products = string.IsNullOrEmpty(keyword) && string.IsNullOrEmpty(category)
                ? _productService.GetAll()
                : _productService.Search(keyword, category);

            var totalCount = _productService.GetAll().Count;
            var criticalCount = _productService.GetAll().Count(p => p.Quantity <= p.CriticalStockLevel);
            var expiryCount = _productService.GetAll().Count(p => p.ExpirationDate != null && p.ExpirationDate.Value < DateTime.Now.AddDays(15));

            ViewBag.Keyword = keyword;
            ViewBag.SelectedCategory = category;
            ViewBag.TotalCount = totalCount;
            ViewBag.CriticalCount = criticalCount;
            ViewBag.ExpiryCount = expiryCount;

            return View(products);
        }

        public IActionResult Create()
        {
            var check = CheckSession();
            if (check != null) return check;
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product, IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                using var ms = new MemoryStream();
                imageFile.CopyTo(ms);
                product.ImageData = ms.ToArray();
            }
            _productService.Add(product);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var check = CheckSession();
            if (check != null) return check;
            var product = _productService.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product, IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                using var ms = new MemoryStream();
                imageFile.CopyTo(ms);
                product.ImageData = ms.ToArray();
            }
            else
            {
                var existing = _productService.GetById(product.Id);
                product.ImageData = existing?.ImageData;
            }
            _productService.Update(product);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var check = CheckSession();
            if (check != null) return check;
            _productService.Delete(id);
            return RedirectToAction("Index");
        }

        public IActionResult Detail(int id)
        {
            var check = CheckSession();
            if (check != null) return check;
            var product = _productService.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        public IActionResult Image(int id)
        {
            var product = _productService.GetById(id);
            if (product?.ImageData == null) return NotFound();
            return File(product.ImageData, "image/jpeg");
        }
    }
}
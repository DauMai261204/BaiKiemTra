using Microsoft.AspNetCore.Mvc;
using QuanLySanPham.Models;
using QuanLySanPham.Services.Interfaces;


namespace QuanLySanPham.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _service;
        public ProductsController(IProductService service) => _service = service;


        // GET: /Products
        //public async Task<IActionResult> Index()
        //{
        //    var data = await _service.GetAllAsync();
        //    return View(data);
        //}
        public async Task<IActionResult> Index(string? keyword)
        {
            var data = await _service.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(keyword))
                data = data
                    .Where(p => p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            ViewBag.Keyword = keyword; // để đổ lại vào input
            return View(data);
        }


        // GET: /Products/Create
        public IActionResult Create() => View();


        // POST: /Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product p)
        {
            if (!ModelState.IsValid) return View(p);
            await _service.AddAsync(p);
            return RedirectToAction(nameof(Index));
        }


        // GET: /Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var p = await _service.GetByIdAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }


        // POST: /Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product p)
        {
            if (!ModelState.IsValid) return View(p);
            await _service.UpdateAsync(p);
            return RedirectToAction(nameof(Index));
        }


        // GET: /Products/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var p = await _service.GetByIdAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }


        // GET: /Products/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _service.GetByIdAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }


        // POST: /Products/Delete/5 (Confirm)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
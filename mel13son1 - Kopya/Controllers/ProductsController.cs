using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mel13.Data;
using mel13.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace mel13.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔹 Kategoriye göre ürün listeleme + stok bilgisi
        public async Task<IActionResult> ListByCategory(int? categoryId)
        {
            var categories = await _context.ProductCats.ToListAsync();

            var productsQuery = _context.Products
                .Include(p => p.ProductCat)
                .Include(p => p.StockRows)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.ProductCatId == categoryId.Value);
            }

            var products = await productsQuery.ToListAsync();

            // Stok miktarını hesapla
            foreach (var p in products)
            {
                p.CurrentStock = p.StockRows.Sum(x => x.StockIn - x.StockOut);
            }

            var model = new ProductCategoryViewModel
            {
                Categories = categories,
                Products = products,
                SelectedCategoryId = categoryId
            };

            return View(model);
        }

        // 🔹 Tüm ürünleri listele
        public async Task<IActionResult> Index()
        {
            var viewModel = new ProductListViewModel
            {
                Products = await _context.Products
                    .Include(p => p.ProductDepartments)
                        .ThenInclude(pd => pd.Department)
                    .ToListAsync(),
                Departments = await _context.Departments.ToListAsync()
            };

            TempData["DbConn"] = _context.Database.GetDbConnection().ConnectionString;

            return View(viewModel);
        }

        // 🔹 Ürün ekleme (GET)
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = _context.ProductCats
                .Select(c => new SelectListItem
                {
                    Value = c.ProductCatId.ToString(),
                    Text = c.CategoryName
                })
                .ToList();

            return View();
        }

        // 🔹 Ürün ekleme (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = new SelectList(_context.ProductCats.ToList(), "ProductCatId", "CategoryName", product.ProductCatId);
            return View(product);
        }

        // 🔹 Checkbox ile durum güncelleme (Ajax)
        [HttpPost]
        public async Task<IActionResult> UpdateStatus([FromBody] StatusUpdateDto dto)
        {
            int departmentId = dto.Sube switch
            {
                "A" when dto.Sutun == 1 => 1,
                "A" when dto.Sutun == 2 => 2,
                "B" when dto.Sutun == 1 => 3,
                "B" when dto.Sutun == 2 => 4,
                _ => 0
            };

            if (departmentId == 0)
                return Json(new { success = false, message = "Geçersiz şube/sütun" });

            var existing = await _context.ProductDepartments
                .FirstOrDefaultAsync(x => x.ProductId == dto.ProductId && x.DepartmentId == departmentId);

            if (dto.Durum)
            {
                if (existing == null)
                {
                    _context.ProductDepartments.Add(new ProductDepartment
                    {
                        ProductId = dto.ProductId,
                        DepartmentId = departmentId,
                        IsActive = true
                    });
                }
                else
                {
                    existing.IsActive = true;
                }
            }
            else
            {
                if (existing != null)
                {
                    existing.IsActive = false;
                }
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // 🔹 Ürün silme (Ajax)
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductDepartments)
                .Include(p => p.StockRows)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return Json(new { success = false, message = "Ürün bulunamadı." });

            if (product.ProductDepartments != null && product.ProductDepartments.Any())
                _context.ProductDepartments.RemoveRange(product.ProductDepartments);

            if (product.StockRows != null && product.StockRows.Any())
                _context.StocksRow.RemoveRange(product.StockRows);

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Ürün başarıyla silindi." });
        }

        // 🔹 Enter veya buton ile stok sayımı kaydet
        [HttpPost]
        public async Task<IActionResult> CheckStock(double countedQuantity, int productId)
        {
            var systemStock = await _context.StocksRow
                .Where(s => s.ProductId == productId)
                .SumAsync(s => (double?)s.StockIn - (double?)s.StockOut) ?? 0;

            var difference = countedQuantity - systemStock;

            // StockCheck ekle
            var check = new StockCheck
            {
                ProductId = productId,
                CountedQuantity = countedQuantity,
                CreatedBy = "Admin"
            };
            _context.StockChecks.Add(check);

            // Fark varsa StocksRow ekle
            if (difference != 0)
            {
                _context.StocksRow.Add(new StockRow
                {
                    ProductId = productId,
                    StockIn = (float)(difference > 0 ? difference : 0),
                    StockOut = (float)(difference < 0 ? Math.Abs(difference) : 0),
                    ProcessDate = DateTime.Now,
                    ProcessType = "Stok Sayım Düzeltme",
                    Note = "Fiziksel sayım sonucu düzeltme",
                    CreatedBy = "Admin"
                });
            }

            await _context.SaveChangesAsync();

            return Json(new { systemStock, countedQuantity, difference });
        }

        // 🔹 DTO’lar
        public class StatusUpdateDto
        {
            public int ProductId { get; set; }
            public int Sutun { get; set; }
            public string Sube { get; set; } = string.Empty;
            public bool Durum { get; set; }
        }
    }
}

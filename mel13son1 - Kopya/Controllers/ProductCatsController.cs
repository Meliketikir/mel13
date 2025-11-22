using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using mel13.Data;

namespace mel13.Controllers
{
    public class ProductCatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductCatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ProductCats
        public async Task<IActionResult> Index()
        {
            return View(await _context.ProductCats.ToListAsync());
        }

        // GET: ProductCats/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productCat = await _context.ProductCats
                .FirstOrDefaultAsync(m => m.ProductCatId == id);
            if (productCat == null)
            {
                return NotFound();
            }

            return View(productCat);
        }

        // GET: ProductCats/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ProductCats/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductCatId,CategoryName")] ProductCat productCat)
        {
            if (ModelState.IsValid)
            {
                _context.Add(productCat);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(productCat);
        }

        // GET: ProductCats/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productCat = await _context.ProductCats.FindAsync(id);
            if (productCat == null)
            {
                return NotFound();
            }
            return View(productCat);
        }

        // POST: ProductCats/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductCatId,CategoryName")] ProductCat productCat)
        {
            if (id != productCat.ProductCatId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(productCat);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductCatExists(productCat.ProductCatId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(productCat);
        }

        // GET: ProductCats/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productCat = await _context.ProductCats
                .FirstOrDefaultAsync(m => m.ProductCatId == id);
            if (productCat == null)
            {
                return NotFound();
            }

            return View(productCat);
        }

        // POST: ProductCats/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var productCat = await _context.ProductCats.FindAsync(id);
            if (productCat != null)
            {
                _context.ProductCats.Remove(productCat);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductCatExists(int id)
        {
            return _context.ProductCats.Any(e => e.ProductCatId == id);
        }
    }
}

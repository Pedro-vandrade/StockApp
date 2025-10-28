using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StockApp.Data;
using StockApp.Models;

namespace StockApp.Controllers
{
    public class SalesItemsController : Controller
    {
        private readonly StockAppContext _context;

        public SalesItemsController(StockAppContext context)
        {
            _context = context;
        }

        // GET: SalesItems
        public async Task<IActionResult> Index()
        {
              return _context.SalesItem != null ? 
                          View(await _context.SalesItem.ToListAsync()) :
                          Problem("Entity set 'StockAppContext.SalesItem'  is null.");
        }

        // GET: SalesItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.SalesItem == null)
            {
                return NotFound();
            }

            var salesItem = await _context.SalesItem
                .FirstOrDefaultAsync(m => m.Id == id);
            if (salesItem == null)
            {
                return NotFound();
            }

            return View(salesItem);
        }

        // GET: SalesItems/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SalesItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Quantity,SalesPrice,SalesId,ProductId")] SalesItem salesItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(salesItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(salesItem);
        }

        // GET: SalesItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.SalesItem == null)
            {
                return NotFound();
            }

            var salesItem = await _context.SalesItem.FindAsync(id);
            if (salesItem == null)
            {
                return NotFound();
            }
            return View(salesItem);
        }

        // POST: SalesItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Quantity,SalesPrice,SalesId,ProductId")] SalesItem salesItem)
        {
            if (id != salesItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(salesItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SalesItemExists(salesItem.Id))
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
            return View(salesItem);
        }

        // GET: SalesItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.SalesItem == null)
            {
                return NotFound();
            }

            var salesItem = await _context.SalesItem
                .FirstOrDefaultAsync(m => m.Id == id);
            if (salesItem == null)
            {
                return NotFound();
            }

            return View(salesItem);
        }

        // POST: SalesItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.SalesItem == null)
            {
                return Problem("Entity set 'StockAppContext.SalesItem'  is null.");
            }
            var salesItem = await _context.SalesItem.FindAsync(id);
            if (salesItem != null)
            {
                _context.SalesItem.Remove(salesItem);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SalesItemExists(int id)
        {
          return (_context.SalesItem?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}

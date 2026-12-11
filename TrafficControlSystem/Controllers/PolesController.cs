using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrafficControlSystem.Models;

namespace TrafficControlSystem.Controllers
{
    public class PolesController : Controller
    {
        private readonly TrafficControlDbContext _context;

        public PolesController(TrafficControlDbContext context)
        {
            _context = context;
        }

        // GET: Poles
        public async Task<IActionResult> Index()
        {
            var trafficControlDbContext = _context.Poles.Include(p => p.Region);
            return View(await trafficControlDbContext.ToListAsync());
        }

        // GET: Poles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pole = await _context.Poles
                .Include(p => p.Region)
                .FirstOrDefaultAsync(m => m.PoleId == id);
            if (pole == null)
            {
                return NotFound();
            }

            return View(pole);
        }

        // GET: Poles/Create
        public IActionResult Create()
        {
            ViewData["RegionId"] = new SelectList(_context.Regions, "RegionId", "RegionId");
            return View();
        }

        // POST: Poles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PoleId,UniquePoleNumber,RegionId,Status")] Pole pole)
        {
            ModelState.Remove("Region"); // Prevents validation failure on navigation property

            if (ModelState.IsValid)
            {
                _context.Add(pole);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["RegionId"] = new SelectList(_context.Regions, "RegionId", "RegionId", pole.RegionId);
            return View(pole);
        }


        // GET: Poles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pole = await _context.Poles.FindAsync(id);
            if (pole == null)
            {
                return NotFound();
            }
            ViewData["RegionId"] = new SelectList(_context.Regions, "RegionId", "RegionId", pole.RegionId);
            return View(pole);
        }

        // POST: Poles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PoleId,UniquePoleNumber,RegionId,Status")] Pole pole)
        {
            if (id != pole.PoleId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pole);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PoleExists(pole.PoleId))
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
            ViewData["RegionId"] = new SelectList(_context.Regions, "RegionId", "RegionId", pole.RegionId);
            return View(pole);
        }

        // GET: Poles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pole = await _context.Poles
                .Include(p => p.Region)
                .FirstOrDefaultAsync(m => m.PoleId == id);
            if (pole == null)
            {
                return NotFound();
            }

            return View(pole);
        }

        // POST: Poles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pole = await _context.Poles.FindAsync(id);
            if (pole != null)
            {
                _context.Poles.Remove(pole);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PoleExists(int id)
        {
            return _context.Poles.Any(e => e.PoleId == id);
        }
    }
}

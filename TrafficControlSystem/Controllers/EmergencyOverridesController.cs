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
    public class EmergencyOverridesController : Controller
    {
        private readonly TrafficControlDbContext _context;

        public EmergencyOverridesController(TrafficControlDbContext context)
        {
            _context = context;
        }

        // GET: EmergencyOverrides
        public async Task<IActionResult> Index()
        {
            var trafficControlDbContext = _context.EmergencyOverrides.Include(e => e.Pole).Include(e => e.Route).Include(e => e.TriggeredByUser);
            return View(await trafficControlDbContext.ToListAsync());
        }

        // GET: EmergencyOverrides/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var emergencyOverride = await _context.EmergencyOverrides
                .Include(e => e.Pole)
                .Include(e => e.Route)
                .Include(e => e.TriggeredByUser)
                .FirstOrDefaultAsync(m => m.OverrideId == id);
            if (emergencyOverride == null)
            {
                return NotFound();
            }

            return View(emergencyOverride);
        }

        // GET: EmergencyOverrides/Create
        public IActionResult Create()
        {
            ViewData["PoleId"] = new SelectList(_context.Poles, "PoleId", "PoleId");
            ViewData["RouteId"] = new SelectList(_context.TrafficRoutes, "RouteId", "RouteId");
            ViewData["TriggeredByUserId"] = new SelectList(_context.Users, "UserId", "UserId");
            return View();
        }

        // POST: EmergencyOverrides/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OverrideId,PoleId,RouteId,EmergencyType,StartTime,EndTime,TriggeredByUserId")] EmergencyOverride emergencyOverride)
        {
            if (ModelState.IsValid)
            {
                _context.Add(emergencyOverride);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PoleId"] = new SelectList(_context.Poles, "PoleId", "PoleId", emergencyOverride.PoleId);
            ViewData["RouteId"] = new SelectList(_context.TrafficRoutes, "RouteId", "RouteId", emergencyOverride.RouteId);
            ViewData["TriggeredByUserId"] = new SelectList(_context.Users, "UserId", "UserId", emergencyOverride.TriggeredByUserId);
            return View(emergencyOverride);
        }

        // GET: EmergencyOverrides/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var emergencyOverride = await _context.EmergencyOverrides.FindAsync(id);
            if (emergencyOverride == null)
            {
                return NotFound();
            }
            ViewData["PoleId"] = new SelectList(_context.Poles, "PoleId", "PoleId", emergencyOverride.PoleId);
            ViewData["RouteId"] = new SelectList(_context.TrafficRoutes, "RouteId", "RouteId", emergencyOverride.RouteId);
            ViewData["TriggeredByUserId"] = new SelectList(_context.Users, "UserId", "UserId", emergencyOverride.TriggeredByUserId);
            return View(emergencyOverride);
        }

        // POST: EmergencyOverrides/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OverrideId,PoleId,RouteId,EmergencyType,StartTime,EndTime,TriggeredByUserId")] EmergencyOverride emergencyOverride)
        {
            if (id != emergencyOverride.OverrideId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(emergencyOverride);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmergencyOverrideExists(emergencyOverride.OverrideId))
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
            ViewData["PoleId"] = new SelectList(_context.Poles, "PoleId", "PoleId", emergencyOverride.PoleId);
            ViewData["RouteId"] = new SelectList(_context.TrafficRoutes, "RouteId", "RouteId", emergencyOverride.RouteId);
            ViewData["TriggeredByUserId"] = new SelectList(_context.Users, "UserId", "UserId", emergencyOverride.TriggeredByUserId);
            return View(emergencyOverride);
        }

        // GET: EmergencyOverrides/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var emergencyOverride = await _context.EmergencyOverrides
                .Include(e => e.Pole)
                .Include(e => e.Route)
                .Include(e => e.TriggeredByUser)
                .FirstOrDefaultAsync(m => m.OverrideId == id);
            if (emergencyOverride == null)
            {
                return NotFound();
            }

            return View(emergencyOverride);
        }

        // POST: EmergencyOverrides/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var emergencyOverride = await _context.EmergencyOverrides.FindAsync(id);
            if (emergencyOverride != null)
            {
                _context.EmergencyOverrides.Remove(emergencyOverride);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmergencyOverrideExists(int id)
        {
            return _context.EmergencyOverrides.Any(e => e.OverrideId == id);
        }
    }
}

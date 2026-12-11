using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrafficControlSystem.Data;
using TrafficControlSystem.Models;

namespace TrafficControlSystem.Controllers
{
    public class TrafficRoutesController : Controller
    {
        private readonly TrafficControlDbContext _context;
        private readonly RouteRegionRepository _regionRepository;


        public TrafficRoutesController(TrafficControlDbContext context, RouteRegionRepository regionRepository)
        {
            _context = context;
           _regionRepository = regionRepository;
        }

        // GET: TrafficRoutes
        public async Task<IActionResult> Index()
        {
            var trafficControlDbContext = _context.TrafficRoutes.Include(t => t.Region);
            return View(await trafficControlDbContext.ToListAsync());
        }

        // GET: TrafficRoutes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trafficRoute = await _context.TrafficRoutes
                .Include(t => t.Region)
                .FirstOrDefaultAsync(m => m.RouteId == id);
            if (trafficRoute == null)
            {
                return NotFound();
            }

            return View(trafficRoute);
        }

        
        public async Task<ActionResult<List<RegionByRouteDTO>>> GetRegionByRoute()
        {
            var regionsByRoute = await _regionRepository.GetRegionByRoute();

            if (regionsByRoute == null || regionsByRoute.Count == 0)
            {
                return NotFound("No routes found for regions.");
            }

            return View(regionsByRoute);
        }


        // GET: TrafficRoutes/Create
        public IActionResult Create()
        {
            ViewData["RegionId"] = new SelectList(_context.Regions, "RegionId", "RegionId");
            return View();
        }

        // POST: TrafficRoutes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RouteId,RouteName,StartingPoint,EndingPoint,RegionId")] TrafficRoute trafficRoute)
        {
            if (ModelState.IsValid)
            {
                _context.Add(trafficRoute);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["RegionId"] = new SelectList(_context.Regions, "RegionId", "RegionId", trafficRoute.RegionId);
            return View(trafficRoute);
        }

        // GET: TrafficRoutes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trafficRoute = await _context.TrafficRoutes.FindAsync(id);
            if (trafficRoute == null)
            {
                return NotFound();
            }
            ViewData["RegionId"] = new SelectList(_context.Regions, "RegionId", "RegionId", trafficRoute.RegionId);
            return View(trafficRoute);
        }

        // POST: TrafficRoutes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RouteId,RouteName,StartingPoint,EndingPoint,RegionId")] TrafficRoute trafficRoute)
        {
            if (id != trafficRoute.RouteId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trafficRoute);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TrafficRouteExists(trafficRoute.RouteId))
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
            ViewData["RegionId"] = new SelectList(_context.Regions, "RegionId", "RegionId", trafficRoute.RegionId);
            return View(trafficRoute);
        }

        // GET: TrafficRoutes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trafficRoute = await _context.TrafficRoutes
                .Include(t => t.Region)
                .FirstOrDefaultAsync(m => m.RouteId == id);
            if (trafficRoute == null)
            {
                return NotFound();
            }

            return View(trafficRoute);
        }

        // POST: TrafficRoutes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trafficRoute = await _context.TrafficRoutes.FindAsync(id);
            if (trafficRoute != null)
            {
                _context.TrafficRoutes.Remove(trafficRoute);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TrafficRouteExists(int id)
        {
            return _context.TrafficRoutes.Any(e => e.RouteId == id);
        }
    }
}

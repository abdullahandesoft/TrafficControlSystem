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
    public class TrafficLogsController : Controller
    {
        private readonly TrafficControlDbContext _context;

        public TrafficLogsController(TrafficControlDbContext context)
        {
            _context = context;
        }

        // GET: TrafficLogs
        public async Task<IActionResult> Index()
        {
            var trafficControlDbContext = _context.TrafficLogs.Include(t => t.Camera).Include(t => t.Pole);
            return View(await trafficControlDbContext.ToListAsync());
        }

        // GET: TrafficLogs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trafficLog = await _context.TrafficLogs
                .Include(t => t.Camera)
                .Include(t => t.Pole)
                .FirstOrDefaultAsync(m => m.LogId == id);
            if (trafficLog == null)
            {
                return NotFound();
            }

            return View(trafficLog);
        }

        // GET: TrafficLogs/Create
        public IActionResult Create()
        {
            ViewData["CameraId"] = new SelectList(_context.Cameras, "CameraId", "CameraId");
            ViewData["PoleId"] = new SelectList(_context.Poles, "PoleId", "PoleId");
            return View();
        }

        // POST: TrafficLogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LogId,PoleId,CameraId,RecordedDate,RecordedTime,VehicleCount,HeavyVehicleCount,CongestionLevel")] TrafficLog trafficLog)
        {
            if (ModelState.IsValid)
            {
                _context.Add(trafficLog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CameraId"] = new SelectList(_context.Cameras, "CameraId", "CameraId", trafficLog.CameraId);
            ViewData["PoleId"] = new SelectList(_context.Poles, "PoleId", "PoleId", trafficLog.PoleId);
            return View(trafficLog);
        }

        // GET: TrafficLogs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trafficLog = await _context.TrafficLogs.FindAsync(id);
            if (trafficLog == null)
            {
                return NotFound();
            }
            ViewData["CameraId"] = new SelectList(_context.Cameras, "CameraId", "CameraId", trafficLog.CameraId);
            ViewData["PoleId"] = new SelectList(_context.Poles, "PoleId", "PoleId", trafficLog.PoleId);
            return View(trafficLog);
        }

        // POST: TrafficLogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LogId,PoleId,CameraId,RecordedDate,RecordedTime,VehicleCount,HeavyVehicleCount,CongestionLevel")] TrafficLog trafficLog)
        {
            if (id != trafficLog.LogId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trafficLog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TrafficLogExists(trafficLog.LogId))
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
            ViewData["CameraId"] = new SelectList(_context.Cameras, "CameraId", "CameraId", trafficLog.CameraId);
            ViewData["PoleId"] = new SelectList(_context.Poles, "PoleId", "PoleId", trafficLog.PoleId);
            return View(trafficLog);
        }

        // GET: TrafficLogs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trafficLog = await _context.TrafficLogs
                .Include(t => t.Camera)
                .Include(t => t.Pole)
                .FirstOrDefaultAsync(m => m.LogId == id);
            if (trafficLog == null)
            {
                return NotFound();
            }

            return View(trafficLog);
        }

        // POST: TrafficLogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trafficLog = await _context.TrafficLogs.FindAsync(id);
            if (trafficLog != null)
            {
                _context.TrafficLogs.Remove(trafficLog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TrafficLogExists(int id)
        {
            return _context.TrafficLogs.Any(e => e.LogId == id);
        }
    }
}

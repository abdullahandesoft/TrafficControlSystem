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
    public class ChallansController : Controller
    {
        private readonly TrafficControlDbContext _context;

        public ChallansController(TrafficControlDbContext context)
        {
            _context = context;
        }

        // GET: Challans
        public async Task<IActionResult> Index()
        {
            var trafficControlDbContext = _context.Challans.Include(c => c.Camera).Include(c => c.Pole);
            return View(await trafficControlDbContext.ToListAsync());
        }

        // GET: Challans/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var challan = await _context.Challans
                .Include(c => c.Camera)
                .Include(c => c.Pole)
                .FirstOrDefaultAsync(m => m.ChallanId == id);
            if (challan == null)
            {
                return NotFound();
            }

            return View(challan);
        }

        // GET: Challans/Create
        public IActionResult Create()
        {
            ViewData["CameraId"] = new SelectList(_context.Cameras, "CameraId", "CameraId");
            ViewData["PoleId"] = new SelectList(_context.Poles, "PoleId", "PoleId");
            return View();
        }

        // POST: Challans/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ChallanId,ChallanNumber,PoleId,CameraId,VehiclePlateNo,IsHeavyVehicle,ViolationType,FineAmount,IssuedAt,PaymentStatus")] Challan challan)
        {
            if (ModelState.IsValid)
            {
                _context.Add(challan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CameraId"] = new SelectList(_context.Cameras, "CameraId", "CameraId", challan.CameraId);
            ViewData["PoleId"] = new SelectList(_context.Poles, "PoleId", "PoleId", challan.PoleId);
            return View(challan);
        }

        // GET: Challans/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var challan = await _context.Challans.FindAsync(id);
            if (challan == null)
            {
                return NotFound();
            }
            ViewData["CameraId"] = new SelectList(_context.Cameras, "CameraId", "CameraId", challan.CameraId);
            ViewData["PoleId"] = new SelectList(_context.Poles, "PoleId", "PoleId", challan.PoleId);
            return View(challan);
        }

        // POST: Challans/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ChallanId,ChallanNumber,PoleId,CameraId,VehiclePlateNo,IsHeavyVehicle,ViolationType,FineAmount,IssuedAt,PaymentStatus")] Challan challan)
        {
            if (id != challan.ChallanId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(challan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChallanExists(challan.ChallanId))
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
            ViewData["CameraId"] = new SelectList(_context.Cameras, "CameraId", "CameraId", challan.CameraId);
            ViewData["PoleId"] = new SelectList(_context.Poles, "PoleId", "PoleId", challan.PoleId);
            return View(challan);
        }

        // GET: Challans/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var challan = await _context.Challans
                .Include(c => c.Camera)
                .Include(c => c.Pole)
                .FirstOrDefaultAsync(m => m.ChallanId == id);
            if (challan == null)
            {
                return NotFound();
            }

            return View(challan);
        }

        // POST: Challans/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var challan = await _context.Challans.FindAsync(id);
            if (challan != null)
            {
                _context.Challans.Remove(challan);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChallanExists(int id)
        {
            return _context.Challans.Any(e => e.ChallanId == id);
        }
    }
}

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
    public class ApiClientsController : Controller
    {
        private readonly TrafficControlDbContext _context;

        public ApiClientsController(TrafficControlDbContext context)
        {
            _context = context;
        }

        // GET: ApiClients
        public async Task<IActionResult> Index()
        {
            return View(await _context.ApiClients.ToListAsync());
        }

        // GET: ApiClients/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var apiClient = await _context.ApiClients
                .FirstOrDefaultAsync(m => m.ClientId == id);
            if (apiClient == null)
            {
                return NotFound();
            }

            return View(apiClient);
        }

        // GET: ApiClients/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ApiClients/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClientId,AppName,ApiKey,RateLimitPerMin,IsActive")] ApiClient apiClient)
        {
            if (ModelState.IsValid)
            {
                _context.Add(apiClient);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(apiClient);
        }

        // GET: ApiClients/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var apiClient = await _context.ApiClients.FindAsync(id);
            if (apiClient == null)
            {
                return NotFound();
            }
            return View(apiClient);
        }

        // POST: ApiClients/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClientId,AppName,ApiKey,RateLimitPerMin,IsActive")] ApiClient apiClient)
        {
            if (id != apiClient.ClientId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(apiClient);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ApiClientExists(apiClient.ClientId))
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
            return View(apiClient);
        }

        // GET: ApiClients/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var apiClient = await _context.ApiClients
                .FirstOrDefaultAsync(m => m.ClientId == id);
            if (apiClient == null)
            {
                return NotFound();
            }

            return View(apiClient);
        }

        // POST: ApiClients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var apiClient = await _context.ApiClients.FindAsync(id);
            if (apiClient != null)
            {
                _context.ApiClients.Remove(apiClient);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ApiClientExists(int id)
        {
            return _context.ApiClients.Any(e => e.ClientId == id);
        }
    }
}

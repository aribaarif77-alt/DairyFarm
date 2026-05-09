using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DairyFarm.Models;

namespace DairyFarm.Controllers
{
    public class PregnancyHistoriesController : Controller
    {
        private readonly DairyFarmContext _context;

        public PregnancyHistoriesController(DairyFarmContext context)
        {
            _context = context;
        }

        // GET: PregnancyHistories
        public async Task<IActionResult> Index()
        {
            var dairyFarmContext = _context.PregnancyHistories.Include(p => p.Animal);
            return View(await dairyFarmContext.ToListAsync());
        }

        // GET: PregnancyHistories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pregnancyHistory = await _context.PregnancyHistories
                .Include(p => p.Animal)
                .FirstOrDefaultAsync(m => m.PregnancyId == id);
            if (pregnancyHistory == null)
            {
                return NotFound();
            }

            return View(pregnancyHistory);
        }

        // GET: PregnancyHistories/Create
        public IActionResult Create()
        {
            ViewData["AnimalId"] = new SelectList(_context.Animals, "AnimalId", "AnimalId");
            return View();
        }

        // POST: PregnancyHistories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PregnancyId,AnimalId,PregnancyStartDate,PregnancyEndDate,Outcome,OffspringCount")] PregnancyHistory pregnancyHistory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pregnancyHistory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AnimalId"] = new SelectList(_context.Animals, "AnimalId", "AnimalId", pregnancyHistory.AnimalId);
            return View(pregnancyHistory);
        }

        // GET: PregnancyHistories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pregnancyHistory = await _context.PregnancyHistories.FindAsync(id);
            if (pregnancyHistory == null)
            {
                return NotFound();
            }
            ViewData["AnimalId"] = new SelectList(_context.Animals, "AnimalId", "AnimalId", pregnancyHistory.AnimalId);
            return View(pregnancyHistory);
        }

        // POST: PregnancyHistories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PregnancyId,AnimalId,PregnancyStartDate,PregnancyEndDate,Outcome,OffspringCount")] PregnancyHistory pregnancyHistory)
        {
            if (id != pregnancyHistory.PregnancyId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pregnancyHistory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PregnancyHistoryExists(pregnancyHistory.PregnancyId))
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
            ViewData["AnimalId"] = new SelectList(_context.Animals, "AnimalId", "AnimalId", pregnancyHistory.AnimalId);
            return View(pregnancyHistory);
        }

        // GET: PregnancyHistories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pregnancyHistory = await _context.PregnancyHistories
                .Include(p => p.Animal)
                .FirstOrDefaultAsync(m => m.PregnancyId == id);
            if (pregnancyHistory == null)
            {
                return NotFound();
            }

            return View(pregnancyHistory);
        }

        // POST: PregnancyHistories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pregnancyHistory = await _context.PregnancyHistories.FindAsync(id);
            if (pregnancyHistory != null)
            {
                _context.PregnancyHistories.Remove(pregnancyHistory);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PregnancyHistoryExists(int id)
        {
            return _context.PregnancyHistories.Any(e => e.PregnancyId == id);
        }
    }
}

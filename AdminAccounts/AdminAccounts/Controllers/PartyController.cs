using AdminAccounts.Attribute;
using AdminAccounts.Data;
using AdminAccounts.Helpers;
using AdminAccounts.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdminAccounts.Controllers
{
    [SessionAuthorize]
    public class PartyController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public PartyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Party
        [AccessAuthorize("9c0d1e2f-3a4b-5c6d-7e8f-210394856f32")]
        public async Task<IActionResult> Index()
        {
            var departmentId = GetRequiredDepartmentId();
            return View(await _context.Parties
                .Where(c => c.IsActive && c.DepartmentId == departmentId)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync());
        }

        // GET: Party/Details/5
        [AccessAuthorize("3c4d5e6f-7a8b-9c0d-1e2f-65473829a376")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var partyMaster = await _context.Parties
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (partyMaster == null)
            {
                return NotFound();
            }

            return View(partyMaster);
        }

        // GET: Party/Create
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-321405967043")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Party/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-321405967043")]
        public async Task<IActionResult> Create([Bind("PartyName,Address,Contact,Email,OpeningBalance,Id")] PartyMaster partyMaster)
        {
            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var exists = await _context.Parties.AnyAsync(x => x.PartyName == partyMaster.PartyName && x.DepartmentId == departmentId);
                if (exists)
                {
                    ModelState.AddModelError("PartyName", "This Party Name already exists.");
                    return View(partyMaster);
                }
                partyMaster.DepartmentId = departmentId;
                partyMaster.CurrentBalance = partyMaster.OpeningBalance;
                _context.Add(partyMaster);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(partyMaster);
        }

        // GET: Party/Edit/5
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-432516078154")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var partyMaster = await _context.Parties.FirstOrDefaultAsync(p => p.Id == id && p.DepartmentId == departmentId);
            if (partyMaster == null)
            {
                return NotFound();
            }
            return View(partyMaster);
        }

        // POST: Party/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-432516078154")]
        public async Task<IActionResult> Edit(int id, [Bind("PartyName,Address,Contact,Email,Id")] PartyMaster partyMaster)
        {
            if (id != partyMaster.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var exists = await _context.Parties.AnyAsync(x => x.PartyName == partyMaster.PartyName && x.Id != id && x.DepartmentId == departmentId);
                if (exists)
                {
                    ModelState.AddModelError("PartyName", "This Party Name already exists.");
                    return View(partyMaster);
                }

                var existingParty = await _context.Parties.FirstOrDefaultAsync(p => p.Id == id && p.DepartmentId == departmentId);
                if (existingParty == null) return NotFound();

                existingParty.PartyName = partyMaster.PartyName;
                existingParty.Address = partyMaster.Address;
                existingParty.Contact = partyMaster.Contact;
                existingParty.Email = partyMaster.Email;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(partyMaster);
        }

        // GET: Party/Delete/5
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-543627189265")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var partyMaster = await _context.Parties
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (partyMaster == null)
            {
                return NotFound();
            }

            return View(partyMaster);
        }

        // POST: Party/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-543627189265")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            var partyMaster = await _context.Parties.FirstOrDefaultAsync(p => p.Id == id && p.DepartmentId == departmentId);
            if (partyMaster != null)
            {
                _context.Parties.Remove(partyMaster);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PartyMasterExists(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            return _context.Parties.Any(e => e.Id == id && e.DepartmentId == departmentId);
        }
    }
}

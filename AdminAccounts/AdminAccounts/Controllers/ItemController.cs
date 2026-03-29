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
    public class ItemController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public ItemController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Item
        [AccessAuthorize("d44e782d-1149-43a9-a78d-69e1c1df7c40")]
        public async Task<IActionResult> Index()
        {
            var departmentId = GetRequiredDepartmentId();
            return View(await _context.Itemes
                .Where(c => c.IsActive && c.DepartmentId == departmentId)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync());
        }

        // GET: Item/Details/5
        [AccessAuthorize("823b1c90-4e56-7a81-9b23-10928374ba21")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var ItemMaster = await _context.Itemes
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (ItemMaster == null)
            {
                return NotFound();
            }

            return View(ItemMaster);
        }

        // GET: Item/Create
        [AccessAuthorize("901235b9-1d2a-45c1-840d-d41c107f9c8d")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Item/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("901235b9-1d2a-45c1-840d-d41c107f9c8d")]
        public async Task<IActionResult> Create([Bind("ItemName,Description,Id")] ItemMaster ItemMaster)
        {
            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var exists = await _context.Itemes.AnyAsync(x => x.ItemName == ItemMaster.ItemName && x.DepartmentId == departmentId);
                if (exists)
                {
                    ModelState.AddModelError("ItemName", "This Item Name already exists.");
                    return View(ItemMaster);
                }
                ItemMaster.DepartmentId = departmentId;
                _context.Add(ItemMaster);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ItemMaster);
        }

        // GET: Item/Edit/5
        [AccessAuthorize("5b8a1c92-3a21-4d10-9c12-3210984120aa")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var ItemMaster = await _context.Itemes.FirstOrDefaultAsync(i => i.Id == id && i.DepartmentId == departmentId);
            if (ItemMaster == null)
            {
                return NotFound();
            }
            return View(ItemMaster);
        }

        // POST: Item/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("5b8a1c92-3a21-4d10-9c12-3210984120aa")]
        public async Task<IActionResult> Edit(int id, [Bind("ItemName,Description,Id")] ItemMaster ItemMaster)
        {
            if (id != ItemMaster.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var exists = await _context.Itemes.AnyAsync(x => x.ItemName == ItemMaster.ItemName && x.Id != id && x.DepartmentId == departmentId);
                if (exists)
                {
                    ModelState.AddModelError("ItemName", "This Item Name already exists.");
                    return View(ItemMaster);
                }

                var existingItem = await _context.Itemes.FirstOrDefaultAsync(i => i.Id == id && i.DepartmentId == departmentId);
                if (existingItem == null) return NotFound();

                existingItem.ItemName = ItemMaster.ItemName;
                existingItem.Description = ItemMaster.Description;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ItemMaster);
        }

        // GET: Item/Delete/5
        [AccessAuthorize("3d8a9b1c-2d34-4b51-89a1-52389012cd23")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var ItemMaster = await _context.Itemes
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (ItemMaster == null)
            {
                return NotFound();
            }

            return View(ItemMaster);
        }

        // POST: Item/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("3d8a9b1c-2d34-4b51-89a1-52389012cd23")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            var ItemMaster = await _context.Itemes.FirstOrDefaultAsync(i => i.Id == id && i.DepartmentId == departmentId);
            if (ItemMaster != null)
            {
                _context.Itemes.Remove(ItemMaster);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ItemMasterExists(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            return _context.Itemes.Any(e => e.Id == id && e.DepartmentId == departmentId);
        }
    }
}

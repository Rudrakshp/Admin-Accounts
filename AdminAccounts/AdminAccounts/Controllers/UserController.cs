using AdminAccounts.Attribute;
using AdminAccounts.Data;
using AdminAccounts.Helpers;
using AdminAccounts.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NuGet.Versioning;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdminAccounts.Controllers
{
    [SessionAuthorize]
    public class UserController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: User
        [AccessAuthorize("9c0d1e2f-3a4b-5c6d-7e8f-210394850932")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Users
                .OrderByDescending(u => u.CreatedDate).Where(u => IsAdmin() || u.Role != "admin")
                .ToListAsync());
        }

        // GET: User/Details/5
        [AccessAuthorize("3c4d5e6f-7a8b-9c0d-1e2f-654738294d76")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: User/Create
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-321405961a43")]
        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        // POST: User/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-321405961a43")]
        public async Task<IActionResult> Create([Bind("Username,Password,FullName,DepartmentId,Email,Id,IsActive")] User user)
        {
            LoadDropdowns();
            if (ModelState.IsValid)
            {
                user.Role = "user";
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: User/Edit/5
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-432516072b54")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            LoadDropdowns();
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // POST: User/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-432516072b54")]
        public async Task<IActionResult> Edit(int id, [Bind("Username,Password,FullName,DepartmentId,Email,Id,IsActive")] User user)
        {
            if (id != user.Id)
            {
                return NotFound();
            }

            LoadDropdowns();
            if (ModelState.IsValid)
            {
                var existingUser = await _context.Users.FindAsync(id);
                if (existingUser == null) return NotFound();

                existingUser.Username = user.Username;
                existingUser.Password = user.Password;
                existingUser.FullName = user.FullName;
                existingUser.DepartmentId = user.DepartmentId;
                existingUser.Email = user.Email;
                if (existingUser.Role == "user")
                {
                    existingUser.IsActive = user.IsActive;
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: User/Delete/5
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-543627183c65")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: User/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-543627183c65")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.Where(u => u.Role != "admin" && u.Id == id).FirstOrDefaultAsync();
            if (user != null)
            {
                _context.Users.Remove(user);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }

        private void LoadDropdowns()
        {
            ViewData["DepartmentId"] = new SelectList(_context.Departments.Where(c => c.IsActive), "Id", "DepartmentName");
        }


        [AccessAuthorize("9c0d1e2f-6e13-4238-b22f-109283742a21")]
        public IActionResult Access(int id)
        {

            //var menus = _context.MenuMasters.ToList();

            var menus = _context.Menus
                .Where(m =>
                    m.IsActive == true
                    && (m.Is_Only_For_Admin == false)
                    && (m.Is_Only_For_Super_Admin == false)
                )
                .ToList();
            var hierarchy = GetMenuHierarchy(menus);
            var existingPermissions = _context.UserMenuRelation
                .Where(p => p.User_ID == id)
                .Select(p => p.Menu_ID)
                .ToList();

            //// Convert to jsTree nodes
            //var treeNodes = hierarchy.Select(m => new JsTreeNode
            //{
            //    id = m.Menu_ID.ToString(),
            //    parent = m.Parent_Menu_ID == null ? "#" : m.Parent_Menu_ID.ToString(),
            //    text = m.Menu_Name,
            //    state = new NodeState { selected = existingPermissions.Contains(m.Menu_ID) }
            //}).ToList();
            // Build nested treeData
            var treeNodes = BuildTree(hierarchy, null, existingPermissions);

            ViewBag.UserId = id;
            return View(treeNodes);
        }

        [HttpPost]
        [AccessAuthorize("9c0d1e2f-6e13-4238-b22f-109283742a21")]
        public IActionResult Access(int userId, string selectedMenus)
        {
            var menuIds = (selectedMenus ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList();

            var oldPermissions = _context.UserMenuRelation
                .Where(p => p.User_ID == userId)
                .ToList();

            var oldMenuIds = oldPermissions.Select(p => p.Menu_ID).ToList();

            // 1. Find menus to add (new ones not in old list)
            var menusToAdd = menuIds.Except(oldMenuIds).ToList();

            foreach (var menuId in menusToAdd)
            {
                _context.UserMenuRelation.Add(new UserMenuRelationMaster
                {
                    User_ID = userId,
                    Menu_ID = menuId,
                    CreatedBy = HttpContext.Session.GetString("CurrentUsername"),
                    CreatedDate = DateTimeHelper.GetIndiaStandardTime(),
                    ModifiedBy = HttpContext.Session.GetString("CurrentUsername"),
                    ModifiedDate = DateTimeHelper.GetIndiaStandardTime()
                });
            }

            // 2. Find menus to remove (old ones not in new list)
            var menusToRemove = oldPermissions
                .Where(p => !menuIds.Contains(p.Menu_ID))
                .ToList();

            _context.UserMenuRelation.RemoveRange(menusToRemove);

            // 3. Save
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }


        private List<JsTreeNode> BuildTree(List<MenuViewModel> menus, int? parentId, List<int> existingPermissions)
        {
            return menus
                .Where(m => m.Parent_Menu_ID == parentId)
                .OrderBy(m => m.Order_No)
                .Select(m => new JsTreeNode
                {
                    id = m.Menu_ID.ToString(),
                    text = m.Menu_Name,
                    Menu_Name = m.Menu_Name,
                    Menu_Type = m.Menu_Type,
                    Project_Type = m.Project_Type,
                    Area = m.Area,
                    Controller = m.Controller,
                    Action = m.Action,
                    Route = m.Route,
                    state = new NodeState { selected = existingPermissions.Contains(m.Menu_ID) },
                    children = BuildTree(menus, m.Menu_ID, existingPermissions)
                })
                .ToList();
        }

        // your hierarchy method reused
        private List<MenuViewModel> GetMenuHierarchy(List<MenuMaster> menus, int? parentId = null, string parentPath = "")
        {
            var result = new List<MenuViewModel>();

            var children = menus
                .Where(m => m.Parent_Menu_ID == parentId)
                .OrderBy(m => m.Order_No)
                .ToList();

            foreach (var child in children)
            {
                string currentPath = string.IsNullOrEmpty(parentPath)
                    ? child.Menu_Name
                    : parentPath + " > " + child.Menu_Name;

                result.Add(new MenuViewModel
                {
                    Menu_ID = child.Id,
                    Parent_Menu_ID = child.Parent_Menu_ID,
                    Menu_Name = child.Menu_Name,
                    Menu_Type = child.Menu_Type,
                    Area = child.Area,
                    Controller = child.Controller,
                    Action = child.Action,
                    Route = child.Route,
                    Is_Active = child.IsActive,
                    Menu_Hierarchy = currentPath,
                    Order_No = child.Order_No,
                    Entry_By = child.CreatedBy,
                    Entry_Date = child.CreatedDate,
                    Modified_By = child.ModifiedBy,
                    Modified_Date = child.ModifiedDate
                });

                // Recursive call
                result.AddRange(GetMenuHierarchy(menus, child.Id, currentPath));
            }

            return result;
        }

    }
}

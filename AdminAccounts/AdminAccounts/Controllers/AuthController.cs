using AdminAccounts.Data;
using AdminAccounts.Helpers;
using AdminAccounts.Models;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static QuestPDF.Helpers.Colors;

namespace AdminAccounts.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            HttpContext.Session.Remove("UserId");
            HttpContext.Session.Remove("Username");
            HttpContext.Session.Remove("FullName");
            HttpContext.Session.Remove("UserMenu");
            HttpContext.Session.Remove("UserMenuTree");
            HttpContext.Session.Remove("Role");
            HttpContext.Session.Remove("DepartmentId");
            HttpContext.Session.Remove("LastActivity");
            HttpContext.Session.Clear();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Username and password are required.";
                return View();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

            if (user == null || (password != user.Password))
            {
                ViewBag.Error = "Invalid username or password.";
                return View();
            }
            int Id = user.Id;
            string Role = user.Role;
            bool isAdmin = Role == "admin" || Role == "super admin";
            bool isSuperAdmin = Role == "super admin";
            var menus = _context.Menus
                   .Where(m => m.IsActive == true
                       && (m.Is_Only_For_Admin == isAdmin || isAdmin)
                       && (m.Is_Only_For_Super_Admin == isSuperAdmin || isSuperAdmin)
                   )
                   .ToList();
            var existingPermissions = _context.UserMenuRelation
                .Where(p => p.User_ID == Id)
                .Select(p => p.Menu_ID)
                .ToList();
            if (!isAdmin)
            {
                menus = menus.Where(m => existingPermissions.Contains(m.Id)).ToList();
            }
            var menusJson = System.Text.Json.JsonSerializer.Serialize(menus);
            HttpContext.Session.SetString("UserMenu", menusJson);
            var hierarchy = GetMenuHierarchy(menus);
            // Build nested treeData
            var treeNodes = BuildTree(hierarchy, null, existingPermissions);
            var treeNodesJson = System.Text.Json.JsonSerializer.Serialize(treeNodes);
            HttpContext.Session.SetString("UserMenuTree", treeNodesJson);



            // ✅ Success — set session
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("FullName", user.FullName);
            HttpContext.Session.SetString("Role", user.Role);
            HttpContext.Session.SetString("DepartmentId", user.DepartmentId.ToString());

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        private List<JsTreeNode> BuildTree(List<MenuViewModel> menus, int? parentId, List<int> existingPermissions)
        {
            return menus
                .Where(m => m.Parent_Menu_ID == parentId)
                .OrderBy(m => m.Order_No)
                .Select(m => new JsTreeNode
                {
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

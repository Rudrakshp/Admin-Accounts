using AdminAccounts.Helpers;
using AdminAccounts.Models;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace AdminAccounts.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<MenuMaster> Menus { get; set; }
        public DbSet<CompanyMaster> Companies { get; set; }
        public DbSet<DepartmentMaster> Departments { get; set; }
        public DbSet<ItemMaster> Itemes { get; set; }
        public DbSet<ProductConditionType> ProductConditionTypes { get; set; }
        public DbSet<PartyMaster> Parties { get; set; }
        public DbSet<AccountMaster> Accounts { get; set; }
        public DbSet<PriceTypeMaster> PriceType { get; set; }
        public DbSet<UserMenuRelationMaster> UserMenuRelation { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseItem> PurchaseItems { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Income> Incomes { get; set; }
        public DbSet<AccountTransfer> AccountTransfers { get; set; }
        public DbSet<PaymentAllocation> PaymentAllocations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and constraints

            // Income → Account relationship
            modelBuilder.Entity<Income>()
                .HasOne(i => i.Account)
                .WithMany()
                .HasForeignKey(i => i.AccountId)
                .OnDelete(DeleteBehavior.Restrict);


            // AccountMaster → PriceType
            modelBuilder.Entity<AccountMaster>()
                .HasOne(a => a.PriceType)
                .WithMany()
                .HasForeignKey(a => a.PriceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Purchase relationships
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Party)
                .WithMany()
                .HasForeignKey(p => p.PartyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Account)
                .WithMany()
                .HasForeignKey(p => p.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // PurchaseItem relationships
            modelBuilder.Entity<PurchaseItem>()
                .HasOne(pi => pi.Purchase)
                .WithMany(p => p.Items)
                .HasForeignKey(pi => pi.PurchaseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PurchaseItem>()
                .HasOne(pi => pi.Company)
                .WithMany()
                .HasForeignKey(pi => pi.CompanyId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PurchaseItem>()
                .HasOne(pi => pi.ProductConditionType)
                .WithMany()
                .HasForeignKey(pi => pi.ProductConditionTypeId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // Add relationship for Item in PurchaseItem
            modelBuilder.Entity<PurchaseItem>()
                .HasOne(pi => pi.Item)
                .WithMany()
                .HasForeignKey(pi => pi.ItemId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // Sale relationships
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Party)
                .WithMany()
                .HasForeignKey(s => s.PartyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Account)
                .WithMany()
                .HasForeignKey(s => s.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // SaleItem relationships
            modelBuilder.Entity<SaleItem>()
                .HasOne(si => si.Sale)
                .WithMany(s => s.Items)
                .HasForeignKey(si => si.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SaleItem>()
                .HasOne(si => si.PurchaseItem)
                .WithMany()
                .HasForeignKey(si => si.PurchaseItemId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SaleItem>()
                .HasOne(si => si.Item)
                .WithMany()
                .HasForeignKey(si => si.ItemId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // Expense relationships
            modelBuilder.Entity<Expense>()
                .HasOne(e => e.Account)
                .WithMany()
                .HasForeignKey(e => e.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // AccountTransfer relationships
            modelBuilder.Entity<AccountTransfer>()
                .HasOne(at => at.FromAccount)
                .WithMany()
                .HasForeignKey(at => at.FromAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AccountTransfer>()
                .HasOne(at => at.ToAccount)
                .WithMany()
                .HasForeignKey(at => at.ToAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // Purchase → Payment (optional)
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Payment)
                .WithMany()
                .HasForeignKey(p => p.PaymentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sale → Payment (optional)
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Payment)
                .WithMany()
                .HasForeignKey(s => s.PaymentId)
                .OnDelete(DeleteBehavior.Restrict);

            // PaymentAllocation relationships
            modelBuilder.Entity<PaymentAllocation>()
                .HasOne(pa => pa.Payment)
                .WithMany(p => p.Allocations)
                .HasForeignKey(pa => pa.PaymentId)
                .OnDelete(DeleteBehavior.Cascade); // When payment deleted, delete allocations

            modelBuilder.Entity<PaymentAllocation>()
                .HasOne(pa => pa.Purchase)
                .WithMany()
                .HasForeignKey(pa => pa.PurchaseId)
                .OnDelete(DeleteBehavior.Restrict); // Don't delete purchase when allocation deleted

            modelBuilder.Entity<PaymentAllocation>()
                .HasOne(pa => pa.Sale)
                .WithMany()
                .HasForeignKey(pa => pa.SaleId)
                .OnDelete(DeleteBehavior.Restrict); // Don't delete sale when allocation deleted

            // Add check constraint to ensure either PurchaseId OR SaleId is set, not both
            modelBuilder.Entity<PaymentAllocation>()
                .HasCheckConstraint("CK_PaymentAllocation_OnlyOneForeignKey",
                    "(PurchaseId IS NOT NULL AND SaleId IS NULL) OR (PurchaseId IS NULL AND SaleId IS NOT NULL)");

            modelBuilder.Entity<User>()
                .HasOne(u => u.Department)
                .WithMany()
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);


            // For AccountMaster
            modelBuilder.Entity<AccountMaster>()
                .HasOne(a => a.Department)
                .WithMany()
                .HasForeignKey(a => a.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // For PartyMaster
            modelBuilder.Entity<PartyMaster>()
                .HasOne(p => p.Department)
                .WithMany()
                .HasForeignKey(p => p.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // For ItemMaster
            modelBuilder.Entity<ItemMaster>()
                .HasOne(i => i.Department)
                .WithMany()
                .HasForeignKey(i => i.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // For CompanyMaster
            modelBuilder.Entity<CompanyMaster>()
                .HasOne(c => c.Department)
                .WithMany()
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // For PriceTypeMaster
            modelBuilder.Entity<PriceTypeMaster>()
                .HasOne(pt => pt.Department)
                .WithMany()
                .HasForeignKey(pt => pt.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // For ProductConditionType
            modelBuilder.Entity<ProductConditionType>()
                .HasOne(pct => pct.Department)
                .WithMany()
                .HasForeignKey(pct => pct.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // For Purchase
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Department)
                .WithMany()
                .HasForeignKey(p => p.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // For Sale
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Department)
                .WithMany()
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // For Expense
            modelBuilder.Entity<Expense>()
                .HasOne(e => e.Department)
                .WithMany()
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // For Income
            modelBuilder.Entity<Income>()
                .HasOne(i => i.Department)
                .WithMany()
                .HasForeignKey(i => i.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // For Payment
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Department)
                .WithMany()
                .HasForeignKey(p => p.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // For AccountTransfer
            modelBuilder.Entity<AccountTransfer>()
                .HasOne(at => at.Department)
                .WithMany()
                .HasForeignKey(at => at.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);


            // Seed default admin user
            //modelBuilder.Entity<User>().HasData(
            //    new User
            //    {
            //        Id = 1,
            //        Username = "admin",
            //        PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            //        FullName = "System Administrator",
            //        Email = "admin@system.com",
            //        Role = "Admin",
            //        CreatedDate = DateTime.Now,
            //        IsActive = true
            //    }
            //);
            // Seed default admin user
            //modelBuilder.Entity<User>().HasData(
            //    new User
            //    {
            //        Id = 1,
            //        Username = "admin",
            //        // 🔒 use a pre-generated static hash
            //        Password = "admin123", // BCrypt hash for 'admin123'
            //        FullName = "System Administrator",
            //        Email = "admin@system.com",
            //        Role = "Admin",
            //        CreatedDate = new DateTime(2024, 11, 01),
            //        IsActive = true
            //    }
            //);

            //// Seed default product condition types
            //modelBuilder.Entity<ProductConditionType>().HasData(
            //    new ProductConditionType { Id = 1, Name = "Brand New", Description = "New product", CreatedDate = new DateTime(2024, 11, 01) },
            //    new ProductConditionType { Id = 2, Name = "Like New", Description = "Almost new", CreatedDate = new DateTime(2024, 11, 01) },
            //    new ProductConditionType { Id = 3, Name = "Used", Description = "Used product", CreatedDate = new DateTime(2024, 11, 01) }
            //);
        }

        public override int SaveChanges()
        {
            UpdateAuditFields();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateAuditFields();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateAuditFields()
        {
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedDate = DateTimeHelper.GetIndiaStandardTime();
                    entry.Entity.CreatedBy = _httpContextAccessor.HttpContext.Session.GetString("Username").ToString();
                    entry.Entity.ModifiedDate = DateTimeHelper.GetIndiaStandardTime();
                    entry.Entity.ModifiedBy = _httpContextAccessor.HttpContext.Session.GetString("Username").ToString();
                    // CreatedBy will be set in controllers
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.ModifiedDate = DateTimeHelper.GetIndiaStandardTime();
                    entry.Entity.ModifiedBy = _httpContextAccessor.HttpContext.Session.GetString("Username").ToString();
                    // ModifiedBy will be set in controllers
                }
            }
        }
    }
}


//USE [db_admin_accounts]
//GO
//SET IDENTITY_INSERT [dbo].[Menus] ON 

//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (1, NULL, 1, N'4644b864-de13-4238-b22f-abff031736be', N'Company', N'Menu', NULL, N'Company', N'Index', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (2, 1, 1, N'06bf3663-1047-473d-b58a-1497ee4f8249', N'Create', N'Page', NULL, N'Company', N'Create', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (3, 1, 2, N'b4b76e19-f85e-435f-8562-398ae02b6275', N'Edit', N'Page', NULL, N'Company', N'Edit', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (4, 1, 3, N'481a93b0-a093-4850-9d2c-6da920a4d8ac', N'Delete', N'Page', NULL, N'Company', N'Delete', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (5, 1, 4, N'94f923b3-821b-4659-994c-8fa29819662b', N'Details', N'Page', NULL, N'Company', N'Details', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (6, NULL, 2, N'd44e782d-1149-43a9-a78d-69e1c1df7c40', N'Item', N'Menu', NULL, N'Item', N'Index', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (7, 6, 1, N'901235b9-1d2a-45c1-840d-d41c107f9c8d', N'Create', N'Page', NULL, N'Item', N'Create', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (8, 6, 2, N'5b8a1c92-3a21-4d10-9c12-3210984120aa', N'Edit', N'Page', NULL, N'Item', N'Edit', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (9, 6, 3, N'3d8a9b1c-2d34-4b51-89a1-52389012cd23', N'Delete', N'Page', NULL, N'Item', N'Delete', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (10, 6, 4, N'823b1c90-4e56-7a81-9b23-10928374ba21', N'Details', N'Page', NULL, N'Item', N'Details', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (11, NULL, 3, N'e1c9023b-5f67-8b92-0c34-21039485cb32', N'Product Condition Types', N'Menu', NULL, N'ProductConditionType', N'Index', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (12, 11, 1, N'1f789ab2-6c78-9d03-1d45-32140596dc43', N'Create', N'Page', NULL, N'ProductConditionType', N'Create', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (13, 11, 2, N'9a2b3c4d-7e89-0f14-2e56-43251607ed54', N'Edit', N'Page', NULL, N'ProductConditionType', N'Edit', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (14, 11, 3, N'5e6f7a8b-8c90-1a25-3f67-54362718fe65', N'Delete', N'Page', NULL, N'ProductConditionType', N'Delete', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (15, 11, 4, N'1a2b3c4d-5e6f-7a8b-9c0d-654738290f76', N'Details', N'Page', NULL, N'ProductConditionType', N'Details', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (16, NULL, 4, N'9c0d1e2f-3a4b-5c6d-7e8f-765849301a87', N'Price Type', N'Menu', NULL, N'PriceType', N'Index', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (17, 16, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-876950412b98', N'Create', N'Page', NULL, N'PriceType', N'Create', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (18, 16, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-987061523c09', N'Edit', N'Page', NULL, N'PriceType', N'Edit', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (19, 16, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-098172634d10', N'Delete', N'Page', NULL, N'PriceType', N'Delete', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (20, 16, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-109283745e21', N'Details', N'Page', NULL, N'PriceType', N'Details', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (21, NULL, 5, N'9c0d1e2f-3a4b-5c6d-7e8f-210394856f32', N'Party', N'Menu', NULL, N'Party', N'Index', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (22, 21, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-321405967043', N'Create', N'Page', NULL, N'Party', N'Create', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (23, 21, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-432516078154', N'Edit', N'Page', NULL, N'Party', N'Edit', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (24, 21, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-543627189265', N'Delete', N'Page', NULL, N'Party', N'Delete', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (25, 21, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-65473829a376', N'Details', N'Page', NULL, N'Party', N'Details', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (26, NULL, 6, N'9c0d1e2f-3a4b-5c6d-7e8f-76584930b487', N'Account', N'Menu', NULL, N'Account', N'Index', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (27, 26, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-87695041c598', N'Create', N'Page', NULL, N'Account', N'Create', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (28, 26, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-98706152d609', N'Edit', N'Page', NULL, N'Account', N'Edit', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (29, 26, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-09817263e710', N'Delete', N'Page', NULL, N'Account', N'Delete', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (30, 26, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-10928374f821', N'Details', N'Page', NULL, N'Account', N'Details', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (31, NULL, 7, N'9c0d1e2f-3a4b-5c6d-7e8f-210394850932', N'User', N'Menu', NULL, N'User', N'Index', NULL, 1, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (32, 31, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-321405961a43', N'Create', N'Page', NULL, N'User', N'Create', NULL, 1, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (33, 31, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-432516072b54', N'Edit', N'Page', NULL, N'User', N'Edit', NULL, 1, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (34, 31, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-543627183c65', N'Delete', N'Page', NULL, N'User', N'Delete', NULL, 1, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (35, 31, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-654738294d76', N'Details', N'Page', NULL, N'User', N'Details', NULL, 1, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (36, NULL, 8, N'9c0d1e2f-3a4b-5c6d-7e8f-765849305e87', N'Watch Purchase', N'Menu', NULL, N'Purchase', N'Index', N'type=Watch', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (37, 36, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-876950416f98', N'Create', N'Page', NULL, N'Purchase', N'Create', N'type=Watch', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (38, 36, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-987061527009', N'Edit', N'Page', NULL, N'Purchase', N'Edit', N'type=Watch', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (39, 36, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-098172638110', N'Delete', N'Page', NULL, N'Purchase', N'Delete', N'type=Watch', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (40, 36, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-109283749221', N'Details', N'Page', NULL, N'Purchase', N'Details', N'type=Watch', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (41, NULL, 9, N'9c0d1e2f-3a4b-5c6d-7e8f-21039485a332', N'Item Purchase', N'Menu', NULL, N'Purchase', N'Index', N'type=Item', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (42, 41, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-32140596b443', N'Create', N'Page', NULL, N'Purchase', N'Create', N'type=Item', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (43, 41, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-43251607c554', N'Edit', N'Page', NULL, N'Purchase', N'Edit', N'type=Item', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (44, 41, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-54362718d665', N'Delete', N'Page', NULL, N'Purchase', N'Delete', N'type=Item', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (45, 41, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-65473829e776', N'Details', N'Page', NULL, N'Purchase', N'Details', N'type=Item', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (46, NULL, 10, N'9c0d1e2f-3a4b-5c6d-7e8f-76584930f887', N'Watch Sale', N'Menu', NULL, N'Sale', N'Index', N'type=Watch', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (47, 46, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-876950410998', N'Create', N'Page', NULL, N'Sale', N'Create', N'type=Watch', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (48, 46, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-987061521a09', N'Edit', N'Page', NULL, N'Sale', N'Edit', N'type=Watch', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (49, 46, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-098172632b10', N'Delete', N'Page', NULL, N'Sale', N'Delete', N'type=Watch', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (50, 46, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-109283743c21', N'Details', N'Page', NULL, N'Sale', N'Details', N'type=Watch', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (51, NULL, 11, N'9c0d1e2f-3a4b-5c6d-7e8f-210394854d32', N'Item Sale', N'Menu', NULL, N'Sale', N'Index', N'type=Item', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (52, 51, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-321405965e43', N'Create', N'Page', NULL, N'Sale', N'Create', N'type=Item', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (53, 51, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-432516076f54', N'Edit', N'Page', NULL, N'Sale', N'Edit', N'type=Item', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (54, 51, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-543627188065', N'Delete', N'Page', NULL, N'Sale', N'Delete', N'type=Item', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (55, 51, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-654738299176', N'Details', N'Page', NULL, N'Sale', N'Details', N'type=Item', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (56, NULL, 12, N'9c0d1e2f-3a4b-5c6d-7e8f-76584930a287', N'Payment In', N'Menu', NULL, N'Payment', N'Index', N'PaymentType=In', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (57, 56, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-87695041b398', N'Create', N'Page', NULL, N'Payment', N'Create', N'PaymentType=In', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (58, 56, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-98706152c409', N'Edit', N'Page', NULL, N'Payment', N'Edit', N'PaymentType=In', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (59, 56, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-09817263d510', N'Delete', N'Page', NULL, N'Payment', N'Delete', N'PaymentType=In', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (60, 56, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-10928374e621', N'Details', N'Page', NULL, N'Payment', N'Details', N'PaymentType=In', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (61, NULL, 13, N'9c0d1e2f-3a4b-5c6d-7e8f-21039485f732', N'Payment Out', N'Menu', NULL, N'Payment', N'Index', N'PaymentType=Out', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (62, 61, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-321405960843', N'Create', N'Page', NULL, N'Payment', N'Create', N'PaymentType=Out', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (63, 61, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-432516071954', N'Edit', N'Page', NULL, N'Payment', N'Edit', N'PaymentType=Out', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (64, 61, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-543627182a65', N'Delete', N'Page', NULL, N'Payment', N'Delete', N'PaymentType=Out', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (65, 61, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-654738293b76', N'Details', N'Page', NULL, N'Payment', N'Details', N'PaymentType=Out', 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (66, NULL, 14, N'9c0d1e2f-3a4b-5c6d-7e8f-765849304c87', N'Income', N'Menu', NULL, N'Income', N'Index', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (67, 66, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-876950415d98', N'Create', N'Page', NULL, N'Income', N'Create', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (68, 66, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-987061526e09', N'Edit', N'Page', NULL, N'Income', N'Edit', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (69, 66, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-098172637f10', N'Delete', N'Page', NULL, N'Income', N'Delete', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (70, 66, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-109283748021', N'Details', N'Page', NULL, N'Income', N'Details', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (71, NULL, 15, N'9c0d1e2f-3a4b-5c6d-7e8f-210394859132', N'Expense', N'Menu', NULL, N'Expense', N'Index', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (72, 71, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-32140596a243', N'Create', N'Page', NULL, N'Expense', N'Create', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (73, 71, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-43251607b354', N'Edit', N'Page', NULL, N'Expense', N'Edit', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (74, 71, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-54362718c465', N'Delete', N'Page', NULL, N'Expense', N'Delete', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (75, 71, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-65473829d576', N'Details', N'Page', NULL, N'Expense', N'Details', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (76, NULL, 16, N'9c0d1e2f-3a4b-5c6d-7e8f-76584930e687', N'Account Transfer', N'Menu', NULL, N'AccountTransfer', N'Index', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (77, 76, 1, N'5c6d7e8f-9a0b-1c2d-3e4f-87695041f798', N'Create', N'Page', NULL, N'AccountTransfer', N'Create', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (78, 76, 2, N'1c2d3e4f-5a6b-7c8d-9e0f-987061520809', N'Edit', N'Page', NULL, N'AccountTransfer', N'Edit', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (79, 76, 3, N'7c8d9e0f-1a2b-3c4d-5e6f-098172631910', N'Delete', N'Page', NULL, N'AccountTransfer', N'Delete', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (80, 76, 4, N'3c4d5e6f-7a8b-9c0d-1e2f-109283742a21', N'Details', N'Page', NULL, N'AccountTransfer', N'Details', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (81, NULL, 17, N'9c0d1e2f-3a4b-5c6d-7e8f-210394853b32', N'Account Ledger', N'Menu', NULL, N'Ledger', N'AccountLedger', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (82, NULL, 18, N'5c6d7e8f-9a0b-1c2d-3e4f-321405964c43', N'Party Ledger', N'Menu', NULL, N'Ledger', N'PartyLedger', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (83, NULL, 19, N'1c2d3e4f-5a6b-7c8d-9e0f-432516075d54', N'Item Stock Report', N'Menu', NULL, N'Report', N'ItemStock', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (84, NULL, 20, N'7c8d9e0f-1a2b-3c4d-5e6f-543627186e65', N'Company Purchase Report', N'Menu', NULL, N'Report', N'CompanyPurchase', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (85, NULL, 21, N'3c4d5e6f-7a8b-9c0d-1e2f-654738297f76', N'Item Stock Details Report', N'Menu', NULL, N'Report', N'ItemStockDetails', NULL, 0, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//SET IDENTITY_INSERT [dbo].[Menus] OFF





//GO
//SET IDENTITY_INSERT [dbo].[Departments] ON 

//INSERT [dbo].[Departments] ([Id], [DepartmentName], [Description], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (1, N'Prime', NULL, CAST(N'2025-11-26T11:42:21.3690990' AS DateTime2), N'admin', CAST(N'2025-11-26T11:42:21.3691202' AS DateTime2), N'admin', 1)
//SET IDENTITY_INSERT [dbo].[Departments] OFF
//GO




//UPDATE Users SET DepartmentId = 1 WHERE DepartmentId IS NULL;




//SET IDENTITY_INSERT [dbo].[Users] ON
//INSERT INTO [dbo].[Users] ([Id], [Username], [Password], [FullName], [Email], [Role], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive], [DepartmentId]) VALUES (2, N'admin', N'admin123', N'admin bhai', N'admin@gmail.com', N'admin', NULL, N'admin', NULL, NULL, 1, 1)
//SET IDENTITY_INSERT [dbo].[Users] OFF





//GO
//SET IDENTITY_INSERT [dbo].[Menus] ON 

//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (86, 31, 5, N'9c0d1e2f-6e13-4238-b22f-109283742a21', N'Access', N'Page', NULL, N'User', N'Access', NULL, 1, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (87, NULL, 2, N'd44e782d-1149-43a9-a78d-69e1c1df7c41', N'Department', N'Menu', NULL, N'Department', N'Index', NULL, 1, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (88, 87, 1, N'909835b9-3a21-45c1-9b23-3210984120aa', N'Create', N'Page', NULL, N'Department', N'Create', NULL, 1, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (89, 87, 2, N'901235b9-9821-4d10-4b51-3219184120aa', N'Edit', N'Page', NULL, N'Department', N'Edit', NULL, 1, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (90, 87, 3, N'901235b9-3a21-9c12-89a1-52366012hy23', N'Delete', N'Page', NULL, N'Department', N'Delete', NULL, 1, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//INSERT [dbo].[Menus] ([Id], [Parent_Menu_ID], [Order_No], [Menu_Key], [Menu_Name], [Menu_Type], [Area], [Controller], [Action], [Route], [Is_Only_For_Admin], [Is_Only_For_Super_Admin], [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy], [IsActive]) VALUES (91, 87, 4, N'901235b9-3a21-4b51-9b23-3210984120aa', N'Details', N'Page', NULL, N'Department', N'Details', NULL, 1, 0, NULL, N'prayagpaneliya', NULL, N'prayagpaneliya', 1)
//SET IDENTITY_INSERT [dbo].[Menus] OFF


/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

//ALTER TABLE [dbo].[Menus]
//ALTER COLUMN AveragePurchasePrice DECIMAL(18,9) NOT NULL;

//UPDATE [dbo].[Menus] SET Menu_Key = N'd44e782d-1149-43a9-a78d-69e1c1df7c41' WHERE Id = 87;
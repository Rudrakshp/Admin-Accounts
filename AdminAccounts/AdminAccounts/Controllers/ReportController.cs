using AdminAccounts.Attribute;
using AdminAccounts.Data;
using AdminAccounts.Helpers;
using AdminAccounts.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AdminAccounts.Controllers
{
    [SessionAuthorize]
    public class ReportController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Helper method to format ManufacturingDate as MMM/yyyy
        private string FormatManufacturingDate(string? mfgDate)
        {
            if (string.IsNullOrWhiteSpace(mfgDate))
                return "-";

            // Try to parse the date and format as MMM/yyyy
            if (DateTime.TryParse(mfgDate, out DateTime parsedDate))
            {
                return parsedDate.ToString("MMM/yyyy");
            }

            // If already in a different format, return as is
            return mfgDate;
        }

        // GET: Report/ItemStock
        public async Task<IActionResult> ItemStock()
        {
            var items = await _context.Itemes
                .Include(d => d.Department)
                .Where(i => IsAdmin() || i.DepartmentId == GetRequiredDepartmentId())
                .OrderBy(i => i.ItemName)
                .ToListAsync();

            return View(items);
        }

        // GET: Report/CompanyPurchase
        //public async Task<IActionResult> CompanyPurchase(DateTime? startDate, DateTime? endDate, int? companyId,
        //    int? productConditionId, string? box, string? certificate, string? invoice, string? tag, string? note,
        //    string? isSold = "Available", string? paymentStatus = null)
        //{
        //    ViewBag.StartDate = startDate;
        //    ViewBag.EndDate = endDate;
        //    ViewBag.CompanyId = companyId;
        //    ViewBag.ProductConditionId = productConditionId;
        //    ViewBag.Box = box;
        //    ViewBag.Certificate = certificate;
        //    ViewBag.Invoice = invoice;
        //    ViewBag.Tag = tag;
        //    ViewBag.Note = note;
        //    ViewBag.IsSold = isSold;
        //    ViewBag.PaymentStatus = paymentStatus;

        //    // Load companies for dropdown
        //    ViewBag.Companies = await _context.Companies
        //        .Where(c => IsAdmin() || c.DepartmentId == GetRequiredDepartmentId())
        //        .OrderBy(c => c.CompanyName)
        //        .ToListAsync();

        //    // Load product condition types for dropdown
        //    ViewBag.ProductConditionTypes = await _context.ProductConditionTypes
        //        .Where(p => IsAdmin() || p.DepartmentId == GetRequiredDepartmentId())
        //        .OrderBy(p => p.Name)
        //        .ToListAsync();

        //    var query = _context.PurchaseItems
        //        .Include(pi => pi.Purchase)
        //            .ThenInclude(p => p.Party)
        //        .Include(pi => pi.Purchase)
        //            .ThenInclude(d => d.Department)
        //        .Include(pi => pi.Purchase)
        //            .ThenInclude(p => p.PriceType)
        //        .Include(pi => pi.Company)
        //        .Include(pi => pi.ProductConditionType)
        //        .Where(pi => pi.IsActive && pi.Purchase.IsActive && pi.Purchase.Type == "Watch" && (IsAdmin() || pi.Purchase.DepartmentId == GetRequiredDepartmentId()));

        //    // Apply filters
        //    if (startDate.HasValue)
        //    {
        //        query = query.Where(pi => pi.Purchase.Date >= startDate.Value);
        //    }

        //    if (endDate.HasValue)
        //    {
        //        query = query.Where(pi => pi.Purchase.Date <= endDate.Value);
        //    }

        //    if (companyId.HasValue && companyId.Value > 0)
        //    {
        //        query = query.Where(pi => pi.CompanyId == companyId.Value);
        //    }

        //    // Product Condition filter
        //    if (productConditionId.HasValue && productConditionId.Value > 0)
        //    {
        //        query = query.Where(pi => pi.ProductConditionTypeId == productConditionId.Value);
        //    }

        //    // Box filter
        //    if (!string.IsNullOrEmpty(box) && box != "All")
        //    {
        //        var boxValue = box == "Yes";
        //        query = query.Where(pi => pi.Box == boxValue);
        //    }

        //    // Certificate filter
        //    if (!string.IsNullOrEmpty(certificate) && certificate != "All")
        //    {
        //        var certificateValue = certificate == "Yes";
        //        query = query.Where(pi => pi.Certificate == certificateValue);
        //    }

        //    // Invoice filter
        //    if (!string.IsNullOrEmpty(invoice) && invoice != "All")
        //    {
        //        var invoiceValue = invoice == "Yes";
        //        query = query.Where(pi => pi.Invoice == invoiceValue);
        //    }

        //    // Tag filter
        //    if (!string.IsNullOrEmpty(tag) && tag != "All")
        //    {
        //        var tagValue = tag == "Yes";
        //        query = query.Where(pi => pi.Tag == tagValue);
        //    }

        //    // Note filter
        //    if (!string.IsNullOrEmpty(note))
        //    {
        //        query = query.Where(pi => pi.Purchase.Notes != null && pi.Purchase.Notes.Contains(note));
        //    }

        //    // IsSold filter
        //    if (!string.IsNullOrEmpty(isSold) && isSold != "All")
        //    {
        //        var isSoldValue = isSold == "Sold";
        //        query = query.Where(pi => pi.IsSold == isSoldValue);
        //    }

        //    // PaymentStatus filter
        //    if (!string.IsNullOrEmpty(paymentStatus) && paymentStatus != "All")
        //    {
        //        query = query.Where(pi => pi.PaymentStatus == paymentStatus);
        //    }

        //    var purchaseItems = await query
        //        .OrderByDescending(pi => pi.Purchase.Date)
        //        .ThenBy(pi => pi.Company.CompanyName)
        //        .ToListAsync();

        //    // Get sold prices for sold items
        //    var soldItemIds = purchaseItems.Where(pi => pi.IsSold).Select(pi => pi.Id).ToList();
        //    var saleItemsData = await _context.SaleItems
        //        .Where(si => si.IsActive && si.PurchaseItemId != null && soldItemIds.Contains(si.PurchaseItemId.Value))
        //        .Select(si => new { si.PurchaseItemId, si.Price })
        //        .ToListAsync();
        //    var soldPriceMap = saleItemsData.ToDictionary(x => x.PurchaseItemId!.Value, x => x.Price);
        //    ViewBag.SoldPriceMap = soldPriceMap;

        //    return View(purchaseItems);
        //}

        public async Task<IActionResult> CompanyPurchase(DateTime? startDate, DateTime? endDate, int? companyId,
            int? productConditionId, string? box, string? certificate, string? invoice, string? tag, string? note,
            string? isSold = "Available", string? paymentStatus = null)
        {
            // 1. Map ViewBags (Keep as is)
            ViewBag.StartDate = startDate; ViewBag.EndDate = endDate;
            ViewBag.CompanyId = companyId; ViewBag.ProductConditionId = productConditionId;
            ViewBag.Box = box; ViewBag.Certificate = certificate;
            ViewBag.Invoice = invoice; ViewBag.Tag = tag;
            ViewBag.Note = note; ViewBag.IsSold = isSold;
            ViewBag.PaymentStatus = paymentStatus;

            var deptId = GetRequiredDepartmentId();
            var isAdmin = IsAdmin();

            // 2. Optimized Dropdown Queries (AsNoTracking is crucial here)
            ViewBag.Companies = await _context.Companies
                .AsNoTracking()
                .Where(c => isAdmin || c.DepartmentId == deptId)
                .OrderBy(c => c.CompanyName)
                .ToListAsync();

            ViewBag.ProductConditionTypes = await _context.ProductConditionTypes
                .AsNoTracking()
                .Where(p => isAdmin || p.DepartmentId == deptId)
                .OrderBy(p => p.Name)
                .ToListAsync();

            // 3. Main Query - Use AsNoTracking for Read-Only Reports
            var query = _context.PurchaseItems
                .AsNoTracking()
                .Include(pi => pi.Company)
                .Include(pi => pi.ProductConditionType)
                .Include(pi => pi.Purchase).ThenInclude(p => p.Party)
                .Include(pi => pi.Purchase).ThenInclude(d => d.Department)
                .Include(pi => pi.Purchase).ThenInclude(p => p.PriceType)
                .Where(pi => pi.IsActive && pi.Purchase.IsActive && pi.Purchase.Type == "Watch");

            if (!isAdmin)
            {
                query = query.Where(pi => pi.Purchase.DepartmentId == deptId);
            }

            // 4. Efficient Filtering
            if (startDate.HasValue) query = query.Where(pi => pi.Purchase.Date >= startDate.Value);
            if (endDate.HasValue) query = query.Where(pi => pi.Purchase.Date <= endDate.Value);
            if (companyId > 0) query = query.Where(pi => pi.CompanyId == companyId);
            if (productConditionId > 0) query = query.Where(pi => pi.ProductConditionTypeId == productConditionId);

            // Boolean string checks
            if (box == "Yes" || box == "No") query = query.Where(pi => pi.Box == (box == "Yes"));
            if (certificate == "Yes" || certificate == "No") query = query.Where(pi => pi.Certificate == (certificate == "Yes"));
            if (invoice == "Yes" || invoice == "No") query = query.Where(pi => pi.Invoice == (invoice == "Yes"));
            if (tag == "Yes" || tag == "No") query = query.Where(pi => pi.Tag == (tag == "Yes"));

            if (!string.IsNullOrEmpty(note))
                query = query.Where(pi => pi.Purchase.Notes.Contains(note));

            if (isSold == "Sold" || isSold == "Available")
                query = query.Where(pi => pi.IsSold == (isSold == "Sold"));

            if (!string.IsNullOrEmpty(paymentStatus) && paymentStatus != "All")
                query = query.Where(pi => pi.PaymentStatus == paymentStatus);

            // 5. Execution
            var purchaseItems = await query
                .OrderByDescending(pi => pi.Purchase.Date)
                .ToListAsync();

            // 6. Optimized Sold Price Fetching (Only select IDs needed)
            var soldItemIds = purchaseItems.Where(pi => pi.IsSold).Select(pi => pi.Id).ToList();
            if (soldItemIds.Any())
            {
                ViewBag.SoldPriceMap = await _context.SaleItems
                    .AsNoTracking()
                    .Where(si => si.IsActive && si.PurchaseItemId != null && soldItemIds.Contains(si.PurchaseItemId.Value))
                    .ToDictionaryAsync(si => si.PurchaseItemId!.Value, si => si.Price);
            }
            else
            {
                ViewBag.SoldPriceMap = new Dictionary<int, decimal>();
            }

            return View(purchaseItems);
        }

        // GET: Report/ItemStockDetails
        public async Task<IActionResult> ItemStockDetails(int id)
        {
            var item = await _context.Itemes
                .Include(d => d.Department)
                .FirstOrDefaultAsync(i => i.Id == id && (IsAdmin() || i.DepartmentId == GetRequiredDepartmentId()));

            if (item == null)
            {
                return NotFound();
            }

            // Get all purchase transactions for this item
            var purchases = await _context.PurchaseItems
                .Include(pi => pi.Purchase)
                    .ThenInclude(p => p.Party)
                .Include(pi => pi.Purchase)
                    .ThenInclude(d => d.Department)
                .Include(pi => pi.Purchase)
                    .ThenInclude(p => p.PriceType)
                .Where(pi => pi.IsActive && pi.Purchase.IsActive && pi.ItemId == id && (IsAdmin() || pi.Purchase.DepartmentId == GetRequiredDepartmentId()))
                .OrderByDescending(pi => pi.Purchase.Date)
                .ToListAsync();

            // Get all sale transactions for this item
            var sales = await _context.SaleItems
                .Include(si => si.Sale)
                    .ThenInclude(s => s.Party)
                .Include(si => si.Sale)
                    .ThenInclude(d => d.Department)
                .Include(si => si.Sale)
                    .ThenInclude(s => s.PriceType)
                .Where(si => si.IsActive && si.Sale.IsActive && si.ItemId == id && (IsAdmin() || si.Sale.DepartmentId == GetRequiredDepartmentId()))
                .OrderByDescending(si => si.Sale.Date)
                .ToListAsync();

            ViewBag.Item = item;
            ViewBag.Purchases = purchases;
            ViewBag.Sales = sales;

            return View();
        }

        // Export Item Stock to Excel
        public async Task<IActionResult> ExportItemStockToExcel()
        {
            var items = await _context.Itemes
                .Include(d => d.Department)
                .Where(i => IsAdmin() || i.DepartmentId == GetRequiredDepartmentId())
                .OrderBy(i => i.ItemName)
                .ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Item Stock Report");

                // Header
                worksheet.Cell(1, 1).Value = "Item Stock Report";
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                worksheet.Range(1, 1, 1, 7).Merge();

                worksheet.Cell(2, 1).Value = $"Generated on: {DateTime.Now:dd/MM/yyyy HH:mm}";

                // Summary
                worksheet.Cell(3, 1).Value = $"Total Items: {items.Count}";
                worksheet.Cell(4, 1).Value = $"Out of Stock Items: {items.Count(i => i.CurrentStock == 0)}";

                // Column Headers
                int row = 0;
                if (IsAdmin())
                {
                    row = 7;
                    worksheet.Cell(row, 1).Value = "Sr No.";
                    worksheet.Cell(row, 2).Value = "Department";
                    worksheet.Cell(row, 3).Value = "Item Name";
                    worksheet.Cell(row, 4).Value = "Description";
                    worksheet.Cell(row, 5).Value = "Current Stock";
                    worksheet.Cell(row, 6).Value = "Avg Purchase Price";
                    worksheet.Cell(row, 7).Value = "Stock Value";
                    worksheet.Range(row, 1, row, 7).Style.Font.Bold = true;
                    worksheet.Range(row, 1, row, 7).Style.Fill.BackgroundColor = XLColor.LightBlue;
                }
                else
                {
                    row = 6;
                    worksheet.Cell(row, 1).Value = "Sr No.";
                    worksheet.Cell(row, 2).Value = "Item Name";
                    worksheet.Cell(row, 3).Value = "Description";
                    worksheet.Cell(row, 4).Value = "Current Stock";
                    worksheet.Cell(row, 5).Value = "Avg Purchase Price";
                    worksheet.Cell(row, 6).Value = "Stock Value";
                    worksheet.Range(row, 1, row, 6).Style.Font.Bold = true;
                    worksheet.Range(row, 1, row, 6).Style.Fill.BackgroundColor = XLColor.LightBlue;
                }

                // Data
                int srNo = 1;
                decimal totalStockValue = 0;

                foreach (var item in items)
                {
                    row++;
                    var stockValue = item.CurrentStock * item.AveragePurchasePrice;
                    totalStockValue += stockValue;

                    worksheet.Cell(row, 1).Value = srNo;
                    if (IsAdmin())
                    {
                        worksheet.Cell(row, 2).Value = item.Department?.DepartmentName ?? "-";
                        worksheet.Cell(row, 3).Value = item.ItemName;
                        worksheet.Cell(row, 4).Value = item.Description ?? "-";
                        worksheet.Cell(row, 5).Value = item.CurrentStock;
                        worksheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0.000";
                        worksheet.Cell(row, 6).Value = item.AveragePurchasePrice;
                        worksheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0.000000000";
                        worksheet.Cell(row, 7).Value = stockValue;
                        worksheet.Cell(row, 7).Style.NumberFormat.Format = "#,##0.00";
                    }
                    else
                    {
                        worksheet.Cell(row, 2).Value = item.ItemName;
                        worksheet.Cell(row, 3).Value = item.Description ?? "-";
                        worksheet.Cell(row, 4).Value = item.CurrentStock;
                        worksheet.Cell(row, 4).Style.NumberFormat.Format = "#,##0.000";
                        worksheet.Cell(row, 5).Value = item.AveragePurchasePrice;
                        worksheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0.000000000";
                        worksheet.Cell(row, 6).Value = stockValue;
                        worksheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";
                    }
                    srNo++;
                }

                // Total Row
                row++;
                if (IsAdmin())
                {
                    worksheet.Cell(row, 6).Value = "Total:";
                    worksheet.Cell(row, 6).Style.Font.Bold = true;
                    worksheet.Cell(row, 7).Value = totalStockValue;
                    worksheet.Cell(row, 7).Style.Font.Bold = true;
                    worksheet.Cell(row, 7).Style.NumberFormat.Format = "#,##0.00";
                }
                else
                {
                    worksheet.Cell(row, 5).Value = "Total:";
                    worksheet.Cell(row, 5).Style.Font.Bold = true;
                    worksheet.Cell(row, 6).Value = totalStockValue;
                    worksheet.Cell(row, 6).Style.Font.Bold = true;
                    worksheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"ItemStockReport_{DateTime.Now:yyyyMMdd}.xlsx");
                }
            }
        }

        // Export Item Stock to PDF
        public async Task<IActionResult> ExportItemStockToPdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            var items = await _context.Itemes
                .Include(d => d.Department)
                .Where(i => IsAdmin() || i.DepartmentId == GetRequiredDepartmentId())
                .OrderBy(i => i.ItemName)
                .ToListAsync();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(1.5f, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Element(header =>
                    {
                        header.Column(col =>
                        {
                            col.Item().Text("Item Stock Report").SemiBold().FontSize(18).FontColor(Colors.Blue.Medium);
                            col.Item().Text($"Generated on: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(10);
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Text($"Total Items: {items.Count}");
                                row.RelativeItem().Text($"Out of Stock: {items.Count(i => i.CurrentStock == 0)}");
                            });
                            col.Item().PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        });
                    });

                    page.Content().PaddingVertical(5).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(30);  // Sr No
                            if (IsAdmin())
                            {
                                columns.RelativeColumn(2);   // Department
                            }
                            columns.RelativeColumn(3);   // Item Name
                            columns.RelativeColumn(3);   // Description
                            columns.RelativeColumn(1.5f); // Current Stock
                            columns.RelativeColumn(2f); // Avg Price
                            columns.RelativeColumn(1.5f); // Stock Value
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle).Text("Sr No.");
                            if (IsAdmin())
                            {
                                header.Cell().Element(HeaderStyle).Text("Department");
                            }
                            header.Cell().Element(HeaderStyle).Text("Item Name");
                            header.Cell().Element(HeaderStyle).Text("Description");
                            header.Cell().Element(HeaderStyle).AlignRight().Text("Current Stock");
                            header.Cell().Element(HeaderStyle).AlignRight().Text("Avg Price");
                            header.Cell().Element(HeaderStyle).AlignRight().Text("Stock Value");

                            static IContainer HeaderStyle(IContainer container)
                            {
                                return container.DefaultTextStyle(x => x.SemiBold())
                                    .PaddingVertical(3)
                                    .BorderBottom(1)
                                    .BorderColor(Colors.Black);
                            }
                        });

                        int srNo = 1;
                        decimal totalStockValue = 0;

                        foreach (var item in items)
                        {
                            var stockValue = item.CurrentStock * item.AveragePurchasePrice;
                            totalStockValue += stockValue;

                            table.Cell().Element(CellStyle).Text(srNo.ToString());
                            if (IsAdmin())
                            {
                                table.Cell().Element(CellStyle).Text(item.Department?.DepartmentName ?? "-");
                            }
                            table.Cell().Element(CellStyle).Text(item.ItemName);
                            table.Cell().Element(CellStyle).Text(item.Description ?? "-");
                            table.Cell().Element(CellStyle).AlignRight().Text(item.CurrentStock.ToString("N3"));
                            table.Cell().Element(CellStyle).AlignRight().Text(item.AveragePurchasePrice.ToString("N9"));
                            table.Cell().Element(CellStyle).AlignRight().Text(stockValue.ToString("N2"));

                            srNo++;
                        }

                        // Total Row
                        if (IsAdmin())
                        {
                            table.Cell().ColumnSpan(6).Element(FooterStyle).AlignRight().Text("Total:");
                        }
                        else
                        {
                            table.Cell().ColumnSpan(5).Element(FooterStyle).AlignRight().Text("Total:");
                        }
                        table.Cell().Element(FooterStyle).AlignRight().Text(totalStockValue.ToString("N2"));

                        static IContainer CellStyle(IContainer container)
                        {
                            return container.PaddingVertical(2)
                                .BorderBottom(1)
                                .BorderColor(Colors.Grey.Lighten2);
                        }

                        static IContainer FooterStyle(IContainer container)
                        {
                            return container.DefaultTextStyle(x => x.Bold())
                                .PaddingVertical(3)
                                .BorderTop(1)
                                .BorderColor(Colors.Black);
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });

            var pdfBytes = document.GeneratePdf();
            return File(pdfBytes, "application/pdf", $"ItemStockReport_{DateTime.Now:yyyyMMdd}.pdf");
        }

        // Export Party list to Excel
        public async Task<IActionResult> ExportPartyToExcel()
        {
            var parties = await _context.Parties
                .AsNoTracking()
                .Where(p => p.DepartmentId == GetRequiredDepartmentId())
                .OrderBy(p => p.PartyName)
                .ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Party Report");
                worksheet.Cell(1, 1).Value = "Party List Report";
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                worksheet.Range(1, 1, 1, 8).Merge();

                worksheet.Cell(2, 1).Value = $"Generated on: {DateTime.Now:dd/MM/yyyy HH:mm}";
                int row = 4;
                // Header
                int col = 1;
                worksheet.Cell(row, col++).Value = "Sr No.";
                worksheet.Cell(row, col++).Value = "Party Name";
                worksheet.Cell(row, col++).Value = "Address";
                worksheet.Cell(row, col++).Value = "Contact";
                worksheet.Cell(row, col++).Value = "Email";
                worksheet.Cell(row, col++).Value = "Opening Balance";
                worksheet.Cell(row, col++).Value = "Current Balance";
                worksheet.Range(row, 1, row, col - 1).Style.Font.Bold = true;
                worksheet.Range(row, 1, row, col - 1).Style.Fill.BackgroundColor = XLColor.LightBlue;

                int srNo = 1;
                foreach (var p in parties)
                {
                    row++;
                    col = 1;
                    worksheet.Cell(row, col++).Value = srNo++;
                    worksheet.Cell(row, col++).Value = p.PartyName;
                    worksheet.Cell(row, col++).Value = p.Address ?? "-";
                    worksheet.Cell(row, col++).Value = p.Contact ?? "-";
                    worksheet.Cell(row, col++).Value = p.Email ?? "-";
                    worksheet.Cell(row, col++).Value = p.OpeningBalance;
                    worksheet.Cell(row, col++).Value = p.CurrentBalance ?? 0;
                }

                // Calculate Summary values
                var creditTotal = parties.Where(p => (p.CurrentBalance ?? 0) > 0).Sum(p => p.CurrentBalance ?? 0);
                var debitTotal = Math.Abs(parties.Where(p => (p.CurrentBalance ?? 0) < 0).Sum(p => p.CurrentBalance ?? 0));
                var finalDiff = creditTotal - debitTotal;

                // Add empty row for spacing
                row++;

                // Credit Row
                row++;
                worksheet.Cell(row, 6).Value = "Credit";
                worksheet.Cell(row, 7).Value = creditTotal;
                worksheet.Cell(row, 7).Style.NumberFormat.Format = "#,##0.00";

                // Debit Row
                row++;
                worksheet.Cell(row, 6).Value = "Debit";
                worksheet.Cell(row, 7).Value = debitTotal;
                worksheet.Cell(row, 7).Style.NumberFormat.Format = "#,##0.00";

                // Final Diff Row
                row++;
                worksheet.Cell(row, 6).Value = "Final Diff";
                worksheet.Cell(row, 7).Value = finalDiff;
                worksheet.Cell(row, 7).Style.NumberFormat.Format = "#,##0.00";

                worksheet.Columns().AdjustToContents();
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"PartyReport_{DateTime.Now:yyyyMMdd}.xlsx");
                }
            }
        }

        // Export Account list to Excel
        public async Task<IActionResult> ExportAccountToExcel()
        {
            var accounts = await _context.Accounts
                .Include(a => a.PriceType)
                .AsNoTracking()
                .Where(p => p.DepartmentId == GetRequiredDepartmentId())
                .OrderBy(p => p.AccountName)
                .ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Account Report");
                worksheet.Cell(1, 1).Value = "Account List Report";
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                worksheet.Range(1, 1, 1, 6).Merge();

                worksheet.Cell(2, 1).Value = $"Generated on: {DateTime.Now:dd/MM/yyyy HH:mm}";
                int row = 4;
                // Header
                int col = 1;
                worksheet.Cell(row, col++).Value = "Sr No.";
                worksheet.Cell(row, col++).Value = "Account Name";
                worksheet.Cell(row, col++).Value = "Description";
                worksheet.Cell(row, col++).Value = "Price Type";
                worksheet.Cell(row, col++).Value = "Opening Balance";
                worksheet.Cell(row, col++).Value = "Current Balance";
                worksheet.Range(row, 1, row, col - 1).Style.Font.Bold = true;
                worksheet.Range(row, 1, row, col - 1).Style.Fill.BackgroundColor = XLColor.LightBlue;

                int srNo = 1;
                var groupedByPriceType = accounts.GroupBy(a => a.PriceType?.PriceType ?? "-").OrderBy(g => g.Key);
                
                foreach (var priceTypeGroup in groupedByPriceType)
                {
                    foreach (var a in priceTypeGroup)
                    {
                        row++;
                        col = 1;
                        worksheet.Cell(row, col++).Value = srNo++;
                        worksheet.Cell(row, col++).Value = a.AccountName;
                        worksheet.Cell(row, col++).Value = a.Description ?? "-";
                        worksheet.Cell(row, col++).Value = a.PriceType?.PriceType ?? "-";
                        worksheet.Cell(row, col++).Value = a.OpeningBalance;
                        worksheet.Cell(row, col++).Value = a.CurrentBalance ?? 0;
                    }
                    
                    // Subtotal row for this Price Type
                    row++;
                    var groupOpeningBalance = priceTypeGroup.Sum(a => a.OpeningBalance);
                    var groupCurrentBalance = priceTypeGroup.Sum(a => a.CurrentBalance ?? 0);
                    worksheet.Cell(row, 4).Value = $"Sub Total ({priceTypeGroup.Key})";
                    worksheet.Cell(row, 4).Style.Font.Bold = true;
                    worksheet.Cell(row, 5).Value = groupOpeningBalance;
                    worksheet.Cell(row, 5).Style.Font.Bold = true;
                    worksheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(row, 6).Value = groupCurrentBalance;
                    worksheet.Cell(row, 6).Style.Font.Bold = true;
                    worksheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Range(row, 1, row, 6).Style.Fill.BackgroundColor = XLColor.LightGray;
                }
                
                // Grand Total row
                row++;
                var grandOpeningBalance = accounts.Sum(a => a.OpeningBalance);
                var grandCurrentBalance = accounts.Sum(a => a.CurrentBalance ?? 0);
                worksheet.Cell(row, 4).Value = "Grand Total";
                worksheet.Cell(row, 4).Style.Font.Bold = true;
                worksheet.Cell(row, 5).Value = grandOpeningBalance;
                worksheet.Cell(row, 5).Style.Font.Bold = true;
                worksheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(row, 6).Value = grandCurrentBalance;
                worksheet.Cell(row, 6).Style.Font.Bold = true;
                worksheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Range(row, 1, row, 6).Style.Fill.BackgroundColor = XLColor.LightBlue;

                worksheet.Columns().AdjustToContents();
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"AccountReport_{DateTime.Now:yyyyMMdd}.xlsx");
                }
            }
        }


        // Export Company Purchase to Excel
        public async Task<IActionResult> ExportCompanyPurchaseToExcel(DateTime? startDate, DateTime? endDate, int? companyId,
            int? productConditionId, string? box, string? certificate, string? invoice, string? tag, string? note,
            string? isSold, string? paymentStatus)
        {
            var query = _context.PurchaseItems
                .Include(pi => pi.Purchase)
                    .ThenInclude(p => p.Party)
                .Include(pi => pi.Purchase)
                    .ThenInclude(d => d.Department)
                .Include(pi => pi.Purchase)
                    .ThenInclude(p => p.PriceType)
                .Include(pi => pi.Company)
                .Include(pi => pi.ProductConditionType)
                .Where(pi => pi.IsActive && pi.Purchase.IsActive && pi.Purchase.Type == "Watch" && (IsAdmin() || pi.Purchase.DepartmentId == GetRequiredDepartmentId()));

            // Apply filters
            if (startDate.HasValue)
                query = query.Where(pi => pi.Purchase.Date >= startDate.Value);
            if (endDate.HasValue)
                query = query.Where(pi => pi.Purchase.Date <= endDate.Value);
            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(pi => pi.CompanyId == companyId.Value);

            // Product Condition filter
            if (productConditionId.HasValue && productConditionId.Value > 0)
                query = query.Where(pi => pi.ProductConditionTypeId == productConditionId.Value);

            // Box filter
            if (!string.IsNullOrEmpty(box) && box != "All")
            {
                var boxValue = box == "Yes";
                query = query.Where(pi => pi.Box == boxValue);
            }

            // Certificate filter
            if (!string.IsNullOrEmpty(certificate) && certificate != "All")
            {
                var certificateValue = certificate == "Yes";
                query = query.Where(pi => pi.Certificate == certificateValue);
            }

            // Invoice filter
            if (!string.IsNullOrEmpty(invoice) && invoice != "All")
            {
                var invoiceValue = invoice == "Yes";
                query = query.Where(pi => pi.Invoice == invoiceValue);
            }

            // Tag filter
            if (!string.IsNullOrEmpty(tag) && tag != "All")
            {
                var tagValue = tag == "Yes";
                query = query.Where(pi => pi.Tag == tagValue);
            }

            // Note filter
            if (!string.IsNullOrEmpty(note))
            {
                query = query.Where(pi => pi.Purchase.Notes != null && pi.Purchase.Notes.Contains(note));
            }

            // IsSold filter
            if (!string.IsNullOrEmpty(isSold) && isSold != "All")
            {
                var isSoldValue = isSold == "Sold";
                query = query.Where(pi => pi.IsSold == isSoldValue);
            }

            // PaymentStatus filter
            if (!string.IsNullOrEmpty(paymentStatus) && paymentStatus != "All")
            {
                query = query.Where(pi => pi.PaymentStatus == paymentStatus);
            }

            var purchaseItems = await query
                .OrderByDescending(pi => pi.Purchase.Date)
                .ThenBy(pi => pi.Company.CompanyName)
                .ToListAsync();

            // Get sold prices for sold items
            var soldItemIds = purchaseItems.Where(pi => pi.IsSold).Select(pi => pi.Id).ToList();
            var saleItemsData = await _context.SaleItems
                .Where(si => si.IsActive && si.PurchaseItemId != null && soldItemIds.Contains(si.PurchaseItemId.Value))
                .Select(si => new { si.PurchaseItemId, si.Price })
                .ToListAsync();
            var soldPriceMap = saleItemsData.ToDictionary(x => x.PurchaseItemId!.Value, x => x.Price);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Company Purchase Report");

                // Header
                worksheet.Cell(1, 1).Value = "Company Purchase Record Report";
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                worksheet.Range(1, 1, 1, 15).Merge();

                // Filter Info
                int row = 2;
                if (startDate.HasValue || endDate.HasValue)
                {
                    var dateRange = "";
                    if (startDate.HasValue && endDate.HasValue)
                        dateRange = $"Period: {startDate.Value:dd/MM/yyyy} to {endDate.Value:dd/MM/yyyy}";
                    else if (startDate.HasValue)
                        dateRange = $"From: {startDate.Value:dd/MM/yyyy}";
                    else
                        dateRange = $"To: {endDate.Value:dd/MM/yyyy}";
                    worksheet.Cell(row, 1).Value = dateRange;
                    row++;
                }

                if (companyId.HasValue && companyId.Value > 0)
                {
                    var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == companyId.Value && (IsAdmin() || c.DepartmentId == GetRequiredDepartmentId()));
                    worksheet.Cell(row, 1).Value = $"Company: {company?.CompanyName}";
                    row++;
                }

                worksheet.Cell(row, 1).Value = $"Generated on: {DateTime.Now:dd/MM/yyyy HH:mm}";
                row++;

                // Summary
                worksheet.Cell(row, 1).Value = $"Total Purchases: {purchaseItems.Count}";
                row++;
                worksheet.Cell(row, 1).Value = $"Total Companies: {purchaseItems.Select(p => p.CompanyId).Distinct().Count()}";
                row++;
                worksheet.Cell(row, 1).Value = $"Total Purchase Value: {purchaseItems.Sum(p => p.Price):N2}";
                row++;
                worksheet.Cell(row, 1).Value = $"Sold Items: {purchaseItems.Count(p => p.IsSold)}";
                row++;
                worksheet.Cell(row, 1).Value = $"Available Items: {purchaseItems.Count(p => !p.IsSold)}";
                row += 2;

                // Column Headers
                int headerCol = 1;
                worksheet.Cell(row, headerCol++).Value = "Sr No.";
                if (IsAdmin())
                {
                    worksheet.Cell(row, headerCol++).Value = "Department";
                }
                worksheet.Cell(row, headerCol++).Value = "Date";
                worksheet.Cell(row, headerCol++).Value = "Purchase SR No";
                worksheet.Cell(row, headerCol++).Value = "Company";
                worksheet.Cell(row, headerCol++).Value = "Model No";
                worksheet.Cell(row, headerCol++).Value = "Serial No";
                worksheet.Cell(row, headerCol++).Value = "Reference No";
                worksheet.Cell(row, headerCol++).Value = "Condition";
                worksheet.Cell(row, headerCol++).Value = "Mfg Date";
                worksheet.Cell(row, headerCol++).Value = "Box";
                worksheet.Cell(row, headerCol++).Value = "Certificate";
                worksheet.Cell(row, headerCol++).Value = "Invoice";
                worksheet.Cell(row, headerCol++).Value = "Tag";
                worksheet.Cell(row, headerCol++).Value = "Party";
                worksheet.Cell(row, headerCol++).Value = "Price Type";
                worksheet.Cell(row, headerCol++).Value = "Price";
                worksheet.Cell(row, headerCol++).Value = "IsSold";
                worksheet.Cell(row, headerCol++).Value = "Sold Price";
                worksheet.Cell(row, headerCol++).Value = "Profit/Loss";
                worksheet.Cell(row, headerCol++).Value = "Payment Status";
                worksheet.Cell(row, headerCol++).Value = "Note";

                int totalColumns = headerCol - 1;
                worksheet.Range(row, 1, row, totalColumns).Style.Font.Bold = true;
                worksheet.Range(row, 1, row, totalColumns).Style.Fill.BackgroundColor = XLColor.LightBlue;

                // Data - Grouped by Company
                int srNo = 1;
                var groupedByCompany = purchaseItems.GroupBy(p => p.Company?.CompanyName ?? "Unknown").OrderBy(g => g.Key);

                foreach (var companyGroup in groupedByCompany)
                {
                    row++;
                    // Company Group Header
                    int priceCol = IsAdmin() ? 17 : 16;
                    int mergeToCol = priceCol - 1;
                    int totalCols = IsAdmin() ? 22 : 21;
                    int soldPriceCol = priceCol + 2; // Price + IsSold + Sold Price
                    int profitLossCol = priceCol + 3; // Price + IsSold + Sold Price + P/L

                    // Calculate group subtotals for Sold Price and Profit/Loss
                    var groupSoldPrice = companyGroup.Where(p => p.IsSold && soldPriceMap.ContainsKey(p.Id)).Sum(p => soldPriceMap[p.Id]);
                    var groupProfitLoss = companyGroup.Where(p => p.IsSold && soldPriceMap.ContainsKey(p.Id)).Sum(p => soldPriceMap[p.Id] - p.Price);

                    worksheet.Cell(row, 1).Value = companyGroup.Key;
                    worksheet.Range(row, 1, row, mergeToCol).Merge();
                    worksheet.Cell(row, priceCol).Value = companyGroup.Sum(p => p.Price);
                    worksheet.Cell(row, priceCol).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(row, soldPriceCol).Value = groupSoldPrice;
                    worksheet.Cell(row, soldPriceCol).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(row, profitLossCol).Value = groupProfitLoss;
                    worksheet.Cell(row, profitLossCol).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Range(row, 1, row, totalCols).Style.Font.Bold = true;
                    worksheet.Range(row, 1, row, totalCols).Style.Fill.BackgroundColor = XLColor.LightGray;

                    foreach (var item in companyGroup.OrderByDescending(p => p.Purchase.Date))
                    {
                        row++;
                        int col = 1;
                        worksheet.Cell(row, col++).Value = srNo;
                        if (IsAdmin())
                        {
                            worksheet.Cell(row, col++).Value = item.Purchase.Department?.DepartmentName ?? "-";
                        }
                        worksheet.Cell(row, col++).Value = item.Purchase.Date.ToString("dd/MM/yyyy");
                        worksheet.Cell(row, col++).Value = item.Purchase.SrNo;
                        worksheet.Cell(row, col++).Value = item.Company?.CompanyName ?? "-";
                        worksheet.Cell(row, col++).Value = item.ModelNo ?? "-";
                        worksheet.Cell(row, col++).Value = item.SerialNo ?? "-";
                        worksheet.Cell(row, col++).Value = item.ReferenceNo ?? "-";
                        worksheet.Cell(row, col++).Value = item.ProductConditionType?.Name ?? "-";
                        worksheet.Cell(row, col++).Value = FormatManufacturingDate(item.ManufacturingDate);
                        worksheet.Cell(row, col++).Value = item.Box ? "Yes" : "No";
                        worksheet.Cell(row, col++).Value = item.Certificate ? "Yes" : "No";
                        worksheet.Cell(row, col++).Value = item.Invoice ? "Yes" : "No";
                        worksheet.Cell(row, col++).Value = item.Tag ? "Yes" : "No";
                        worksheet.Cell(row, col++).Value = item.Purchase.Party?.PartyName ?? "-";
                        worksheet.Cell(row, col++).Value = item.Purchase.PriceType?.PriceType ?? "-";
                        worksheet.Cell(row, col).Value = item.Price;
                        worksheet.Cell(row, col++).Style.NumberFormat.Format = "#,##0.00";
                        worksheet.Cell(row, col++).Value = item.IsSold ? "Sold" : "Available";

                        // Sold Price column
                        if (item.IsSold && soldPriceMap.ContainsKey(item.Id))
                        {
                            worksheet.Cell(row, col).Value = soldPriceMap[item.Id];
                            worksheet.Cell(row, col++).Style.NumberFormat.Format = "#,##0.00";
                        }
                        else
                        {
                            worksheet.Cell(row, col++).Value = "-";
                        }

                        // Profit/Loss column
                        if (item.IsSold && soldPriceMap.ContainsKey(item.Id))
                        {
                            var profitLoss = soldPriceMap[item.Id] - item.Price;
                            worksheet.Cell(row, col).Value = profitLoss;
                            worksheet.Cell(row, col++).Style.NumberFormat.Format = "#,##0.00";
                        }
                        else
                        {
                            worksheet.Cell(row, col++).Value = "-";
                        }

                        worksheet.Cell(row, col++).Value = item.PaymentStatus ?? "N/A";
                        worksheet.Cell(row, col++).Value = item.Purchase.Notes ?? "-";

                        srNo++;
                    }
                }

                // Grand Total Row
                row++;
                int grandTotalPriceCol = IsAdmin() ? 17 : 16;
                int grandTotalSoldPriceCol = grandTotalPriceCol + 2;
                int grandTotalProfitLossCol = grandTotalPriceCol + 3;
                var grandSoldPrice = purchaseItems.Where(p => p.IsSold && soldPriceMap.ContainsKey(p.Id)).Sum(p => soldPriceMap[p.Id]);
                var grandProfitLoss = purchaseItems.Where(p => p.IsSold && soldPriceMap.ContainsKey(p.Id)).Sum(p => soldPriceMap[p.Id] - p.Price);

                worksheet.Cell(row, grandTotalPriceCol - 1).Value = "Grand Total:";
                worksheet.Cell(row, grandTotalPriceCol - 1).Style.Font.Bold = true;
                worksheet.Cell(row, grandTotalPriceCol).Value = purchaseItems.Sum(p => p.Price);
                worksheet.Cell(row, grandTotalPriceCol).Style.Font.Bold = true;
                worksheet.Cell(row, grandTotalPriceCol).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(row, grandTotalSoldPriceCol).Value = grandSoldPrice;
                worksheet.Cell(row, grandTotalSoldPriceCol).Style.Font.Bold = true;
                worksheet.Cell(row, grandTotalSoldPriceCol).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(row, grandTotalProfitLossCol).Value = grandProfitLoss;
                worksheet.Cell(row, grandTotalProfitLossCol).Style.Font.Bold = true;
                worksheet.Cell(row, grandTotalProfitLossCol).Style.NumberFormat.Format = "#,##0.00";

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"CompanyPurchaseReport_{DateTime.Now:yyyyMMdd}.xlsx");
                }
            }
        }

        // Export Company Purchase to PDF
        public async Task<IActionResult> ExportCompanyPurchaseToPdf(DateTime? startDate, DateTime? endDate, int? companyId,
            int? productConditionId, string? box, string? certificate, string? invoice, string? tag, string? note,
            string? isSold, string? paymentStatus)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var query = _context.PurchaseItems
                .Include(pi => pi.Purchase)
                    .ThenInclude(p => p.Party)
                .Include(pi => pi.Purchase)
                    .ThenInclude(d => d.Department)
                .Include(pi => pi.Purchase)
                    .ThenInclude(p => p.PriceType)
                .Include(pi => pi.Company)
                .Include(pi => pi.ProductConditionType)
                .Where(pi => pi.IsActive && pi.Purchase.IsActive && pi.Purchase.Type == "Watch" && (IsAdmin() || pi.Purchase.DepartmentId == GetRequiredDepartmentId()));

            // Apply filters
            if (startDate.HasValue)
                query = query.Where(pi => pi.Purchase.Date >= startDate.Value);
            if (endDate.HasValue)
                query = query.Where(pi => pi.Purchase.Date <= endDate.Value);
            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(pi => pi.CompanyId == companyId.Value);

            // Product Condition filter
            if (productConditionId.HasValue && productConditionId.Value > 0)
                query = query.Where(pi => pi.ProductConditionTypeId == productConditionId.Value);

            // Box filter
            if (!string.IsNullOrEmpty(box) && box != "All")
            {
                var boxValue = box == "Yes";
                query = query.Where(pi => pi.Box == boxValue);
            }

            // Certificate filter
            if (!string.IsNullOrEmpty(certificate) && certificate != "All")
            {
                var certificateValue = certificate == "Yes";
                query = query.Where(pi => pi.Certificate == certificateValue);
            }

            // Invoice filter
            if (!string.IsNullOrEmpty(invoice) && invoice != "All")
            {
                var invoiceValue = invoice == "Yes";
                query = query.Where(pi => pi.Invoice == invoiceValue);
            }

            // Tag filter
            if (!string.IsNullOrEmpty(tag) && tag != "All")
            {
                var tagValue = tag == "Yes";
                query = query.Where(pi => pi.Tag == tagValue);
            }

            // Note filter
            if (!string.IsNullOrEmpty(note))
            {
                query = query.Where(pi => pi.Purchase.Notes != null && pi.Purchase.Notes.Contains(note));
            }

            // IsSold filter
            if (!string.IsNullOrEmpty(isSold) && isSold != "All")
            {
                var isSoldValue = isSold == "Sold";
                query = query.Where(pi => pi.IsSold == isSoldValue);
            }

            // PaymentStatus filter
            if (!string.IsNullOrEmpty(paymentStatus) && paymentStatus != "All")
            {
                query = query.Where(pi => pi.PaymentStatus == paymentStatus);
            }

            var purchaseItems = await query
                .OrderByDescending(pi => pi.Purchase.Date)
                .ThenBy(pi => pi.Company.CompanyName)
                .ToListAsync();

            // Get sold prices for sold items
            var soldItemIds = purchaseItems.Where(pi => pi.IsSold).Select(pi => pi.Id).ToList();
            var saleItemsData = await _context.SaleItems
                .Where(si => si.IsActive && si.PurchaseItemId != null && soldItemIds.Contains(si.PurchaseItemId.Value))
                .Select(si => new { si.PurchaseItemId, si.Price })
                .ToListAsync();
            var soldPriceMap = saleItemsData.ToDictionary(x => x.PurchaseItemId!.Value, x => x.Price);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(7));

                    page.Header().Element(header =>
                    {
                        header.Column(col =>
                        {
                            col.Item().Text("Company Purchase Record Report").SemiBold().FontSize(16).FontColor(Colors.Blue.Medium);

                            if (startDate.HasValue || endDate.HasValue)
                            {
                                var dateRange = "";
                                if (startDate.HasValue && endDate.HasValue)
                                    dateRange = $"Period: {startDate.Value:dd/MM/yyyy} to {endDate.Value:dd/MM/yyyy}";
                                else if (startDate.HasValue)
                                    dateRange = $"From: {startDate.Value:dd/MM/yyyy}";
                                else
                                    dateRange = $"To: {endDate.Value:dd/MM/yyyy}";
                                col.Item().Text(dateRange).FontSize(9);
                            }

                            if (companyId.HasValue && companyId.Value > 0)
                            {
                                var company = _context.Companies.FirstOrDefault(c => c.Id == companyId.Value && (IsAdmin() || c.DepartmentId == GetRequiredDepartmentId()));
                                col.Item().Text($"Company: {company?.CompanyName}").FontSize(9);
                            }

                            col.Item().Text($"Generated on: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(8);
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Text($"Total Purchases: {purchaseItems.Count}");
                                row.RelativeItem().Text($"Sold: {purchaseItems.Count(p => p.IsSold)}");
                                row.RelativeItem().Text($"Available: {purchaseItems.Count(p => !p.IsSold)}");
                                row.RelativeItem().Text($"Total Value: {purchaseItems.Sum(p => p.Price):N2}");
                            });
                            col.Item().PaddingVertical(3).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        });
                    });

                    page.Content().PaddingVertical(3).Column(column =>
                    {
                        var groupedByCompany = purchaseItems.GroupBy(p => p.Company?.CompanyName ?? "Unknown").OrderBy(g => g.Key);
                        int srNo = 1;

                        foreach (var companyGroup in groupedByCompany)
                        {
                            // Calculate group subtotals
                            var groupSoldPrice = companyGroup.Where(p => p.IsSold && soldPriceMap.ContainsKey(p.Id)).Sum(p => soldPriceMap[p.Id]);
                            var groupProfitLoss = companyGroup.Where(p => p.IsSold && soldPriceMap.ContainsKey(p.Id)).Sum(p => soldPriceMap[p.Id] - p.Price);

                            // Company Header
                            column.Item().PaddingTop(5).Row(row =>
                            {
                                row.RelativeItem().Text($"{companyGroup.Key}").Bold().FontSize(9);
                                row.ConstantItem(80).AlignRight().Text($"Price: {companyGroup.Sum(p => p.Price):N2}").Bold().FontSize(8);
                                row.ConstantItem(80).AlignRight().Text($"Sold: {groupSoldPrice:N2}").Bold().FontSize(8);
                                row.ConstantItem(80).AlignRight().Text($"P/L: {groupProfitLoss:N2}").Bold().FontSize(8);
                            });

                            // Company Items Table
                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(22);   // Sr No
                                    if (IsAdmin())
                                    {
                                        columns.RelativeColumn(1.3f); // Department
                                    }
                                    columns.ConstantColumn(48);   // Date
                                    columns.ConstantColumn(35);   // SR No
                                    columns.RelativeColumn(1.3f); // Model
                                    columns.RelativeColumn(1.3f); // Serial
                                    columns.RelativeColumn(1.2f); // Reference No
                                    columns.RelativeColumn(0.8f); // Condition
                                    columns.RelativeColumn(0.5f); // Box
                                    columns.RelativeColumn(0.5f); // Certificate
                                    columns.RelativeColumn(0.5f); // Invoice
                                    columns.RelativeColumn(0.5f); // Tag
                                    columns.RelativeColumn(1.2f); // Party
                                    columns.RelativeColumn(0.8f); // Price Type
                                    columns.ConstantColumn(55);   // Price
                                    columns.ConstantColumn(40);   // IsSold
                                    columns.ConstantColumn(55);   // Sold Price
                                    columns.ConstantColumn(50);   // Profit/Loss
                                    columns.RelativeColumn(1.2f); // Note
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Element(HeaderStyle).Text("Sr");
                                    if (IsAdmin())
                                    {
                                        header.Cell().Element(HeaderStyle).Text("Dept.");
                                    }
                                    header.Cell().Element(HeaderStyle).Text("Date");
                                    header.Cell().Element(HeaderStyle).Text("SR No");
                                    header.Cell().Element(HeaderStyle).Text("Model");
                                    header.Cell().Element(HeaderStyle).Text("Serial");
                                    header.Cell().Element(HeaderStyle).Text("Ref. No");
                                    header.Cell().Element(HeaderStyle).Text("Cond.");
                                    header.Cell().Element(HeaderStyle).Text("Box");
                                    header.Cell().Element(HeaderStyle).Text("Cert.");
                                    header.Cell().Element(HeaderStyle).Text("Inv.");
                                    header.Cell().Element(HeaderStyle).Text("Tag");
                                    header.Cell().Element(HeaderStyle).Text("Party");
                                    header.Cell().Element(HeaderStyle).Text("Type");
                                    header.Cell().Element(HeaderStyle).AlignRight().Text("Price");
                                    header.Cell().Element(HeaderStyle).PaddingLeft(5).Text("IsSold");
                                    header.Cell().Element(HeaderStyle).AlignRight().Text("Sold Pr.");
                                    header.Cell().Element(HeaderStyle).AlignRight().Text("P/L");
                                    header.Cell().Element(HeaderStyle).Text("Note");

                                    static IContainer HeaderStyle(IContainer container)
                                    {
                                        return container.DefaultTextStyle(x => x.SemiBold())
                                            .PaddingVertical(2)
                                            .BorderBottom(1)
                                            .BorderColor(Colors.Black);
                                    }
                                });

                                foreach (var item in companyGroup.OrderByDescending(p => p.Purchase.Date))
                                {
                                    table.Cell().Element(CellStyle).Text(srNo.ToString());
                                    if (IsAdmin())
                                    {
                                        table.Cell().Element(CellStyle).Text(item.Purchase.Department?.DepartmentName ?? "-");
                                    }
                                    table.Cell().Element(CellStyle).Text(item.Purchase.Date.ToString("dd/MM/yy"));
                                    table.Cell().Element(CellStyle).Text(item.Purchase.SrNo.ToString());
                                    table.Cell().Element(CellStyle).Text(item.ModelNo ?? "-");
                                    table.Cell().Element(CellStyle).Text(item.SerialNo ?? "-");
                                    table.Cell().Element(CellStyle).Text(item.ReferenceNo ?? "-");
                                    table.Cell().Element(CellStyle).Text(item.ProductConditionType?.Name ?? "-");
                                    table.Cell().Element(CellStyle).Text(item.Box ? "Yes" : "No");
                                    table.Cell().Element(CellStyle).Text(item.Certificate ? "Yes" : "No");
                                    table.Cell().Element(CellStyle).Text(item.Invoice ? "Yes" : "No");
                                    table.Cell().Element(CellStyle).Text(item.Tag ? "Yes" : "No");
                                    table.Cell().Element(CellStyle).Text(item.Purchase.Party?.PartyName ?? "-");
                                    table.Cell().Element(CellStyle).Text(item.Purchase.PriceType?.PriceType ?? "-");
                                    table.Cell().Element(CellStyle).AlignRight().Text(item.Price.ToString("N2"));
                                    table.Cell().Element(CellStyle).PaddingLeft(5).Text(item.IsSold ? "Sold" : "Avail.");

                                    // Sold Price
                                    if (item.IsSold && soldPriceMap.ContainsKey(item.Id))
                                    {
                                        table.Cell().Element(CellStyle).AlignRight().Text(soldPriceMap[item.Id].ToString("N2"));
                                    }
                                    else
                                    {
                                        table.Cell().Element(CellStyle).Text("-");
                                    }

                                    // Profit/Loss
                                    if (item.IsSold && soldPriceMap.ContainsKey(item.Id))
                                    {
                                        var profitLoss = soldPriceMap[item.Id] - item.Price;
                                        table.Cell().Element(CellStyle).AlignRight().Text(profitLoss.ToString("N2"));
                                    }
                                    else
                                    {
                                        table.Cell().Element(CellStyle).Text("-");
                                    }

                                    table.Cell().Element(CellStyle).Text(item.Purchase.Notes ?? "-");

                                    srNo++;
                                }

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.PaddingVertical(1.5f)
                                        .BorderBottom(0.5f)
                                        .BorderColor(Colors.Grey.Lighten2);
                                }
                            });
                        }

                        // Grand Total
                        var pdfGrandSoldPrice = purchaseItems.Where(p => p.IsSold && soldPriceMap.ContainsKey(p.Id)).Sum(p => soldPriceMap[p.Id]);
                        var pdfGrandProfitLoss = purchaseItems.Where(p => p.IsSold && soldPriceMap.ContainsKey(p.Id)).Sum(p => soldPriceMap[p.Id] - p.Price);
                        column.Item().PaddingTop(10).Row(row =>
                        {
                            row.RelativeItem().AlignRight().Text("Grand Total:").Bold().FontSize(10);
                            row.ConstantItem(80).AlignRight().Text($"Price: {purchaseItems.Sum(p => p.Price):N2}").Bold().FontSize(9);
                            row.ConstantItem(80).AlignRight().Text($"Sold: {pdfGrandSoldPrice:N2}").Bold().FontSize(9);
                            row.ConstantItem(80).AlignRight().Text($"P/L: {pdfGrandProfitLoss:N2}").Bold().FontSize(9);
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });

            var pdfBytes = document.GeneratePdf();
            return File(pdfBytes, "application/pdf", $"CompanyPurchaseReport_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}

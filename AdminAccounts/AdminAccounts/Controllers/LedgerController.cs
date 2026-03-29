using AdminAccounts.Attribute;
using AdminAccounts.Data;
using AdminAccounts.Helpers;
using AdminAccounts.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Data;

namespace AdminAccounts.Controllers
{
    [SessionAuthorize]
    public class LedgerController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public LedgerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ledger/AccountLedger
        public IActionResult AccountLedger()
        {
            LoadAccountDropdown();
            return View();
        }

        // POST: Ledger/AccountLedger
        [HttpPost]
        public async Task<IActionResult> AccountLedger(int accountId, DateTime fromDate, DateTime toDate)
        {
            if (accountId == 0)
            {
                ModelState.AddModelError("", "Please select an account");
                LoadAccountDropdown();
                return View();
            }

            var ledgerData = await GetAccountLedgerData(accountId, fromDate, toDate);
            ViewBag.SelectedAccountId = accountId;
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            LoadAccountDropdown();
            return View(ledgerData);
        }

        // GET: Ledger/PartyLedger
        public IActionResult PartyLedger()
        {
            LoadPartyDropdown();
            return View();
        }

        // POST: Ledger/PartyLedger
        [HttpPost]
        public async Task<IActionResult> PartyLedger(List<int> partyIds, DateTime fromDate, DateTime toDate)
        {
            if (partyIds == null || partyIds.Count == 0)
            {
                ModelState.AddModelError("", "Please select at least one party");
                LoadPartyDropdown();
                return View();
            }

            var ledgerData = await GetPartyLedgerData(partyIds, fromDate, toDate);
            ViewBag.PartyIds = partyIds;
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            LoadPartyDropdown();
            return View(ledgerData);
        }

        // Export Account Ledger to Excel
        public async Task<IActionResult> ExportAccountLedgerToExcel(int accountId, DateTime fromDate, DateTime toDate)
        {
            var ledgerData = await GetAccountLedgerData(accountId, fromDate, toDate);
            var account = await _context.Accounts.Include(a => a.PriceType).FirstOrDefaultAsync(a => a.Id == accountId && a.DepartmentId == GetRequiredDepartmentId());

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Account Ledger");

                // Header
                worksheet.Cell(1, 1).Value = "Account Ledger Report";
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                worksheet.Range(1, 1, 1, 6).Merge();

                worksheet.Cell(2, 1).Value = $"Account: {account?.AccountName} ({account?.PriceType?.PriceType})";
                worksheet.Cell(3, 1).Value = $"Period: {fromDate:dd/MM/yyyy} to {toDate:dd/MM/yyyy}";

                // Debit Section
                int row = 5;
                worksheet.Cell(row, 1).Value = "DEBIT";
                worksheet.Cell(row, 1).Style.Font.Bold = true;
                worksheet.Cell(row, 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                worksheet.Range(row, 1, row, 3).Merge();

                row++;
                worksheet.Cell(row, 1).Value = "Date";
                worksheet.Cell(row, 2).Value = "Title";
                worksheet.Cell(row, 3).Value = "Amount";
                worksheet.Range(row, 1, row, 3).Style.Font.Bold = true;
                worksheet.Range(row, 1, row, 3).Style.Fill.BackgroundColor = XLColor.LightBlue;

                row++;
                worksheet.Cell(row, 1).Value = fromDate.ToString("dd/MM/yyyy");
                worksheet.Cell(row, 2).Value = "Opening Balance";
                worksheet.Cell(row, 3).Value = ledgerData.OpeningBalance;
                worksheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";

                foreach (var item in ledgerData.DebitEntries)
                {
                    row++;
                    worksheet.Cell(row, 1).Value = item.Date.ToString("dd/MM/yyyy");
                    worksheet.Cell(row, 2).Value = item.Title;
                    worksheet.Cell(row, 3).Value = item.Amount;
                    worksheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
                }

                row++;
                worksheet.Cell(row, 2).Value = "Total Debit";
                worksheet.Cell(row, 2).Style.Font.Bold = true;
                worksheet.Cell(row, 3).Value = ledgerData.TotalDebit;
                worksheet.Cell(row, 3).Style.Font.Bold = true;
                worksheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";

                // Credit Section
                row = 5;
                worksheet.Cell(row, 4).Value = "CREDIT";
                worksheet.Cell(row, 4).Style.Font.Bold = true;
                worksheet.Cell(row, 4).Style.Fill.BackgroundColor = XLColor.LightGray;
                worksheet.Range(row, 4, row, 6).Merge();

                row++;
                worksheet.Cell(row, 4).Value = "Date";
                worksheet.Cell(row, 5).Value = "Title";
                worksheet.Cell(row, 6).Value = "Amount";
                worksheet.Range(row, 4, row, 6).Style.Font.Bold = true;
                worksheet.Range(row, 4, row, 6).Style.Fill.BackgroundColor = XLColor.LightBlue;

                row++;
                foreach (var item in ledgerData.CreditEntries)
                {
                    worksheet.Cell(row, 4).Value = item.Date.ToString("dd/MM/yyyy");
                    worksheet.Cell(row, 5).Value = item.Title;
                    worksheet.Cell(row, 6).Value = item.Amount;
                    worksheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";
                    row++;
                }

                worksheet.Cell(row, 5).Value = "Total Credit";
                worksheet.Cell(row, 5).Style.Font.Bold = true;
                worksheet.Cell(row, 6).Value = ledgerData.TotalCredit;
                worksheet.Cell(row, 6).Style.Font.Bold = true;
                worksheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";

                // Closing Balance
                row += 2;
                worksheet.Cell(row, 1).Value = "Closing Balance";
                worksheet.Cell(row, 1).Style.Font.Bold = true;
                worksheet.Cell(row, 1).Style.Font.FontSize = 14;
                worksheet.Cell(row, 3).Value = ledgerData.ClosingBalance;
                worksheet.Cell(row, 3).Style.Font.Bold = true;
                worksheet.Cell(row, 3).Style.Font.FontSize = 14;
                worksheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"AccountLedger_{account?.AccountName}_{DateTime.Now:yyyyMMdd}.xlsx");
                }
            }
        }

        // Export Party Ledger to Excel
        public async Task<IActionResult> ExportPartyLedgerToExcel(List<int> partyIds, DateTime fromDate, DateTime toDate)
        {
            var ledgerData = await GetPartyLedgerData(partyIds, fromDate, toDate);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Party Ledger");

                // Header
                worksheet.Cell(1, 1).Value = "Party Ledger Report";
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                worksheet.Range(1, 1, 1, 5).Merge();

                worksheet.Cell(2, 1).Value = $"Period: {fromDate:dd/MM/yyyy} to {toDate:dd/MM/yyyy}";

                int row = 4;
                worksheet.Cell(row, 1).Value = "Date";
                worksheet.Cell(row, 2).Value = "Title";
                worksheet.Cell(row, 3).Value = "Debit Amount";
                worksheet.Cell(row, 4).Value = "Credit Amount";
                worksheet.Cell(row, 5).Value = "Closing Balance";
                worksheet.Range(row, 1, row, 5).Style.Font.Bold = true;
                worksheet.Range(row, 1, row, 5).Style.Fill.BackgroundColor = XLColor.LightBlue;

                foreach (var entry in ledgerData)
                {
                    row++;
                    worksheet.Cell(row, 1).Value = entry.Date.ToString("dd/MM/yyyy");
                    worksheet.Cell(row, 2).Value = entry.Title;
                    worksheet.Cell(row, 3).Value = entry.DebitAmount;
                    worksheet.Cell(row, 4).Value = entry.CreditAmount;
                    worksheet.Cell(row, 5).Value = entry.ClosingBalance;

                    worksheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"PartyLedger_{DateTime.Now:yyyyMMdd}.xlsx");
                }
            }
        }
        // Export Account Ledger to PDF
        public async Task<IActionResult> ExportAccountLedgerToPdf(int accountId, DateTime fromDate, DateTime toDate)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            var ledgerData = await GetAccountLedgerData(accountId, fromDate, toDate);
            var account = await _context.Accounts.Include(a => a.PriceType).FirstOrDefaultAsync(a => a.Id == accountId && a.DepartmentId == GetRequiredDepartmentId());

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(header =>
                    {
                        header.Column(col =>
                        {
                            col.Item().Text("Account Ledger Report").SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);
                            col.Item().Text($"Account: {account?.AccountName} ({account?.PriceType?.PriceType})").FontSize(14);
                            col.Item().Text($"Period: {fromDate:dd/MM/yyyy} to {toDate:dd/MM/yyyy}").FontSize(12);
                            col.Item().PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        });
                    });

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        column.Item().Row(row =>
                        {
                            // Debit Table
                            row.RelativeItem().PaddingRight(5).Column(col =>
                            {
                                col.Item().Text("DEBIT").Bold().FontSize(12).FontColor(Colors.Blue.Medium);
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(4);
                                        columns.RelativeColumn(2);
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Element(CellStyle).Text("Date");
                                        header.Cell().Element(CellStyle).Text("Title");
                                        header.Cell().Element(CellStyle).AlignRight().Text("Amount");

                                        static IContainer CellStyle(IContainer container)
                                        {
                                            return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten1);
                                        }
                                    });

                                    // Opening Balance
                                    table.Cell().Element(CellStyle).Text(fromDate.ToString("dd/MM/yyyy"));
                                    table.Cell().Element(CellStyle).Text("Opening Balance");
                                    table.Cell().Element(CellStyle).AlignRight().Text(ledgerData.OpeningBalance.ToString("N2"));

                                    foreach (var item in ledgerData.DebitEntries)
                                    {
                                        table.Cell().Element(CellStyle).Text(item.Date.ToString("dd/MM/yyyy"));
                                        table.Cell().Element(CellStyle).Text(item.Title);
                                        table.Cell().Element(CellStyle).AlignRight().Text(item.Amount.ToString("N2"));
                                    }

                                    // Total Debit
                                    table.Cell().ColumnSpan(2).Element(FooterStyle).Text("Total Debit");
                                    table.Cell().Element(FooterStyle).AlignRight().Text(ledgerData.TotalDebit.ToString("N2"));

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.PaddingVertical(2).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                                    }

                                    static IContainer FooterStyle(IContainer container)
                                    {
                                        return container.DefaultTextStyle(x => x.Bold()).PaddingVertical(5).BorderTop(1).BorderColor(Colors.Black);
                                    }
                                });
                            });

                            // Credit Table
                            row.RelativeItem().PaddingLeft(5).Column(col =>
                            {
                                col.Item().Text("CREDIT").Bold().FontSize(12).FontColor(Colors.Red.Medium);
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(4);
                                        columns.RelativeColumn(2);
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Element(CellStyle).Text("Date");
                                        header.Cell().Element(CellStyle).Text("Title");
                                        header.Cell().Element(CellStyle).AlignRight().Text("Amount");

                                        static IContainer CellStyle(IContainer container)
                                        {
                                            return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten1);
                                        }
                                    });

                                    foreach (var item in ledgerData.CreditEntries)
                                    {
                                        table.Cell().Element(CellStyle).Text(item.Date.ToString("dd/MM/yyyy"));
                                        table.Cell().Element(CellStyle).Text(item.Title);
                                        table.Cell().Element(CellStyle).AlignRight().Text(item.Amount.ToString("N2"));
                                    }

                                    // Total Credit
                                    table.Cell().ColumnSpan(2).Element(FooterStyle).Text("Total Credit");
                                    table.Cell().Element(FooterStyle).AlignRight().Text(ledgerData.TotalCredit.ToString("N2"));

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.PaddingVertical(2).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                                    }

                                    static IContainer FooterStyle(IContainer container)
                                    {
                                        return container.DefaultTextStyle(x => x.Bold()).PaddingVertical(5).BorderTop(1).BorderColor(Colors.Black);
                                    }
                                });
                            });
                        });

                        column.Item().PaddingTop(20).Row(row =>
                        {
                            row.RelativeItem().Text("Closing Balance:").FontSize(14).Bold();
                            row.RelativeItem().AlignRight().Text(ledgerData.ClosingBalance.ToString("N2")).FontSize(14).Bold().FontColor(ledgerData.ClosingBalance >= 0 ? Colors.Green.Medium : Colors.Red.Medium);
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                    });
                });
            });

            var stream = new MemoryStream();
            document.GeneratePdf(stream);
            stream.Position = 0;
            return File(stream, "application/pdf", $"AccountLedger_{account?.AccountName}_{DateTime.Now:yyyyMMdd}.pdf");
        }

        // Export Party Ledger to PDF
        public async Task<IActionResult> ExportPartyLedgerToPdf(List<int> partyIds, DateTime fromDate, DateTime toDate)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            var ledgerData = await GetPartyLedgerData(partyIds, fromDate, toDate);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(header =>
                    {
                        header.Column(col =>
                        {
                            col.Item().Text("Party Ledger Report").SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);
                            col.Item().Text($"Period: {fromDate:dd/MM/yyyy} to {toDate:dd/MM/yyyy}").FontSize(12);
                            col.Item().PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        });
                    });

                    page.Content().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Date");
                            header.Cell().Element(CellStyle).Text("Title");
                            header.Cell().Element(CellStyle).AlignRight().Text("Debit");
                            header.Cell().Element(CellStyle).AlignRight().Text("Credit");
                            header.Cell().Element(CellStyle).AlignRight().Text("Balance");

                            static IContainer CellStyle(IContainer container)
                            {
                                return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten1).Background(Colors.Grey.Lighten3);
                            }
                        });

                        string currentParty = "";
                        decimal finalBalance = 0;

                        foreach (var entry in ledgerData)
                        {
                            if (currentParty != entry.PartyName)
                            {
                                if (!string.IsNullOrEmpty(currentParty))
                                {
                                    table.Cell().ColumnSpan(4).Element(SubHeaderStyle).AlignRight().Text($"Final Balance for {currentParty}:");
                                    table.Cell().Element(SubHeaderStyle).AlignRight().Text(finalBalance.ToString("N2"));
                                }
                                currentParty = entry.PartyName;
                                table.Cell().ColumnSpan(5).Element(PartyHeaderStyle).Text($"Party: {entry.PartyName}");
                            }

                            finalBalance = entry.ClosingBalance;

                            table.Cell().Element(CellStyle).Text(entry.Date.ToString("dd/MM/yyyy"));
                            table.Cell().Element(CellStyle).Text(entry.Title);
                            table.Cell().Element(CellStyle).AlignRight().Text(entry.DebitAmount > 0 ? entry.DebitAmount.ToString("N2") : "-");
                            table.Cell().Element(CellStyle).AlignRight().Text(entry.CreditAmount > 0 ? entry.CreditAmount.ToString("N2") : "-");
                            table.Cell().Element(CellStyle).AlignRight().Text(entry.ClosingBalance.ToString("N2"));

                            static IContainer CellStyle(IContainer container)
                            {
                                return container.PaddingVertical(2).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                            }

                            static IContainer PartyHeaderStyle(IContainer container)
                            {
                                return container.PaddingTop(10).PaddingBottom(5).DefaultTextStyle(x => x.Bold().FontSize(11)).Background(Colors.Blue.Lighten5);
                            }

                            static IContainer SubHeaderStyle(IContainer container)
                            {
                                return container.PaddingVertical(5).DefaultTextStyle(x => x.Bold()).Background(Colors.Grey.Lighten4);
                            }
                        }

                        if (!string.IsNullOrEmpty(currentParty))
                        {
                            table.Cell().ColumnSpan(4).Element(SubHeaderStyle).AlignRight().Text($"Final Balance for {currentParty}:");
                            table.Cell().Element(SubHeaderStyle).AlignRight().Text(finalBalance.ToString("N2"));

                            static IContainer SubHeaderStyle(IContainer container)
                            {
                                return container.PaddingVertical(5).DefaultTextStyle(x => x.Bold()).Background(Colors.Grey.Lighten4);
                            }
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                    });
                });
            });

            var stream = new MemoryStream();
            document.GeneratePdf(stream);
            stream.Position = 0;
            return File(stream, "application/pdf", $"PartyLedger_{DateTime.Now:yyyyMMdd}.pdf");
        }

        #region Private Helper Methods

        private async Task<AccountLedgerViewModel> GetAccountLedgerData(int accountId, DateTime fromDate, DateTime toDate)
        {
            var account = await _context.Accounts
                .Include(a => a.PriceType)
                .FirstOrDefaultAsync(a => a.Id == accountId && (IsAdmin() || a.DepartmentId == GetRequiredDepartmentId()));

            var ledger = new AccountLedgerViewModel
            {
                AccountId = accountId,
                AccountName = account?.AccountName,
                PriceType = account?.PriceType?.PriceType,
                FromDate = fromDate,
                ToDate = toDate,
                DebitEntries = new List<LedgerEntry>(),
                CreditEntries = new List<LedgerEntry>()
            };

            // Calculate opening balance (transactions before fromDate)
            var paymentsInBefore = await _context.Payments
                .Where(p => p.AccountId == accountId && p.Type == "In" && p.Date < fromDate && p.IsActive && (IsAdmin() || p.DepartmentId == GetRequiredDepartmentId()))
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            var incomesBefore = await _context.Incomes
                .Where(i => i.AccountId == accountId && i.Date < fromDate && i.IsActive && (IsAdmin() || i.DepartmentId == GetRequiredDepartmentId()))
                .SumAsync(i => (decimal?)i.Amount) ?? 0;

            //var AccounttransferInBefore = await _context.AccountTransfers
            //    .Where(i => i.ToAccountId == accountId && i.Date < fromDate && i.IsActive && (IsAdmin() || i.DepartmentId == GetRequiredDepartmentId()))
            //    .SumAsync(i => (decimal?)i.Amount) ?? 0;

            var AccounttransferInBefore = await _context.AccountTransfers
                .Where(i => i.ToAccountId == accountId && i.Date < fromDate && i.IsActive)
                .SumAsync(i => (decimal?)i.Amount) ?? 0;

            var paymentsOutBefore = await _context.Payments
                .Where(p => p.AccountId == accountId && p.Type == "Out" && p.Date < fromDate && p.IsActive && (IsAdmin() || p.DepartmentId == GetRequiredDepartmentId()))
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            var expensesBefore = await _context.Expenses
                .Where(e => e.AccountId == accountId && e.Date < fromDate && e.IsActive && (IsAdmin() || e.DepartmentId == GetRequiredDepartmentId()))
                .SumAsync(e => (decimal?)e.Amount) ?? 0;

            //var AccounttransferOutBefore = await _context.AccountTransfers
            //    .Where(i => i.FromAccountId == accountId && i.Date < fromDate && i.IsActive && (IsAdmin() || i.DepartmentId == GetRequiredDepartmentId()))
            //    .SumAsync(i => (decimal?)i.Amount) ?? 0;

            var AccounttransferOutBefore = await _context.AccountTransfers
                .Where(i => i.FromAccountId == accountId && i.Date < fromDate && i.IsActive)
                .SumAsync(i => (decimal?)i.Amount) ?? 0;

            ledger.OpeningBalance = (account?.OpeningBalance ?? 0) + paymentsInBefore + incomesBefore + AccounttransferInBefore - paymentsOutBefore - expensesBefore - AccounttransferInBefore;

            // Get Payment In transactions
            var paymentsIn = await _context.Payments
                .Where(p => p.AccountId == accountId && p.Type == "In" &&
                           p.Date >= fromDate && p.Date <= toDate && p.IsActive && (IsAdmin() || p.DepartmentId == GetRequiredDepartmentId()))
                .Select(p => new LedgerEntry
                {
                    Date = p.Date,
                    EntryDate = p.CreatedDate,
                    Title = $"PYMT In - {p.Party.PartyName} - {p.Notes}",
                    Amount = p.Amount
                })
                .ToListAsync();

            ledger.DebitEntries.AddRange(paymentsIn);

            // Get Income transactions
            var incomes = await _context.Incomes
                .Where(i => i.AccountId == accountId &&
                           i.Date >= fromDate && i.Date <= toDate && i.IsActive && (IsAdmin() || i.DepartmentId == GetRequiredDepartmentId()))
                .Select(i => new LedgerEntry
                {
                    Date = i.Date,
                    EntryDate = i.CreatedDate,
                    Title = $"Income - {i.IncomeSource} - {i.Notes}",
                    Amount = i.Amount
                })
                .ToListAsync();

            ledger.DebitEntries.AddRange(incomes);

            // Get Accounttransfer In transactions
            //var AccounttransferIn = await _context.AccountTransfers
            //    .Where(i => i.ToAccountId == accountId &&
            //               i.Date >= fromDate && i.Date <= toDate && i.IsActive && (IsAdmin() || i.DepartmentId == GetRequiredDepartmentId()))
            //    .OrderBy(i => i.Date)
            //    .Select(i => new LedgerEntry
            //    {
            //        Date = i.Date,
            //        Title = $"Accounttransfer from {i.FromAccount}",
            //        Amount = i.FinalAmount
            //    })
            //    .ToListAsync();

            //ledger.DebitEntries.AddRange(AccounttransferIn);
            var AccounttransferIn = await _context.AccountTransfers
                .Include(a => a.FromAccount)
                .Where(i => i.ToAccountId == accountId &&
                           i.Date >= fromDate && i.Date <= toDate && i.IsActive)
                .Select(i => new LedgerEntry
                {
                    Date = i.Date,
                    EntryDate = i.CreatedDate,
                    Title = (IsAdmin()
                    ? $"Accounttransfer from - {i.FromAccount.Department.DepartmentName} -> {i.FromAccount.AccountName} - {i.Notes}"
                        : (i.FromAccount.Department.Id != GetRequiredDepartmentId()
                            ? $"Accounttransfer from - {i.FromAccount.Department.DepartmentName} -> {i.FromAccount.AccountName} - {i.Notes}"
                            : $"Accounttransfer from {i.FromAccount} - {i.Notes}"
                        )
                    ),
                    Amount = i.FinalAmount
                })
                .ToListAsync();

            ledger.DebitEntries.AddRange(AccounttransferIn);

            // Get Payment Out transactions
            var paymentsOut = await _context.Payments
                .Where(p => p.AccountId == accountId && p.Type == "Out" &&
                           p.Date >= fromDate && p.Date <= toDate && p.IsActive && (IsAdmin() || p.DepartmentId == GetRequiredDepartmentId()))
                .Select(p => new LedgerEntry
                {
                    Date = p.Date,
                    EntryDate = p.CreatedDate,
                    Title = $"PYMT Out - {p.Party.PartyName} - {p.Notes}",
                    Amount = p.Amount
                })
                .ToListAsync();

            ledger.CreditEntries.AddRange(paymentsOut);

            // Get Expense transactions
            var expenses = await _context.Expenses
                .Where(e => e.AccountId == accountId &&
                           e.Date >= fromDate && e.Date <= toDate && e.IsActive && (IsAdmin() || e.DepartmentId == GetRequiredDepartmentId()))
                .Select(e => new LedgerEntry
                {
                    Date = e.Date,
                    EntryDate = e.CreatedDate,
                    Title = $"Expense - {e.ExpenseName} - {e.Notes}",
                    Amount = e.Amount
                })
                .ToListAsync();

            ledger.CreditEntries.AddRange(expenses);

            // Get Accounttransfer Out transactions
            //var AccounttransferOut = await _context.AccountTransfers
            //    .Where(i => i.FromAccountId == accountId &&
            //               i.Date >= fromDate && i.Date <= toDate && i.IsActive && (IsAdmin() || i.DepartmentId == GetRequiredDepartmentId()))
            //    .OrderBy(i => i.Date)
            //    .Select(i => new LedgerEntry
            //    {
            //        Date = i.Date,
            //        Title = $"Accounttransfer to - {i.ToAccount}",
            //        Amount = i.Amount
            //    })
            //    .ToListAsync();

            //ledger.CreditEntries.AddRange(AccounttransferOut);
            var AccounttransferOut = await _context.AccountTransfers
                .Include(a => a.ToAccount)
                .Where(i => i.FromAccountId == accountId &&
                           i.Date >= fromDate && i.Date <= toDate && i.IsActive)
                .Select(i => new LedgerEntry
                {
                    Date = i.Date,
                    EntryDate = i.CreatedDate,
                    Title = (IsAdmin()
                    ? $"Accounttransfer to - {i.ToAccount.Department.DepartmentName} -> {i.ToAccount.AccountName} - {i.Notes}"
                        : (i.ToAccount.Department.Id != GetRequiredDepartmentId()
                            ? $"Accounttransfer to - {i.ToAccount.Department.DepartmentName} -> {i.ToAccount.AccountName} - {i.Notes}"
                            : $"Accounttransfer to {i.ToAccount} - {i.Notes}"
                        )
                    ),
                    Amount = i.Amount
                })
                .ToListAsync();

            ledger.CreditEntries.AddRange(AccounttransferOut);
            // Sort entries by Date first, then by EntryDate for same-date entries
            ledger.DebitEntries = ledger.DebitEntries.OrderBy(e => e.Date).ThenBy(e => e.EntryDate).ToList();
            ledger.CreditEntries = ledger.CreditEntries.OrderBy(e => e.Date).ThenBy(e => e.EntryDate).ToList();

            // Calculate totals
            ledger.TotalDebit = ledger.OpeningBalance + ledger.DebitEntries.Sum(e => e.Amount);
            ledger.TotalCredit = ledger.CreditEntries.Sum(e => e.Amount);
            ledger.ClosingBalance = ledger.TotalDebit - ledger.TotalCredit;

            return ledger;
        }

        private async Task<List<PartyLedgerEntry>> GetPartyLedgerData(List<int> partyIds, DateTime fromDate, DateTime toDate)
        {
            var ledgerEntries = new List<PartyLedgerEntry>();

            foreach (var partyId in partyIds)
            {
                var party = await _context.Parties.FirstOrDefaultAsync(p => p.Id == partyId && (IsAdmin() || p.DepartmentId == GetRequiredDepartmentId()));
                if (party == null) continue;

                // Calculate opening balance
                var purchasesBefore = await _context.Purchases
                    .Where(p => p.PartyId == partyId && p.Date < fromDate && p.IsActive && (IsAdmin() || p.DepartmentId == GetRequiredDepartmentId()))
                    .SumAsync(p => (decimal?)p.FinalAmount) ?? 0;

                var salesBefore = await _context.Sales
                    .Where(s => s.PartyId == partyId && s.Date < fromDate && s.IsActive && (IsAdmin() || s.DepartmentId == GetRequiredDepartmentId()))
                    .SumAsync(s => (decimal?)s.FinalAmount) ?? 0;

                var paymentsOutBefore = await _context.Payments
                    .Where(p => p.PartyId == partyId && p.Type == "Out" && p.Date < fromDate && p.IsActive && (IsAdmin() || p.DepartmentId == GetRequiredDepartmentId()))
                    .SumAsync(p => (decimal?)p.FinalAmount) ?? 0;

                var paymentsInBefore = await _context.Payments
                    .Where(p => p.PartyId == partyId && p.Type == "In" && p.Date < fromDate && p.IsActive && (IsAdmin() || p.DepartmentId == GetRequiredDepartmentId()))
                    .SumAsync(p => (decimal?)p.FinalAmount) ?? 0;

                decimal openingBalance = (party.OpeningBalance) + purchasesBefore - salesBefore - paymentsOutBefore + paymentsInBefore;
                decimal runningBalance = openingBalance;

                // Add opening balance entry
                ledgerEntries.Add(new PartyLedgerEntry
                {
                    Date = fromDate,
                    Title = $"Opening Balance - {party.PartyName}",
                    DebitAmount = 0,
                    CreditAmount = openingBalance,
                    ClosingBalance = runningBalance,
                    PartyId = partyId,
                    PartyName = party.PartyName
                });

                // Get all transactions
                var allTransactions = new List<PartyLedgerEntry>();

                // Purchase Bills (Credit - increases what we owe)
                var purchases = await _context.Purchases
                    .Where(p => p.PartyId == partyId && p.Date >= fromDate && p.Date <= toDate && p.IsActive && (IsAdmin() || p.DepartmentId == GetRequiredDepartmentId()))
                    .Select(p => new PartyLedgerEntry
                    {
                        Date = p.Date,
                        EntryDate = p.CreatedDate,
                        Title = $"Purchase Bill - {p.SrNo} - {p.PayableAmount}  - {p.Notes}",
                        DebitAmount = 0,
                        CreditAmount = p.FinalAmount,
                        PartyId = partyId,
                        PartyName = party.PartyName
                    })
                    .ToListAsync();

                allTransactions.AddRange(purchases);

                // Sale Bills (Debit - decreases what party owes us)
                var sales = await _context.Sales
                    .Where(s => s.PartyId == partyId && s.Date >= fromDate && s.Date <= toDate && s.IsActive && (IsAdmin() || s.DepartmentId == GetRequiredDepartmentId()))
                    .Select(s => new PartyLedgerEntry
                    {
                        Date = s.Date,
                        EntryDate = s.CreatedDate,
                        Title = $"Sale Bill - {s.SrNo} - {s.PayableAmount} - {s.Notes}",
                        DebitAmount = s.FinalAmount,
                        CreditAmount = 0,
                        PartyId = partyId,
                        PartyName = party.PartyName
                    })
                    .ToListAsync();

                allTransactions.AddRange(sales);

                // Payment Out (Debit - decreases what we owe)
                var paymentsOutList = await _context.Payments
                     .Include(p => p.Account).ThenInclude(a => a.PriceType)
                     .Include(p => p.Allocations).ThenInclude(a => a.Purchase)
                    .Where(p => p.PartyId == partyId && p.Type == "Out" && p.Date >= fromDate && p.Date <= toDate && p.IsActive && (IsAdmin() || p.DepartmentId == GetRequiredDepartmentId()))
                    .ToListAsync();

                var paymentsOut = paymentsOutList.Select(p => {
                    var billSrNos = p.Allocations != null
                        ? string.Join(", ", p.Allocations.Where(a => a.Purchase != null).Select(a => a.Purchase.SrNo).Distinct())
                        : "";
                    var title = "PYMT Out";
                    if (!string.IsNullOrEmpty(billSrNos))
                    {
                        title += " - " + billSrNos;
                    }
                    title += $" - {p.Account?.AccountName} - {p.Account?.PriceType?.PriceType} - {p.Amount} - {p.Notes}";

                    return new PartyLedgerEntry
                    {
                        Date = p.Date,
                        EntryDate = p.CreatedDate,
                        Title = title,
                        DebitAmount = p.FinalAmount,
                        CreditAmount = 0,
                        PartyId = partyId,
                        PartyName = party.PartyName
                    };
                }).ToList();

                allTransactions.AddRange(paymentsOut);

                // Payment In (Credit - increases what party owes us)
                var paymentsInList = await _context.Payments
                     .Include(p => p.Account).ThenInclude(a => a.PriceType)
                     .Include(p => p.Allocations).ThenInclude(a => a.Sale)
                    .Where(p => p.PartyId == partyId && p.Type == "In" && p.Date >= fromDate && p.Date <= toDate && p.IsActive && (IsAdmin() || p.DepartmentId == GetRequiredDepartmentId()))
                    .ToListAsync();

                var paymentsIn = paymentsInList.Select(p => {
                    var billSrNos = p.Allocations != null
                        ? string.Join(", ", p.Allocations.Where(a => a.Sale != null).Select(a => a.Sale.SrNo).Distinct())
                        : "";
                    var title = "PYMT In";
                    if (!string.IsNullOrEmpty(billSrNos))
                    {
                        title += " - " + billSrNos;
                    }
                    title += $" - {p.Account?.AccountName} - {p.Account?.PriceType?.PriceType} - {p.Amount} - {p.Notes}";

                    return new PartyLedgerEntry
                    {
                        Date = p.Date,
                        EntryDate = p.CreatedDate,
                        Title = title,
                        DebitAmount = 0,
                        CreditAmount = p.FinalAmount,
                        PartyId = partyId,
                        PartyName = party.PartyName
                    };
                }).ToList();

                allTransactions.AddRange(paymentsIn);

                // Sort by Date first, then by EntryDate for same-date entries
                foreach (var transaction in allTransactions.OrderBy(t => t.Date).ThenBy(t => t.EntryDate))
                {
                    runningBalance = runningBalance - transaction.DebitAmount + transaction.CreditAmount;
                    transaction.ClosingBalance = runningBalance;
                    ledgerEntries.Add(transaction);
                }
            }

            return ledgerEntries.OrderBy(e => e.PartyName).ThenBy(e => e.Date).ThenBy(e => e.EntryDate).ToList();
        }

        private void LoadAccountDropdown()
        {
            if (IsAdmin())
            {
                var accounts = _context.Accounts
                .Include(a => a.PriceType)
                .Where(a => a.IsActive)
                .Select(a => new
                {
                    a.Id,
                    DisplayText = a.DepartmentId + "-" + a.Department.DepartmentName + " -> " + a.AccountName + " - " + a.PriceType.PriceType
                })
                .ToList();

                ViewData["AccountId"] = new SelectList(accounts, "Id", "DisplayText");
            }
            else
            {
                var accounts = _context.Accounts
                .Include(a => a.PriceType)
                .Where(a => a.IsActive && (IsAdmin() || a.DepartmentId == GetRequiredDepartmentId()))
                .Select(a => new
                {
                    a.Id,
                    DisplayText = a.AccountName + " - " + a.PriceType.PriceType
                })
                .ToList();

                ViewData["AccountId"] = new SelectList(accounts, "Id", "DisplayText");
            }
        }

        private void LoadPartyDropdown()
        {
            if (IsAdmin())
            {
                var parties = _context.Parties
                .Include(a => a.Department)
                .Where(a => a.IsActive)
                .Select(a => new
                {
                    a.Id,
                    DisplayText = a.DepartmentId + " - " + a.Department.DepartmentName + " -> " + a.PartyName
                })
                .ToList();

                ViewData["PartyId"] = new SelectList(parties, "Id", "DisplayText");
            }
            else
            {
                ViewData["PartyId"] = new SelectList(_context.Parties.Where(p => p.IsActive && p.DepartmentId == GetRequiredDepartmentId()), "Id", "PartyName");
            }
        }

        #endregion
    }

    #region View Models

    public class AccountLedgerViewModel
    {
        public int AccountId { get; set; }
        public string AccountName { get; set; }
        public string PriceType { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal OpeningBalance { get; set; }
        public List<LedgerEntry> DebitEntries { get; set; }
        public List<LedgerEntry> CreditEntries { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal ClosingBalance { get; set; }
    }

    public class LedgerEntry
    {
        public DateTime Date { get; set; }
        public DateTime? EntryDate { get; set; }  // CreatedDate for true chronological ordering
        public string Title { get; set; }
        public decimal Amount { get; set; }
    }

    public class PartyLedgerEntry
    {
        public int PartyId { get; set; }
        public string PartyName { get; set; }
        public DateTime Date { get; set; }
        public DateTime? EntryDate { get; set; }  // CreatedDate for true chronological ordering
        public string Title { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal ClosingBalance { get; set; }
    }

    #endregion
}

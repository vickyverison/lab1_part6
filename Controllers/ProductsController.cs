using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineStoreMVC.Domain.Model;

namespace OnlineStoreMVC.Infrastructure.Controllers
{
    public class ProductsController : Controller
    {
        private readonly OnlineStoreDbContext _context;

        public ProductsController(OnlineStoreDbContext context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            var onlineStoreDbContext = _context.Products.Include(p => p.Category);
            return View(await onlineStoreDbContext.ToListAsync());
        }

        public async Task<IActionResult> ExportToExcel()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Products");

            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "Назва товару";
            worksheet.Cell(1, 3).Value = "Опис";
            worksheet.Cell(1, 4).Value = "Ціна";
            worksheet.Cell(1, 5).Value = "Кількість на складі";
            worksheet.Cell(1, 6).Value = "Категорія";

            for (int i = 0; i < products.Count; i++)
            {
                var product = products[i];
                int row = i + 2;

                worksheet.Cell(row, 1).Value = product.Id;
                worksheet.Cell(row, 2).Value = product.Name;
                worksheet.Cell(row, 3).Value = product.Description ?? "";
                worksheet.Cell(row, 4).Value = product.Price;
                worksheet.Cell(row, 5).Value = product.Stockquantity;
                worksheet.Cell(row, 6).Value = product.Category?.Name ?? "Без категорії";
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(
                content,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "products.xlsx");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportFromExcel(IFormFile excelFile)
        {
            if (excelFile == null || excelFile.Length == 0)
            {
                TempData["ImportMessage"] = "Оберіть Excel-файл для імпорту.";
                TempData["ImportStatus"] = "error";
                return RedirectToAction(nameof(Index));
            }

            using var stream = new MemoryStream();
            await excelFile.CopyToAsync(stream);
            stream.Position = 0;

            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.FirstOrDefault();

            if (worksheet == null)
            {
                TempData["ImportMessage"] = "Файл порожній або має неправильний формат.";
                TempData["ImportStatus"] = "error";
                return RedirectToAction(nameof(Index));
            }

            var usedRange = worksheet.RangeUsed();

            if (usedRange == null)
            {
                TempData["ImportMessage"] = "Файл порожній або має неправильний формат.";
                TempData["ImportStatus"] = "error";
                return RedirectToAction(nameof(Index));
            }

            var categories = await _context.Categories.ToListAsync();
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

            int importedCount = 0;

            foreach (var row in usedRange.RowsUsed().Skip(1))
            {
                var name = row.Cell(2).GetString().Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }

                var description = row.Cell(3).GetString().Trim();
                var price = ParseDecimal(row.Cell(4).GetString());
                var stockQuantity = ParseInt(row.Cell(5).GetString());
                var categoryName = row.Cell(6).GetString().Trim();

                Category? category = null;

                if (!string.IsNullOrWhiteSpace(categoryName))
                {
                    category = categories.FirstOrDefault(c =>
                        c.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase));

                    if (category == null)
                    {
                        category = new Category
                        {
                            Name = categoryName
                        };

                        _context.Categories.Add(category);
                        categories.Add(category);
                    }
                }

                var existingProduct = products.FirstOrDefault(p =>
                    p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

                if (existingProduct == null)
                {
                    var newProduct = new Product
                    {
                        Name = name,
                        Description = string.IsNullOrWhiteSpace(description) ? null : description,
                        Price = price,
                        Stockquantity = stockQuantity,
                        Category = category
                    };

                    _context.Products.Add(newProduct);
                    products.Add(newProduct);
                }
                else
                {
                    existingProduct.Description = string.IsNullOrWhiteSpace(description) ? null : description;
                    existingProduct.Price = price;
                    existingProduct.Stockquantity = stockQuantity;
                    existingProduct.Category = category;

                    if (category != null && category.Id != 0)
                    {
                        existingProduct.Categoryid = category.Id;
                    }
                }

                importedCount++;
            }

            await _context.SaveChangesAsync();

            TempData["ImportMessage"] = $"Імпорт завершено. Оброблено товарів: {importedCount}.";
            TempData["ImportStatus"] = "success";

            return RedirectToAction(nameof(Index));
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            ViewData["Categoryid"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,Stockquantity,Categoryid")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Categoryid"] = new SelectList(_context.Categories, "Id", "Name", product.Categoryid);
            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewData["Categoryid"] = new SelectList(_context.Categories, "Id", "Name", product.Categoryid);
            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,Stockquantity,Categoryid")] Product product)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id))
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

            ViewData["Categoryid"] = new SelectList(_context.Categories, "Id", "Name", product.Categoryid);
            return View(product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }

        private static decimal ParseDecimal(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return 0;
            }

            if (decimal.TryParse(value, NumberStyles.Any, new CultureInfo("uk-UA"), out var ukDecimal))
            {
                return ukDecimal;
            }

            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var invariantDecimal))
            {
                return invariantDecimal;
            }

            return 0;
        }

        private static int ParseInt(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return 0;
            }

            if (int.TryParse(value, out var result))
            {
                return result;
            }

            return 0;
        }
    }
}

using BikeStore.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace BikeStore.Controllers
{
    public class ReportsController : Controller
    {
        private readonly BikeStoresEntities1 db = new BikeStoresEntities1();
        private readonly string archivePath = "~/ReportsArchive/";

        // GET: Reports
        public ActionResult Index()
        {
            // Load report archive
            LoadArchive();
            return View();
        }

        // Generate report data
        public async Task<JsonResult> GetSalesReportData()
        {
            var report = await (from o in db.orders
                                join oi in db.order_items on o.order_id equals oi.order_id
                                join p in db.products on oi.product_id equals p.product_id
                                join c in db.customers on o.customer_id equals c.customer_id
                                join s in db.staffs on o.staff_id equals s.staff_id
                                select new
                                {
                                    Customer = c.first_name + " " + c.last_name,
                                    Product = p.product_name,
                                    Staff = s.first_name + " " + s.last_name,
                                    Quantity = oi.quantity,
                                    Total = oi.quantity * oi.list_price
                                }).ToListAsync();
            return Json(report, JsonRequestBehavior.AllowGet);
        }

        // Save report to archive - FIXED: Added LoadArchive() call
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SaveReport(string filename, string fileType, string description)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filename))
                    filename = "SalesReport_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

                // Get the same data used for the chart
                var reportData = await (from o in db.orders
                                        join oi in db.order_items on o.order_id equals oi.order_id
                                        join p in db.products on oi.product_id equals p.product_id
                                        join c in db.customers on o.customer_id equals c.customer_id
                                        join s in db.staffs on o.staff_id equals s.staff_id
                                        select new
                                        {
                                            Customer = c.first_name + " " + c.last_name,
                                            Product = p.product_name,
                                            Staff = s.first_name + " " + s.last_name,
                                            Quantity = oi.quantity,
                                            Total = oi.quantity * oi.list_price
                                        }).ToListAsync();

                string folder = Server.MapPath(archivePath);
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string extension = fileType?.ToLower() ?? "txt";
                string filePath = Path.Combine(folder, filename + "." + extension);

                string reportContent;

                if (extension == "csv")
                {
                    // CSV Format
                    reportContent = "Customer,Product,Staff,Quantity,Total\n";
                    foreach (var item in reportData)
                    {
                        reportContent += $"\"{item.Customer}\",\"{item.Product}\",\"{item.Staff}\",{item.Quantity},{item.Total}\n";
                    }
                }
                else
                {
                    // Text Format
                    var contentBuilder = new System.Text.StringBuilder();
                    contentBuilder.AppendLine("========================================");
                    contentBuilder.AppendLine("           SALES REPORT");
                    contentBuilder.AppendLine("========================================");
                    contentBuilder.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    contentBuilder.AppendLine($"Total Records: {reportData.Count}");
                    contentBuilder.AppendLine("========================================\n");

                    if (!string.IsNullOrWhiteSpace(description))
                    {
                        contentBuilder.AppendLine("DESCRIPTION:");
                        contentBuilder.AppendLine(description);
                        contentBuilder.AppendLine("\n========================================\n");
                    }

                    contentBuilder.AppendLine("SALES DATA:");
                    contentBuilder.AppendLine("----------------------------------------");

                    // Group by product for summary
                    var productSummary = reportData
                        .GroupBy(x => x.Product)
                        .Select(g => new { Product = g.Key, TotalSales = g.Sum(x => x.Total), Count = g.Count() })
                        .OrderByDescending(x => x.TotalSales)
                        .ToList();

                    contentBuilder.AppendLine("PRODUCT SUMMARY:");
                    foreach (var product in productSummary)
                    {
                        contentBuilder.AppendLine($"{product.Product}: {product.Count} sales, Total: R{product.TotalSales:N2}");
                    }

                    contentBuilder.AppendLine("\n----------------------------------------");
                    contentBuilder.AppendLine("DETAILED TRANSACTIONS (First 20):");
                    contentBuilder.AppendLine("----------------------------------------");

                    foreach (var item in reportData.Take(20))
                    {
                        contentBuilder.AppendLine($"Customer: {item.Customer}");
                        contentBuilder.AppendLine($"Product: {item.Product} | Staff: {item.Staff}");
                        contentBuilder.AppendLine($"Qty: {item.Quantity} | Total: R{item.Total:N2}");
                        contentBuilder.AppendLine("----------------------------------------");
                    }

                    if (reportData.Count > 20)
                    {
                        contentBuilder.AppendLine($"... and {reportData.Count - 20} more records");
                    }

                    contentBuilder.AppendLine("\n========================================");
                    contentBuilder.AppendLine($"GRAND TOTAL: R{reportData.Sum(x => x.Total):N2}");
                    contentBuilder.AppendLine("========================================");

                    reportContent = contentBuilder.ToString();
                }

                System.IO.File.WriteAllText(filePath, reportContent);

                TempData["Message"] = "Report saved successfully!";

                // FIX: Load archive before redirecting
                LoadArchive();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error saving report: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // Download report file
        public FileResult Download(string name)
        {
            try
            {
                string filePath = Path.Combine(Server.MapPath(archivePath), name);
                if (!System.IO.File.Exists(filePath))
                {
                    TempData["Error"] = "File not found.";
                    return null;
                }

                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                string contentType = "application/octet-stream";
                if (name.EndsWith(".csv"))
                    contentType = "text/csv";
                else if (name.EndsWith(".txt"))
                    contentType = "text/plain";

                return File(fileBytes, contentType, name);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error downloading file: " + ex.Message;
                return null;
            }
        }

        // Delete report file - FIXED: Added LoadArchive() call
        public ActionResult Delete(string name)
        {
            try
            {
                string filePath = Path.Combine(Server.MapPath(archivePath), name);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    TempData["Message"] = "Report deleted successfully.";
                }
                else
                {
                    TempData["Error"] = "File not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error deleting file: " + ex.Message;
            }

            // FIX: Load archive before redirecting
            LoadArchive();

            return RedirectToAction("Index");
        }

        // HELPER METHOD TO LOAD ARCHIVE DATA
        private void LoadArchive()
        {
            try
            {
                string folder = Server.MapPath(archivePath);
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                var files = Directory.GetFiles(folder)
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(f => f.CreationTime)
                    .ToList();

                ViewBag.Archive = files;

                // Debug: Check if files are being loaded
                System.Diagnostics.Debug.WriteLine($"Loaded {files.Count} files from archive:");
                foreach (var file in files)
                {
                    System.Diagnostics.Debug.WriteLine($" - {file.Name}");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Archive = new List<FileInfo>();
                TempData["Error"] = "Error loading archive: " + ex.Message;
            }
        }

        // Dispose context properly
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
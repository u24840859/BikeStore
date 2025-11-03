using BikeStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.IO;

namespace BikeStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly BikeStoresEntities1 db = new BikeStoresEntities1();

        // ─── Home page with pagination for all three sections ─────────────
        public async Task<ActionResult> Index(
            int? brandId,
            int? categoryId,
            int staffPage = 1,
            int customerPage = 1,
            int productPage = 1,
            int pageSize = 5)
        {
            // ─── STAFF SECTION WITH PAGINATION ───────────────────────────
            var staffQuery = db.staffs
                .Include(s => s.store)
                .OrderBy(s => s.last_name);

            int totalStaff = await staffQuery.CountAsync();
            var staffList = await staffQuery
                .Skip((staffPage - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ─── CUSTOMER SECTION WITH PAGINATION ────────────────────────
            var customerQuery = db.customers
                .OrderBy(c => c.last_name);

            int totalCustomers = await customerQuery.CountAsync();
            var customerList = await customerQuery
                .Skip((customerPage - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ─── PRODUCT SECTION WITH FILTERING & PAGINATION ─────────────
            var productQuery = db.products
                .Include(p => p.brand)
                .Include(p => p.category)
                .Include(p => p.stocks)
                .OrderBy(p => p.product_name);

            // Apply filters if provided
            if (brandId.HasValue)
                productQuery = (IOrderedQueryable<product>)productQuery.Where(p => p.brand_id == brandId.Value);

            if (categoryId.HasValue)
                productQuery = (IOrderedQueryable<product>)productQuery.Where(p => p.category_id == categoryId.Value);

            int totalProducts = await productQuery.CountAsync();
            var productList = await productQuery
                .Skip((productPage - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            //image logic
            //image logic - SIMPLE BRAND-BASED MATCHING
            // ─── Assign image paths dynamically ───────────────────────────────
            foreach (var p in productList)
            {
                // Simple brand-based image assignment
                var brandName = p.brand.brand_name.ToLower();
                string imageFileName = null;

                switch (brandName)
                {
                    case "electra":
                        imageFileName = "Electra_Cruiser.jpeg";
                        break;
                    case "haro":
                        imageFileName = "Haro_Bikes.jpeg";
                        break;
                    case "heller":
                        imageFileName = "Heller_bike1.jpeg";
                        break;
                    case "pure cycles":
                        imageFileName = "Pure_Cycles1.jpeg";
                        break;
                    case "ritchey":
                        imageFileName = "Riychey_bike1.jpeg";
                        break;
                    case "strider":
                        imageFileName = "Strider_balance_bike1.jpeg";
                        break;
                    case "sun bicycles":
                        imageFileName = "Sun_Bicycles1.jpeg";
                        break;
                    case "surly":
                        imageFileName = "Surly_bike.jpeg";
                        break;
                    case "trek":
                        imageFileName = "Trek_Marlin_bike.jpeg";
                        break;
                    default:
                        imageFileName = "default_bike.jpeg";
                        break;
                }

                string foundPath = null;
                var imagesPath = Server.MapPath("~/Content/images");

                if (Directory.Exists(imagesPath))
                {
                    var imagePath = Path.Combine(imagesPath, imageFileName);
                    if (System.IO.File.Exists(imagePath))
                    {
                        foundPath = Url.Content("~/Content/images/" + imageFileName);
                    }
                }

                // Fallback to default image if no match
                p.image_path = foundPath ?? Url.Content("~/Content/images/default_bike.jpeg");
            }

            //end of imagery

            // ─── BUILD VIEW MODEL ────────────────────────────────────────
            var vm = new HomeViewModel
            {
                Staffs = await db.staffs.ToListAsync(), // Full list for dropdown in modal
                Customers = await db.customers.ToListAsync(),
                Products = await productQuery.ToListAsync(),

                // Paginated lists for display
                StaffList = staffList,
                CustomerList = customerList,
                ProductList = productList
            };

            // ─── POPULATE VIEWBAG FOR FILTERS & PAGINATION ───────────────
            ViewBag.Brands = await db.brands.OrderBy(b => b.brand_name).ToListAsync();
            ViewBag.Categories = await db.categories.OrderBy(c => c.category_name).ToListAsync();
            ViewBag.Stores = await db.stores.OrderBy(s => s.store_name).ToListAsync();

            // Store selected filter values
            ViewBag.SelectedBrandId = brandId;
            ViewBag.SelectedCategoryId = categoryId;

            // Pagination info
            ViewBag.StaffPage = staffPage;
            ViewBag.StaffTotalPages = (int)Math.Ceiling((double)totalStaff / pageSize);

            ViewBag.CustomerPage = customerPage;
            ViewBag.CustomerTotalPages = (int)Math.Ceiling((double)totalCustomers / pageSize);

            ViewBag.ProductPage = productPage;
            ViewBag.ProductTotalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

            return View(vm);
        }

        // ─── Create new staff ──────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateStaff(staff s)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.staffs.Add(s);
                    await db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Staff member added successfully!";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error adding staff: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please fill in all required fields.";
            }
            return RedirectToAction("Index");
        }

        // ─── Create new customer ───────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCustomer(customer c)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.customers.Add(c);
                    await db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Customer added successfully!";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error adding customer: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please fill in all required fields.";
            }
            return RedirectToAction("Index");
        }

        // ─── Dispose database context ──────────────────────────────
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    //image logic

}
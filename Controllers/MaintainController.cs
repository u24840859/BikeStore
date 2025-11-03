using BikeStore.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace BikeStore.Controllers
{
    public class MaintainController : Controller
    {
        private readonly BikeStoresEntities1 db = new BikeStoresEntities1();

        // GET: Maintain
        // GET: Maintain
        public async Task<ActionResult> Index()
        {
            var staffs = await db.staffs
                .Include(s => s.store)
                .ToListAsync();

            var customers = await db.customers.ToListAsync();

            var products = await db.products
                .Include(p => p.brand)
                .Include(p => p.category)
                .ToListAsync();

            var vm = new MaintainViewModel
            {
                Staffs = staffs.Select(s => new staff
                {
                    staff_id = s.staff_id,
                    first_name = s.first_name,
                    last_name = s.last_name,
                    email = s.email,
                    phone = s.phone,
                    store_id = s.store_id,
                    active = s.active,
                    manager_id = s.manager_id,
                    store = new store
                    {
                        store_id = s.store.store_id,
                        store_name = s.store.store_name
                    }
                }).ToList(),

                Customers = customers,

                Products = products.Select(p => new product
                {
                    product_id = p.product_id,
                    product_name = p.product_name,
                    model_year = p.model_year,
                    list_price = p.list_price,
                    brand = new brand
                    {
                        brand_id = p.brand.brand_id,
                        brand_name = p.brand.brand_name
                    },
                    category = new category
                    {
                        category_id = p.category.category_id,
                        category_name = p.category.category_name
                    }
                }).ToList(),

                Brands = await db.brands.ToListAsync(),
                Categories = await db.categories.ToListAsync(),
                Stores = await db.stores.ToListAsync()
            };

            return View(vm);
        }


        // ---------------- STAFF ----------------
        // ─── STAFF: GET Edit ────────────────────────────────────────────────
        [HttpGet]
        public async Task<ActionResult> EditStaff(int id)
        {
            var staff = await db.staffs
                .Include(s => s.store)
                .FirstOrDefaultAsync(s => s.staff_id == id);

            if (staff == null)
                return HttpNotFound();

            ViewBag.Stores = await db.stores.ToListAsync();
            return PartialView("_EditStaff", staff);
        }

        // ─── STAFF: POST Edit (AJAX Save) ───────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditStaff(staff s)
        {
            if (!ModelState.IsValid)
                return PartialView("_EditStaff", s);

            db.Entry(s).State = EntityState.Modified;
            await db.SaveChangesAsync();

            // Reload updated table
            var vm = new MaintainViewModel
            {
                Staffs = await db.staffs
                    .Include(st => st.store)
                    .ToListAsync()
            };

            return PartialView("_StaffList", vm);
        }

        // ─── STAFF: Delete ──────────────────────────────────────────────────
        [HttpPost]
        public async Task<ActionResult> DeleteStaff(int id)
        {
            var staff = await db.staffs.FindAsync(id);
            if (staff == null)
                return HttpNotFound();

            db.staffs.Remove(staff);
            await db.SaveChangesAsync();

            var vm = new MaintainViewModel
            {
                Staffs = await db.staffs
                    .Include(st => st.store)
                    .ToListAsync()
            };

            return PartialView("_StaffList", vm);
        }




        // ---------------- CUSTOMER ----------------
        // ---------------- CUSTOMER ----------------

        [HttpGet]
        public async Task<ActionResult> EditCustomer(int id)
        {
            var customer = await db.customers.FindAsync(id);
            if (customer == null)
                return HttpNotFound();

            return PartialView("_EditCustomer", customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCustomer(customer c)
        {
            if (!ModelState.IsValid)
                return PartialView("_EditCustomer", c);

            db.Entry(c).State = EntityState.Modified;
            await db.SaveChangesAsync();

            // Return ONLY the customer list partial (no redirect)
            var vm = new MaintainViewModel
            {
                Customers = await db.customers.ToListAsync()
            };
            return PartialView("_CustomerList", vm);
        }

        [HttpPost]
        public async Task<ActionResult> DeleteCustomer(int id)
        {
            var customer = await db.customers.FindAsync(id);
            if (customer == null)
                return HttpNotFound();

            db.customers.Remove(customer);
            await db.SaveChangesAsync();

            // Return the updated table partial
            var vm = new MaintainViewModel
            {
                Customers = await db.customers.ToListAsync()
            };
            return PartialView("_CustomerList", vm);
        }





        // ---------------- PRODUCT ----------------
        // ─── PRODUCT: GET Edit ──────────────────────────────────────────────
        [HttpGet]
        public async Task<ActionResult> EditProduct(int id)
        {
            var prod = await db.products
                .Include(p => p.brand)
                .Include(p => p.category)
                .FirstOrDefaultAsync(p => p.product_id == id);

            if (prod == null)
                return HttpNotFound();

            ViewBag.Brands = await db.brands.ToListAsync();
            ViewBag.Categories = await db.categories.ToListAsync();
            return PartialView("_EditProduct", prod);
        }

        // ─── PRODUCT: POST Edit (AJAX Save) ─────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditProduct(product p)
        {
            if (!ModelState.IsValid)
                return PartialView("_EditProduct", p);

            db.Entry(p).State = EntityState.Modified;
            await db.SaveChangesAsync();

            var vm = new MaintainViewModel
            {
                Products = await db.products
                    .Include(pr => pr.brand)
                    .Include(pr => pr.category)
                    .ToListAsync(),
                Brands = await db.brands.ToListAsync(),
                Categories = await db.categories.ToListAsync()
            };

            return PartialView("_ProductList", vm);
        }

        // ─── PRODUCT: Delete ────────────────────────────────────────────────
        [HttpPost]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            var prod = await db.products.FindAsync(id);
            if (prod == null)
                return HttpNotFound();

            db.products.Remove(prod);
            await db.SaveChangesAsync();

            var vm = new MaintainViewModel
            {
                Products = await db.products
                    .Include(pr => pr.brand)
                    .Include(pr => pr.category)
                    .ToListAsync(),
                Brands = await db.brands.ToListAsync(),
                Categories = await db.categories.ToListAsync()
            };

            return PartialView("_ProductList", vm);
        }



        //filter products by brand and category
        [HttpGet]
        public async Task<ActionResult> FilterProducts(int? brandId, int? categoryId)
        {
            // Ensure proxies and lazy loading are disabled for safe partial rendering
            db.Configuration.ProxyCreationEnabled = false;
            db.Configuration.LazyLoadingEnabled = false;

            // Base query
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

            // Execute query
            var filteredProducts = await productQuery.ToListAsync();

            // Build a view model for the partial
            var vm = new MaintainViewModel
            {
                Products = filteredProducts,
                Brands = await db.brands.OrderBy(b => b.brand_name).ToListAsync(),
                Categories = await db.categories.OrderBy(c => c.category_name).ToListAsync()
            };

            // Return the same _ProductList partial
            return PartialView("_ProductList", vm);
        }





    }


}
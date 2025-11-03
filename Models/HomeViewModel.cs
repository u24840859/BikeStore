using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BikeStore.Models
{
    public class HomeViewModel
    {
        // Full lists (for dropdowns, etc.)
        public List<staff> Staffs { get; set; }
        public List<customer> Customers { get; set; }
        public List<product> Products { get; set; }

        // Paginated lists for display
        public List<staff> StaffList { get; set; }
        public List<customer> CustomerList { get; set; }
        public List<product> ProductList { get; set; }

        

        public HomeViewModel()
        {
            Staffs = new List<staff>();
            Customers = new List<customer>();
            Products = new List<product>();

            StaffList = new List<staff>();
            CustomerList = new List<customer>();
            ProductList = new List<product>();

        }
    }
}

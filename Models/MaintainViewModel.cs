using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BikeStore.Models
{
    public class MaintainViewModel
    {
        public IEnumerable<staff> Staffs { get; set; }
        public IEnumerable<customer> Customers { get; set; }
        public IEnumerable<product> Products { get; set; }

        public IEnumerable<brand> Brands { get; set; }
        public IEnumerable<category> Categories { get; set; }
        public IEnumerable<store> Stores { get; set; }


    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BikeStore.Models
{
    public partial class product
    {
        // Custom property not tied to the database
        public string image_path { get; set; }
    }
}
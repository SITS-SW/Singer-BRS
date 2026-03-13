using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SITS.SIN.BRS.Models
{
    public class Aging
    {
        public string period { get; set; }
        public int? type { get; set; }
        public int? bank { get; set; }
        public int? area { get; set; }
        public int? district { get; set; }
        public int? site { get; set; }
    }
}
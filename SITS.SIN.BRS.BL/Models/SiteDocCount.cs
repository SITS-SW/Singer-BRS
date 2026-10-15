using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Models
{
    public class SiteDocCount
    {
        public string rslperiod { get; set; }
        public string sitecode { get; set; }
        public string sitename { get; set; }
        public string paymentmode { get; set; }
        public int noofdocuments { get; set; }
        public int noofcbentries { get; set; }
    }
}

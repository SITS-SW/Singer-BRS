using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SITS.SIN.BRS.Models
{
    public class BankRecDetailed
    {
        public DateTime? fromDate { get; set; }
        public DateTime? toDate { get; set; }
        public int? type { get; set; }
        public int? bank { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public bool Submitted { get; set; }


    }
}
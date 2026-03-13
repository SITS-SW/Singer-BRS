using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SITS.SIN.BRS.Models
{
    public class RemovedTransactions
    {
        public int? bank { get; set; }

        public DateTime? fromDate { get; set; }
        public DateTime? toDate { get; set; }

        public int? statement { get; set; }

        public int? status { get; set; }

        public int? mode { get; set; }
    }
}
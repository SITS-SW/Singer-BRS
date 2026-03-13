using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SITS.SIN.BRS.Models
{
    public class UserMatchTrans
    {
        public DateTime? fromDate { get; set; }
        public DateTime? toDate { get; set; }
        public int? document { get; set; }
        public int? bank { get; set; }
    }
}
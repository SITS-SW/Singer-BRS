using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SITS.SIN.BRS.Models
{
    public class NotMatchedCCTrans
    {
        public DateTime? AsAtDate { get; set; }
        public int? document { get; set; }

        public int? bank { get; set; }

        public int? MerchantID { get; set; }
    }
}
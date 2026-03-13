using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SITS.SIN.BRS.Models
{
    public class NotMatchedMerchantTrans
    {
        public DateTime? Date { get; set; }
        public int? document { get; set; }

        public int? MerchantType { get; set; }

        public int? BookedLocation { get; set; }

        public int? bank { get; set; }

        public int?  MerchantID { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SITS.SIN.BRS.Models
{
    public class SendToBankTrans
    {
            public DateTime? toDate { get; set; }
            public int? type { get; set; }
            public int? bank { get; set; }
            public int? site { get; set; }

    }
}
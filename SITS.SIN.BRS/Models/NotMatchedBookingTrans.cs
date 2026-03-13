using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SITS.SIN.BRS.Models
{
    public class NotMatchedBookingTrans
    {

        public int? bank { get; set; }

        public DateTime? fromDate { get; set; }
        public DateTime? toDate { get; set; }
        public int? document { get; set; }

        public int? Statement { get; set; }

        public int? BookedLocation { get; set; }

        public string SelectedUser { get; set; }

    }
}
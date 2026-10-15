using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SITS.SIN.BRS.Models
{
    public class TreasuryAttendNoProof
    {
        
        public DateTime? fromDate { get; set; }
        public DateTime? toDate { get; set; }
        public int? mode { get; set; }
        public int? bank { get; set; }
        public int? site { get; set; }
    }
}
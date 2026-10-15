using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Models
{
    public class CCComModel
    {
        public string BANK { get; set; }
        public Nullable<decimal> GROSSAMOUNT { get; set; }
        public string MERCHANTID { get; set; }
        public string DOCUMENTNO { get; set; }
        public Nullable<decimal> DIFFVALUE { get; set; }
        public string SITENAME { get; set; }
        public Nullable<decimal> CALCCOM { get; set; }
        public Nullable<decimal> ACTCOMP { get; set; }
        public Nullable<decimal> AGRECOMP { get; set; }
        public Nullable<decimal> ACTUALCOM { get; set; }
        public Nullable<DateTime> POASTDATE { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Models
{
    public class TresuryCheckedModel
    {
        public string RSLPERIOD { get; set; }
        public string SITECODE { get; set; }
        public string SITENAME { get; set; }
        public string USERNAME { get; set; }
        public string PAYMENTMODE { get; set; }
        
        public Nullable<int> NOOFCBENTRIES { get; set; }
        public Nullable<int> NOOFATTENDED { get; set; }
        public Nullable<int> NOOFMATCHED { get; set; }
      
    }
}

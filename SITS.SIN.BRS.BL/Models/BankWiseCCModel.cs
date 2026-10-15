using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Models
{
    public class BankWiseCCModel
    {
       
        public string BANKNAME { get; set; }
        public string BINNO { get; set; }
        public string MERCHANTID { get; set; }
        public Nullable<int> NOOFTRANS { get; set; }
        public string AREA { get; set; }
        public string CHANNEL { get; set; }
        public Nullable<decimal> GROSSVAL { get; set; }
        public Nullable<decimal> NETVAL { get; set; }
        public Nullable<decimal> COMMVAL { get; set; }
    }
}

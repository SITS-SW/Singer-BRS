using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Models
{
   public class UserMatchTranModel
    {
        public decimal ITEMID { get; set; }
        public Nullable<DateTime> TRANSACTIONDATE { get; set; }
        public string BANK { get; set; }
        public string DOCUMENTNO { get; set; }
        public Nullable<decimal> AMOUNT { get; set; }
        public string STATUS { get; set; }
        public string DESCRIPTION { get; set; }
        public string USERID { get; set; }
        public string DEPARTMENT { get; set; }
    }
}

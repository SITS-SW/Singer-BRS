using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Models
{
    public class RecSummaryModel
    {
        public Nullable<decimal> ItemId { get; set; }
        public Nullable<decimal> LE_BAL { get; set; }
        public Nullable<decimal> URAMOUNT { get; set; }
        public Nullable<decimal> URCCAMOUNT { get; set; }
        public Nullable<decimal> CNPAMOUNT { get; set; }
        public Nullable<decimal> PLUSTOTAL { get; set; }
        public Nullable<decimal> DNRAMOUNT { get; set; }
        public Nullable<decimal> DNRCCAMOUNT { get; set; }
        public Nullable<decimal> UPAMOUNT { get; set; }
        public Nullable<decimal> MINUSTOTAL { get; set; }
        public Nullable<decimal> LESSMINADDPLUSBALANCE { get; set; }
        public Nullable<decimal> BANKBALANCE { get; set; }
        public Nullable<decimal> DIFFERENCE { get; set; }
        public Nullable<decimal> INTER_BANK_ADJ_BANK { get; set; }
        public Nullable<decimal> INTER_BANK_ADJ_CASHBOOK { get; set; }
        public Nullable<decimal> COMMISIONAMOUNT { get; set; }

        public Nullable<decimal> VALUECHANGTOT { get; set; }
        


    }
}

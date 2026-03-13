using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Models
{
    public class DRCRSetOffModel
    {
        public Nullable<DateTime> TRANSACTIONDATE { get; set; }
        public Nullable<decimal> DEBIT_AMOUNT { get; set; }
        public Nullable<decimal> CREDIT_AMOUNT { get; set; }
        public string BANK_NAME { get; set; }
        public string DOCUMENT_NO { get; set; }
        public string SITE_ID { get; set; }
        public string SITE_NAME { get; set; }
        public Nullable<decimal> AMOUNT { get; set; }
        public string TRANSTYPE { get; set; }
        public string MODE { get; set; }

        public string DESCRIPTION { get; set; }
        public string VOUCHERNO { get; set; }
        public string REMARK { get; set; }
        public string SETOFFBY { get; set; }
        public Nullable<DateTime> SETOFFDATE { get; set; }
        public string STATUS { get; set; }
       

    }
}

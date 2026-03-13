using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.IFS.Model
{
   public class IFS_GL
    {
        public int ID { get; set; }
        public string CASH_BOOK_ID { get; set; }
        public string FROM_DATE { get; set; }
        public string TO_DATE { get; set; }
        public string TRANSACTION_TYPE { get; set; }
        public string VOUCHER_NO { get; set; }
        public string VOUCHER_TYPE { get; set; }
        public string SERIES_ID { get; set; }
        public string DOCUMENT_TYPE { get; set; }
        public string DOCUMENTNO { get; set; }
        public double AMOUNT { get; set; }
        public DateTime TRANSACTION_DATE { get; set; }
        public string CUSTOMER_ID { get; set; }
        public string SITE_ID { get; set; }
        public string SITE_NAME { get; set; }
        public string REFERENCE { get; set; }
        public string REMARKS { get; set; }
        public string BANK_ID { get; set; }
        public string BRANCH_ID { get; set; }



    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Models
{
    public class DepositConfirmDTO
    {
        public decimal ID { get; set; }
        public Nullable<System.DateTime> TRANSACTIONDATE { get; set; }
        public string BANKID { get; set; }
        public Nullable<decimal> AMOUNT { get; set; }
        public string REFERENCE { get; set; }
        public string ATTACHMENTURL { get; set; }
        public Nullable<decimal> ISACTIVE { get; set; }
        public Nullable<decimal> APPROVALSTATUS { get; set; }
        public string APPROVALREMARK { get; set; }
        public Nullable<decimal> STATUS { get; set; }
        public string BRANCHCODE { get; set; }
        public string DOCTYPE { get; set; }
        public string CREATEDBY { get; set; }
        public Nullable<System.DateTime> CREATEDDATETIME { get; set; }
        public string CREATEDLOCATION { get; set; }
        public Nullable<decimal> PAYMENTMODE { get; set; }
        public string BANKNAME { get; set; }


    }
}

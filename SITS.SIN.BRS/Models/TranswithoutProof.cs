using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SITS.SIN.BRS.Models
{
    public class TranswithoutProof
    {
        public DateTime TRANSACTION_DATE { get; set; }
        public string VOUCHER_NO { get; set; }
        public string DOCUMENTNO { get; set; }
        public decimal AMOUNT { get; set; }
        public string DOCUMENT_TYPE { get; set; }
        public string SITE_NAME { get; set; }
        public string SITECODE { get; set; }
        public string AREA { get; set; }
        public string DISTRICT { get; set; }
        public string CHANNEL { get; set; }
    }
}
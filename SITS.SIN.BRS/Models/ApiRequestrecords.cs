using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SITS.SIN.BRS.Models
{
    public class ApiRequestrecords
    {

            public string Company { get; set; }
            public string TransType { get; set; }
            public DateTime TransactionDate { get; set; }
            public string BrsReferenceNo { get; set; }
            public string DocumentType { get; set; }
            public decimal AmountInTransCurr { get; set; }
            public decimal CurrencyRate { get; set; }
            public string CurrencyCode { get; set; }
            public decimal AmountInAccCurr { get; set; }
            public string UserId { get; set; }
            public string Status { get; set; }
            public string Message { get; set; }

    }
}
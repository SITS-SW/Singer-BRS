using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Models
{
    public class CCStmtTransModel
    {
        public decimal ITEMID { get; set; }
        public string DOCUMENTNO { get; set; }
        public Nullable<DateTime> POSTDATE { get; set; }
        public string BANK { get; set; }
        public string DESCRIPTION { get; set; }
        public Nullable<decimal> GROSSAMOUNT { get; set; }
        public Nullable<decimal> COMAMOUNT { get; set; }
        public Nullable<decimal> NETAMOUNT { get; set; }
        public string MERCHANTID { get; set; }
        public string AUTHCODE { get; set; }
        public string CARDNUMBER { get; set; }
        public string CARDBIN { get; set; }
        public string EXPCODE { get; set; }
        public string BRAND { get; set; }
        public string CARDTYPE { get; set; }
        public string CARDBANK { get; set; }
        public string COUNTRY { get; set; }
        public Nullable<decimal> COMPERCENTAGE { get; set; }
        public string STATUS { get; set; }
        public string MCCSTATUS { get; set; }
        public string USER { get; set; }
        public string REMARKS { get; set; }
        public string ISACTIVE { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Models
{
    public class TransAginSum
    {
        public string BANKNAME { get; set; }
        public string AGINGPERIOD { get; set; }
        public Nullable<int> DNRCOUNT { get; set; }
        public Nullable<decimal> DNRVALUE { get; set; }
        public Nullable<int> DNRCCCOUNT { get; set; }
        public Nullable<decimal> DNRCCVALUE { get; set; }
        public Nullable<int> CNPCOUNT { get; set; }
        public Nullable<decimal> CNPVALUE { get; set; }
        public Nullable<int> UPCOUNT { get; set; }
        public Nullable<decimal> UPVALUE { get; set; }
        public Nullable<int> URCOUNT { get; set; }
        public Nullable<decimal> URVALUE { get; set; }
        public Nullable<int> URCCCOUNT { get; set; }
        public Nullable<decimal> URCCVALUE { get; set; }
       
    }
}

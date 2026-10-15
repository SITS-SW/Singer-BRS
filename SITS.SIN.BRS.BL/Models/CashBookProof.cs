using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Models
{
    public class CashBookProof
    {
        public int transId { get; set; }
        public string documentType { get; set; }
        public string documentNumber { get; set; }
        public decimal documentAmount { get; set; }
    }
}

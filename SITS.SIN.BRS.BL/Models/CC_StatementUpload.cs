using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SITS.SIN.BRS.DA;
using System.ComponentModel.DataAnnotations;

namespace SITS.SIN.BRS.BL.Models
{
    public class CC_StatementUpload
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public DateTime PostDate { get; set; }
        public string MerchantID { get; set; }
        public string Branch { get; set; }
        [StringLength(200)]
        public string Description { get; set; }
        public decimal Debit_Amount { get; set; }
        public decimal Credit_Amount { get; set; }
        public string Remarks_01 { get; set; }
        public string Remarks_02 { get; set; }
        public Int32 Status { get; set; }
        public Int32 IsActive { get; set; }
        public int Dr_Cr_Type { get; set; }
        public decimal DocumentTotal { get; set; }
        public int Bank_Account_ID { get; set; }
        public decimal RunningBalance { get; set; }

        public List<BankStatementUpload> bankMasterList = new List<BankStatementUpload>();
    }
    
}

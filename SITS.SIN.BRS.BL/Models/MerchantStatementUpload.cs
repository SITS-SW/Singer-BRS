using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace SITS.SIN.BRS.BL.Models
{
   public  class MerchantStatementUpload
    {
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Required(ErrorMessage = "Please Select From Date")]
        public DateTime FromDate { get; set; }

        [Required(ErrorMessage = "Please Select To Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime ToDate { get; set; }
        public DateTime PostDate { get; set; }
        public string MerchantID { get; set; }
        public string Branch { get; set; }
        public string Card_Number { get; set; }
        public string AuthCode { get; set; }
        public string Card_Suffix{ get; set; }
        public string Exp_Code { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal GrossAmount { get; set; }
        public decimal CommisionAmount { get; set; }
        public decimal NetAmount { get; set; }
        public string BatchNo { get; set; }
        public int SiteID { get; set; }
        public string Remarks { get; set; }
        public Int32 Status { get; set; }
        public string CreditCardMatchStatus { get; set; }
        public Int32 IsActive { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please Select the Bank Account")]
        public int Bank_Account_ID { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Document Total Amount is Required")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N}")]
        [RegularExpression(@"^\$?\d+(\.(\d{2}))?$", ErrorMessage = "Invalid Format")]
        public decimal DocumentTotal { get; set; }

        public List<BankStatementUpload> bankMasterList = new List<BankStatementUpload>();
    }
}

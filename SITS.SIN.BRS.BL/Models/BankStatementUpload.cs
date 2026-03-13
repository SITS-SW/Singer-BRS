using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SITS.SIN.BRS.DA;
using System.ComponentModel.DataAnnotations;
namespace SITS.SIN.BRS.BL.Models
{
    public class BankStatementUpload
    {
        public DateTime Transaction_Date { get; set; }
        [StringLength(50)] 
        public string Branch { get; set; }
        [StringLength(50)]
        public string DocumentNo { get; set; }
        [StringLength(500)]
        public string Description { get; set; }
        public decimal Debit_Amount { get; set; }
        public decimal Credit_Amount { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Running Balance is Required")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N}")]
        [RegularExpression(@"^\$?\d+(\.(\d{2}))?$",ErrorMessage ="Invalid Format")]
        public decimal Running_Balance { get; set; }
        public string Remarks_01 { get; set; }
        public string Remarks_02 { get; set; }
        public string Remarks_03 { get; set; }
        public int Dr_Cr_Type { get; set; }
        public decimal TotalAmount { get; set; }
        public string RSL_Period { get; set; }
        public string Bank_Account_Name { get; set; }

        public List<BankStatementUpload> rslPeriodList = new List<BankStatementUpload>();

        public List<BankStatementUpload> bankMasterList = new List<BankStatementUpload>();

        [Range(1, int.MaxValue, ErrorMessage = "Please Select a RSL Period")]
        public int RSL_Period_ID { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please Select the Bank Account")]
        public int Bank_Account_ID { get; set; }
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]

        public DateTime UploadDate { get; set; }
        public string Site_ID { get; set; }

        public BankStatementUpload()
        {

        }
    }
}

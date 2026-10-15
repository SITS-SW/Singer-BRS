using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.BL.Models;
using SITS.EKR.Logic.Utility;

namespace SITS.SIN.BRS.BL.Controller
{
    public class DataMigrationUploadLogicCtrl
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public bool UploadDataMigrationsStatement(List<DataMigrationUploadList> uploadList, string currentUser, string currentLocation)
        {
            var success = false;
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    var uploadRecMaster = new TBL_CASHBOOK_SUMMERY
                    {
                        RSL_PERIOD_ID = 810,
                        ACCOUNT_ID = "",
                        TOTAL_AMOUNT = 0,
                        BALANCE_AMOUNT = 0,
                        CREATED_BY = currentUser,
                        CREATED_DATETIME = DateTime.Now,
                        CREATED_LOCATION = currentLocation,
                        FROM_DATE = DateTime.Parse("23-OCT-18"),
                        TO_DATE = DateTime.Parse("31-OCT-18"),
                        TOTAL_NO_OF_REC = 0,
                        BANK_ID = 195,
                        NOTE = "DM",
                        GLBALANCEAMOUNT = 0
                    };
                    sBRSEntities.TBL_CASHBOOK_SUMMERY.Add(uploadRecMaster);
                    sBRSEntities.SaveChanges();


                    foreach (var item in uploadList)
                    {
                        var RecDtlUploadList = new TBL_CASHBOOK_DETAILS
                        {
                            CASHBOOK_SUMM_ID = uploadRecMaster.ID,
                            RESULT_KEY = "",
                            CASH_BOOK_ID = item.Cashbook_ID,
                            FROM_DATE = item.From_Date,
                            TO_DATE = item.To_Date,
                            TRANSACTION_TYPE = item.Transaction_Type,
                            VOUCHER_NO = item.VoucherNo,
                            VOUCHER_TYPE = item.Voucher_Type,
                            SERIES_ID = item.Seriesid,
                            DOCUMENT_TYPE = item.DocumentType,
                            DOCUMENTNO = item.DocumentNo,
                            AMOUNT = item.Amount,
                            TRANSACTION_DATE = item.TransActionDate,
                            CUSTOMER_ID = item.Customer_ID,
                            SITE_ID = item.Site_ID,
                            SITE_NAME = item.Site_Name,
                            REFERENCE = item.Referance,
                            REMARKS = item.Remarks,
                            BANK_ID = item.Bank_ID,
                            BRANCH_ID = item.Branch_ID,
                            CREATED_BY = currentUser,
                            CREATED_DATETIME = DateTime.Now,
                            CREATED_LOCATION = currentLocation,
                            ISACTIVE=1,
                            ISDELETE=0,
                            STATUS = 0

                        };

                        sBRSEntities.TBL_CASHBOOK_DETAILS.Add(RecDtlUploadList);
                    }
                    sBRSEntities.SaveChanges();
                    transaction.Commit();
                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "DataMigrationUploadLogicCtrl", "UploadDataMigrationsStatement");
                    transaction.Rollback();
                    success = false;
                }
            }

            return success;
        }
    }

    public struct DataMigrationUploadList
    {


        public int TransactionTypeID { get; set; }
        public int TransactionBankID { get; set; }
        public string DocumentNo { get; set; }
        public decimal Amount { get; set; }
        public string DocumentType { get; set; }
        public DateTime TransActionDate { get; set; }
        public string VoucherNo { get; set; }
        public string Note { get; set; }
        public decimal SiteID { get; set; }
        public string Cashbook_ID { get; set; }
        public string From_Date { get; set; }
        public string To_Date { get; set; }
        public string Transaction_Type { get; set; }
        public string Voucher_No { get; set; }
        public string Voucher_Type { get; set; }
        public string Seriesid { get; set; }
        public string Customer_ID { get; set; }
        public string Site_Name { get; set; }
        public string Referance { get; set; }
        public string Site_ID { get; set; }
        public string Remarks { get; set; }
        public string Bank_ID { get; set; }
        public string Branch_ID { get; set; }

    }
}

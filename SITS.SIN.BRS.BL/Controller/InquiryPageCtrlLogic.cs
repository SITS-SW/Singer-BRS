using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class InquiryPageCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BANKMASTER> GetActiveBankMaster()
        {
            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();
            var BankList = new List<TBL_BANKMASTER>();
            try
            {

                tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();
                BankList = tBL_BANKMASTERList.OrderBy(x => x.ID).Where(x => x.ISACTIVE == 1).ToList();
                return BankList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "InquiryPageCtrlLogic", "GetActiveBankMaster");
                return BankList;
            }
        }

        public List<TransactionInquiryEntity> RetrieveTransActions(string Source, string DocumentNo, string StartDate, string EndDate, int BankId, decimal Amount, string currentUser, string currentLocation, string employeeType)

        {
            var InquiryEntityList = new List<TransactionInquiryEntity>();
            try
            {
                DateTime stDate;
                DateTime endDate;
                var CashBookList = new List<TBL_CASHBOOK_DETAILS>();
                var BankStatementList = new List<TBL_BSUPLOADDETAIL>();
                var CCDetailList = new List<TBL_MSUPLOADDETAIL>();

                if (Source == "Cash Book")
                {
                    if (DocumentNo != "" && StartDate != "" && EndDate != "" && BankId != 0 && Amount != 0)
                    {
                        var bankCode = "";
                        var GLCode = "";
                        var bankMaster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                        if (bankMaster != null)
                        {
                            bankCode = bankMaster.BANKCODE;
                            GLCode = bankMaster.GLCODE;
                        }
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.DOCUMENTNO == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTION_DATE <= endDate && x.TRANSACTION_DATE >= stDate) && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == GLCode) && x.AMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo != "" && StartDate != "" && EndDate != "" && BankId != 0 && Amount == 0)
                    {
                        var bankCode = "";
                        var GLCode = "";
                        var bankMaster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                        if (bankMaster != null)
                        {
                            bankCode = bankMaster.BANKCODE;
                            GLCode = bankMaster.GLCODE;
                        }
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.DOCUMENTNO == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTION_DATE <= endDate && x.TRANSACTION_DATE >= stDate) && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == GLCode)).ToList();
                    }
                    else if (DocumentNo == "" && StartDate != "" && EndDate != "" && BankId != 0 && Amount == 0)
                    {
                        var bankCode = "";
                        var GLCode = "";
                        var bankMaster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                        if (bankMaster != null)
                        {
                            bankCode = bankMaster.BANKCODE;
                            GLCode = bankMaster.GLCODE;
                        }
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTION_DATE <= endDate && x.TRANSACTION_DATE >= stDate) && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == GLCode)).ToList();
                    }
                    else if (DocumentNo != "" && StartDate == "" && EndDate == "" && BankId != 0 && Amount != 0)
                    {
                        var bankCode = "";
                        var GLCode = "";
                        var bankMaster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                        if (bankMaster != null)
                        {
                            bankCode = bankMaster.BANKCODE;
                            GLCode = bankMaster.GLCODE;
                        }

                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == GLCode) && x.AMOUNT == Amount && x.DOCUMENTNO == DocumentNo).ToList();
                    }
                    else if (DocumentNo == "" && StartDate == "" && EndDate == "" && BankId != 0 && Amount == 0)
                    {
                        var bankCode = "";
                        var GLCode = "";
                        var bankMaster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                        if (bankMaster != null)
                        {
                            bankCode = bankMaster.BANKCODE;
                            GLCode = bankMaster.GLCODE;
                        }

                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == GLCode)).ToList();
                    }
                    else if (DocumentNo != "" && StartDate != "" && EndDate != "" && BankId == 0 && Amount == 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.DOCUMENTNO == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTION_DATE <= endDate && x.TRANSACTION_DATE >= stDate)).ToList();
                    }
                    else if (DocumentNo != "" && StartDate == "" && EndDate == "" && BankId != 0 && Amount == 0)
                    {
                        var bankCode = "";
                        var GLCode = "";
                        var bankMaster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                        if (bankMaster != null)
                        {
                            bankCode = bankMaster.BANKCODE;
                            GLCode = bankMaster.GLCODE;
                        }

                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == GLCode)).ToList();
                    }
                    else if (DocumentNo != "" && StartDate == "" && EndDate == "" && BankId == 0 && Amount == 0)
                    {
                        

                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo).ToList();
                    }
                    else if (DocumentNo == "" && StartDate != "" && EndDate != "" && BankId == 0 && Amount == 0)
                    {
                        
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTION_DATE <= endDate && x.TRANSACTION_DATE >= stDate)).ToList();
                    }
                    else if (DocumentNo == "" && StartDate == "" && EndDate == "" && BankId == 0 && Amount != 0)
                    {
                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.AMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo != "" && StartDate == "" && EndDate == "" && BankId == 0 && Amount != 0)
                    {
                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && x.AMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo == "" && StartDate == "" && EndDate == "" && BankId != 0 && Amount != 0)
                    {
                        var bankCode = "";
                        var GLCode = "";
                        var bankMaster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                        if (bankMaster != null)
                        {
                            bankCode = bankMaster.BANKCODE;
                            GLCode = bankMaster.GLCODE;
                        }

                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == GLCode) && x.AMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo == "" && StartDate != "" && EndDate != "" && BankId != 0 && Amount != 0)
                    {
                        var bankCode = "";
                        var GLCode = "";
                        var bankMaster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                        if (bankMaster != null)
                        {
                            bankCode = bankMaster.BANKCODE;
                            GLCode = bankMaster.GLCODE;
                        }
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTION_DATE <= endDate && x.TRANSACTION_DATE >= stDate) && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == GLCode) && x.AMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo != "" && StartDate != "" && EndDate != "" && BankId == 0 && Amount != 0)
                    {

                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && (x.TRANSACTION_DATE <= endDate && x.TRANSACTION_DATE >= stDate) && x.AMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo == "" && StartDate != "" && EndDate != "" && BankId == 0 && Amount != 0)
                    {

                       
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);


                        CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTION_DATE <= endDate && x.TRANSACTION_DATE >= stDate) && x.AMOUNT == Amount).ToList();
                    }

                    if (CashBookList.Count > 0)
                    {
                        foreach (var item in CashBookList)
                        {
                            var cashbookItem = new TransactionInquiryEntity();
                            cashbookItem.TransactionDate = Convert.ToDateTime(item.TRANSACTION_DATE);
                            cashbookItem.DocumentNo = item.DOCUMENTNO;
                            cashbookItem.MerchantID = "";
                            cashbookItem.VoucherNo = item.VOUCHER_NO;
                            cashbookItem.Amount = Convert.ToDecimal(item.AMOUNT);
                            cashbookItem.SIteID = item.SITE_ID;
                            cashbookItem.ItemId = Convert.ToInt32(item.ID);
                            cashbookItem.ReferenceId = Convert.ToInt32(item.ID);
                            cashbookItem.StatusNo = Convert.ToInt32(item.STATUS);
                            cashbookItem.SIteName = item.SITE_NAME;
                            cashbookItem.CBCustomerId = item.CUSTOMER_ID;
                            cashbookItem.CBReference = item.REFERENCE;
                            cashbookItem.CBRemark = item.REMARKS;
                            cashbookItem.CBSeriesId = item.SERIES_ID;
                            cashbookItem.CBTransType = item.TRANSACTION_TYPE;
                            cashbookItem.CBBranch = item.BRANCH_ID;
                            cashbookItem.StmtType = "CB";

                            if (item.STATUS == 0 || item.STATUS == 450 || item.STATUS == 475 || item.STATUS == 400 || item.STATUS == 401)
                            {
                                cashbookItem.ModifiedBy = item.CREATED_BY;
                                cashbookItem.ModifiedDate = Convert.ToDateTime(item.CREATED_DATETIME);
                            }
                            else
                            {
                                cashbookItem.ModifiedBy = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID).MODIFIEDBY;
                                cashbookItem.ModifiedDate = Convert.ToDateTime(sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID).MODIFIEDDATETIME);
                            }
                            if (item.STATUS == 290 || item.STATUS == 790)
                            {
                                var batchItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);
                                if (batchItem != null)
                                {
                                    if (batchItem.BATCHID != null && batchItem.BATCHID != 0)
                                    {
                                        var batchMaster = sBRSEntities.TBL_BATCHENTRYMASTER.Find(batchItem.BATCHID);
                                        if (batchMaster != null)
                                        {
                                            if (batchMaster.STATUS == 3000)
                                            {
                                                cashbookItem.BatchStatus = "Batch Created";
                                                cashbookItem.BatchNo = batchMaster.BATCHNO;
                                            }
                                            else if (batchMaster.STATUS == 3005)
                                            {
                                                cashbookItem.BatchStatus = "Batch Sent to Bank";
                                                cashbookItem.BatchNo = batchMaster.BATCHNO;
                                            }
                                        }

                                    }
                                }

                            }
                            else if (item.STATUS == 3040 || item.STATUS == 3045 || item.STATUS == 3055)
                            {
                                var batchItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);
                                if (batchItem != null)
                                {
                                    if (batchItem.BATCHID != null && batchItem.BATCHID != 0)
                                    {
                                        var batchMaster = sBRSEntities.TBL_BATCHENTRYMASTER.Find(batchItem.BATCHID);
                                        if (batchMaster != null)
                                        {
                                            if (batchMaster.STATUS == 3040)
                                            {
                                                cashbookItem.BatchStatus = "Over Six Month Batch Created";
                                                cashbookItem.BatchNo = batchMaster.BATCHNO;
                                            }
                                            else if (batchMaster.STATUS == 3045)
                                            {
                                                cashbookItem.BatchStatus = "Over Six Month Batch Sent To IFS";
                                                cashbookItem.BatchNo = batchMaster.BATCHNO;
                                            }
                                            else if (batchMaster.STATUS == 3050)
                                            {
                                                cashbookItem.BatchStatus = "Over Six Month Batch Matched";
                                                cashbookItem.BatchNo = batchMaster.BATCHNO;
                                            }
                                            else if (batchMaster.STATUS == 3055)
                                            {
                                                cashbookItem.BatchStatus = "Over Six Month Batch Item Matched";
                                                cashbookItem.BatchNo = batchMaster.BATCHNO;
                                            }
                                        }

                                    }
                                }
                            }
                            else if (item.STATUS == 3050)
                            {
                                var batchItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);
                                if (batchItem != null)
                                {
                                    if (batchItem.STATEMENTID != null && batchItem.STATEMENTID != 0)
                                    {
                                        var batchMaster = sBRSEntities.TBL_BATCHENTRYMASTER.Find(batchItem.STATEMENTID);
                                        if (batchMaster != null)
                                        {
                                            cashbookItem.BatchStatus = "Over Six Month Batch Item Matched";
                                            cashbookItem.BatchNo = batchMaster.BATCHNO;
                                        }


                                    }
                                }
                            }
                            else if (item.STATUS == 2000 || item.STATUS == 2005)
                            {
                                var batchItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);
                                if (batchItem != null)
                                {
                                    if (batchItem.EFMATCHDETID != null && batchItem.EFMATCHDETID != 0)
                                    {
                                        if (item.STATUS == 2000)
                                        {
                                            cashbookItem.BatchStatus = "Many to Many Matched";
                                            cashbookItem.BatchNo = batchItem.EFMATCHDETID.ToString();
                                        }
                                        if (item.STATUS == 2005)
                                        {
                                            cashbookItem.BatchStatus = "Enforce Matched";
                                            cashbookItem.BatchNo = batchItem.EFMATCHDETID.ToString();
                                        }

                                    }
                                }
                            }

                            cashbookItem.Bank = sBRSEntities.TBL_BANKMASTER.FirstOrDefault(x => x.BANKCODE == item.CASH_BOOK_ID || x.GLCODE == item.CASH_BOOK_ID).NAME;
                            cashbookItem.Mode = item.DOCUMENT_TYPE;
                            var statusMaster = sBRSEntities.TBL_STATUSMASTER.FirstOrDefault(x => x.STATUSNUMBER == item.STATUS);
                            if (statusMaster != null)
                            {
                                cashbookItem.Status = statusMaster.DESCRIPTION;
                            }
                            else
                            {
                                cashbookItem.Status = "";
                            }


                            InquiryEntityList.Add(cashbookItem);
                        }
                    }
                }
                else if (Source == "Bank Statement")
                {
                    if (DocumentNo != "" && StartDate != "" && EndDate != "" && BankId != 0 && Amount != 0)
                    {

                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        var bankId = Convert.ToDecimal(BankId);
                        if (Amount > 0)
                        {
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && x.BANKMASTERID == bankId && x.CREDITAMOUNT == Amount).ToList();
                        }
                        else
                        {
                            Amount = Amount * -1;
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && x.BANKMASTERID == bankId && x.DEBITAMOUNT == Amount).ToList();
                        }

                    }
                    else if (DocumentNo != "" && StartDate == "" && EndDate == "" && BankId != 0 && Amount != 0)
                    {

                     
                        var bankId = Convert.ToDecimal(BankId);
                        if (Amount > 0)
                        {
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && x.BANKMASTERID == bankId && x.CREDITAMOUNT == Amount).ToList();
                        }
                        else
                        {
                            Amount = Amount * -1;
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && x.BANKMASTERID == bankId && x.DEBITAMOUNT == Amount).ToList();
                        }

                    }
                    else if (DocumentNo == "" && StartDate != "" && EndDate != "" && BankId != 0 && Amount == 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        var bankId = Convert.ToDecimal(BankId);
                        BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && x.BANKMASTERID == bankId).ToList();
                    }
                    else if (DocumentNo != "" && StartDate != "" && EndDate != "" && BankId != 0 && Amount == 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        var bankId = Convert.ToDecimal(BankId);
                        BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && x.BANKMASTERID == bankId).ToList();
                    }
                    else if (DocumentNo == "" && StartDate == "" && EndDate == "" && BankId != 0 && Amount == 0)
                    {
                        var bankId = Convert.ToDecimal(BankId);
                        BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == bankId).ToList();
                    }
                    else if (DocumentNo != "" && StartDate != "" && EndDate != "" && BankId == 0 && Amount == 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate)).ToList();
                    }
                    else if (DocumentNo != "" && StartDate == "" && EndDate == "" && BankId != 0 && Amount == 0)
                    {
                        var bankId = Convert.ToDecimal(BankId);
                        BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && x.BANKMASTERID == bankId).ToList();
                    }
                    else if (DocumentNo != "" && StartDate == "" && EndDate == "" && BankId == 0 && Amount == 0)
                    {

                        BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo).ToList();
                    }
                    else if (DocumentNo == "" && StartDate != "" && EndDate != "" && BankId == 0 && Amount == 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate)).ToList();
                    }
                    else if (DocumentNo == "" && StartDate == "" && EndDate == "" && BankId == 0 && Amount != 0)
                    {
                        if (Amount > 0)
                        {
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CREDITAMOUNT == Amount).ToList();
                        }
                        else
                        {
                            Amount = Amount * -1;
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DEBITAMOUNT == Amount).ToList();
                        }
                    }
                    else if (DocumentNo != "" && StartDate == "" && EndDate == "" && BankId == 0 && Amount != 0)
                    {


                        if (Amount > 0)
                        {
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && x.CREDITAMOUNT == Amount).ToList();
                        }
                        else
                        {
                            Amount = Amount * -1;
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && x.DEBITAMOUNT == Amount).ToList();
                        }
                    }
                    else if (DocumentNo == "" && StartDate == "" && EndDate == "" && BankId != 0 && Amount != 0)
                    {
                        var bankId = Convert.ToDecimal(BankId);
                        if (Amount > 0)
                        {
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankId && x.CREDITAMOUNT == Amount).ToList();
                        }
                        else
                        {
                            Amount = Amount * -1;
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankId && x.DEBITAMOUNT == Amount).ToList();
                        }
                    }
                    else if (DocumentNo == "" && StartDate != "" && EndDate != "" && BankId != 0 && Amount != 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        var bankId = Convert.ToDecimal(BankId);
                        if (Amount > 0)
                        {
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && x.BANKMASTERID == bankId && x.CREDITAMOUNT == Amount).ToList();
                        }
                        else
                        {
                            Amount = Amount * -1;
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && x.BANKMASTERID == bankId && x.DEBITAMOUNT == Amount).ToList();
                        }
                    }
                    else if (DocumentNo != "" && StartDate != "" && EndDate != "" && BankId == 0 && Amount != 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);

                        if (Amount > 0)
                        {
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == DocumentNo && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && x.CREDITAMOUNT == Amount).ToList();
                        }
                        else
                        {
                            Amount = Amount * -1;
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.DOCUMENTNO == DocumentNo && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && x.DEBITAMOUNT == Amount).ToList();
                        }
                    }

                    else if (DocumentNo == "" && StartDate != "" && EndDate != "" && BankId == 0 && Amount != 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);

                        if (Amount > 0)
                        {
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && x.CREDITAMOUNT == Amount).ToList();
                        }
                        else
                        {
                            Amount = Amount * -1;
                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && x.DEBITAMOUNT == Amount).ToList();
                        }
                    }
                    if (BankStatementList.Count > 0)
                    {
                        foreach (var item in BankStatementList)
                        {
                            var bsItem = new TransactionInquiryEntity();
                            bsItem.TransactionDate = Convert.ToDateTime(item.TRANSACTIONDATE);
                            bsItem.DocumentNo = item.DOCUMENTNO;
                            bsItem.MerchantID = "";
                            bsItem.VoucherNo = "";
                            bsItem.ItemId = Convert.ToInt32(item.ID);
                            bsItem.CreditAmount = Convert.ToDecimal(item.CREDITAMOUNT);
                            bsItem.DebitAmount = Convert.ToDecimal(item.DEBITAMOUNT);
                            bsItem.ModifiedBy = item.MODIFIEDBY;
                            bsItem.ModifiedDate = Convert.ToDateTime(item.MODIFIEDDATETIME);
                            bsItem.BSBranch = item.BRANCH;
                            bsItem.BSDescription = item.DESCRIPTION;
                            bsItem.StmtType = "BS";
                            var siteid = Convert.ToInt32(item.SITE_ID);

                            var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ID == siteid);
                            if (siteMaster != null)
                            {
                                bsItem.SIteID = siteMaster.SITECODE;
                            }
                            else
                            {
                                bsItem.SIteID = "";
                            }
                            var BankMaster = sBRSEntities.TBL_BANKMASTER.FirstOrDefault(x => x.ID == item.BANKMASTERID);
                            if (BankMaster != null)
                            {
                                bsItem.Bank = BankMaster.NAME;
                            }
                            else
                            {
                                bsItem.Bank = "";
                            }
                            bsItem.Mode = "";
                            var statusMaster = sBRSEntities.TBL_STATUSMASTER.FirstOrDefault(x => x.STATUSNUMBER == item.STATUS);
                            if (statusMaster != null)
                            {
                                bsItem.Status = statusMaster.DESCRIPTION;
                            }
                            else
                            {
                                bsItem.Status = "";
                            }
                            if (item.STATUS == 2000 || item.STATUS == 2005)
                            {
                                
                                        if (item.STATUS == 2000)
                                        {
                                            bsItem.BatchStatus = "Many to Many Matched";
                                            bsItem.BatchNo = item.EFMATCHDETID.ToString();
                                        }
                                        if (item.STATUS == 2005)
                                        {
                                            bsItem.BatchStatus = "Enforce Matched";
                                            bsItem.BatchNo = item.EFMATCHDETID.ToString();
                                        }

                            }
                            bsItem.Remark01 = item.REMARKS01;
                            bsItem.Remark02 = item.REMARKS02;
                            bsItem.StatusNo = Convert.ToInt32(item.STATUS);
                            InquiryEntityList.Add(bsItem);
                        }
                    }

                }
                else if (Source == "CC Statement")
                {
                    if (DocumentNo != "" && StartDate != "" && EndDate != "" && BankId != 0 && Amount != 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        var bankId = Convert.ToDecimal(BankId);
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX == DocumentNo && (x.POSTDATE <= endDate && x.POSTDATE >= stDate) && x.BANKMASTERID == bankId && x.GROSSAMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo != "" && StartDate != "" && EndDate != "" && BankId != 0 && Amount == 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        var bankId = Convert.ToDecimal(BankId);
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX == DocumentNo && (x.POSTDATE <= endDate && x.POSTDATE >= stDate) && x.BANKMASTERID == bankId ).ToList();
                    }
                    else if (DocumentNo != "" && StartDate == "" && EndDate == "" && BankId != 0 && Amount != 0)
                    {
                       
                        var bankId = Convert.ToDecimal(BankId);
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX == DocumentNo && x.BANKMASTERID == bankId && x.GROSSAMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo == "" && StartDate != "" && EndDate != "" && BankId != 0 && Amount == 0)
                    {
                        var bankId = Convert.ToDecimal(BankId);
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.POSTDATE <= endDate && x.POSTDATE >= stDate) && x.BANKMASTERID == bankId).ToList();
                    }
                    else if (DocumentNo == "" && StartDate == "" && EndDate == "" && BankId != 0 && Amount == 0)
                    {
                        var bankID = Convert.ToDecimal(BankId);
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == bankID).ToList();
                    }
                    else if (DocumentNo != "" && StartDate != "" && EndDate != "" && BankId == 0 && Amount == 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX == DocumentNo && (x.POSTDATE <= endDate && x.POSTDATE >= stDate)).ToList();
                    }
                    else if (DocumentNo != "" && StartDate == "" && EndDate == "" && BankId != 0 && Amount == 0)
                    {
                        var bankID = Convert.ToDecimal(BankId);
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX == DocumentNo && x.BANKMASTERID == bankID).ToList();
                    }
                    else if (DocumentNo != "" && StartDate == "" && EndDate == "" && BankId == 0 && Amount == 0)
                    {

                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX == DocumentNo).ToList();
                    }
                    else if (DocumentNo == "" && StartDate != "" && EndDate != "" && BankId == 0 && Amount == 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.POSTDATE <= endDate && x.POSTDATE >= stDate)).ToList();
                    }
                    else if (DocumentNo == "" && StartDate == "" && EndDate == "" && BankId == 0 && Amount != 0)
                    {

                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.GROSSAMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo != "" && StartDate == "" && EndDate == "" && BankId == 0 && Amount != 0)
                    {

                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX == DocumentNo && x.GROSSAMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo == "" && StartDate == "" && EndDate == "" && BankId != 0 && Amount != 0)
                    {
                        var bankID = Convert.ToDecimal(BankId);
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == bankID && x.GROSSAMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo == "" && StartDate != "" && EndDate != "" && BankId != 0 && Amount != 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        var bankID = Convert.ToDecimal(BankId);
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.POSTDATE <= endDate && x.POSTDATE >= stDate) && x.BANKMASTERID == bankID && x.GROSSAMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo != "" && StartDate != "" && EndDate != "" && BankId == 0 && Amount != 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX == DocumentNo && (x.POSTDATE <= endDate && x.POSTDATE >= stDate) && x.GROSSAMOUNT == Amount).ToList();
                    }
                    else if (DocumentNo == "" && StartDate != "" && EndDate != "" && BankId == 0 && Amount != 0)
                    {
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);

                        var bankID = Convert.ToDecimal(BankId);
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.POSTDATE <= endDate && x.POSTDATE >= stDate) && x.GROSSAMOUNT == Amount).ToList();
                    }

                    if (CCDetailList.Count > 0)
                    {
                        foreach (var item in CCDetailList)
                        {
                            var CCItem = new TransactionInquiryEntity();
                            CCItem.PostDate = Convert.ToDateTime(item.POSTDATE);
                            CCItem.DocumentNo = item.CARDSUFFIX;
                            CCItem.MerchantID = item.MERCHANTID;
                            CCItem.ItemId = Convert.ToInt32(item.ID);
                            CCItem.CardNum = item.CARDNUMBER;
                            CCItem.AuthCode = item.AUTHCODE;
                            CCItem.ComAmount = Convert.ToDecimal(item.COMMISIONAMOUNT);
                            CCItem.NetAmount = Convert.ToDecimal(item.NETAMOUNT);
                            CCItem.VoucherNo = "";
                            CCItem.MerchantID = item.MERCHANTID;
                            CCItem.StatusNo = Convert.ToInt32(item.STATUS);
                            CCItem.ModifiedBy = item.MODIFIEDBY;
                            CCItem.ModifiedDate = Convert.ToDateTime(item.MODIFIEDDATETIME);
                            CCItem.CCBranch = item.BRANCH;
                            CCItem.StmtType = "CC";
                            var merchantDet = sBRSEntities.TBL_MERCHANTIDMASTER.FirstOrDefault(x => x.MERCHANTID == item.MERCHANTID);
                            if (merchantDet != null)
                            {
                                CCItem.MerchantName = merchantDet.NAME;
                            }
                            else
                            {
                                CCItem.MerchantName = "";
                            }
                            CCItem.Amount = Convert.ToDecimal(item.GROSSAMOUNT);
                            var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ID == item.SITEID);
                            if (siteMaster != null)
                            {
                                CCItem.SIteID = siteMaster.SITECODE;
                            }
                            else
                            {
                                CCItem.SIteID = "";
                            }
                            var BankMaster = sBRSEntities.TBL_BANKMASTER.FirstOrDefault(x => x.ID == item.BANKMASTERID);
                            if (BankMaster != null)
                            {
                                CCItem.Bank = BankMaster.NAME;
                            }
                            else
                            {
                                CCItem.Bank = "";
                            }
                            CCItem.Mode = "";
                            var statusMaster = sBRSEntities.TBL_STATUSMASTER.FirstOrDefault(x => x.STATUSNUMBER == item.STATUS);
                            if (statusMaster != null)
                            {
                                CCItem.Status = statusMaster.DESCRIPTION;
                            }
                            else
                            {
                                CCItem.Status = "";
                            }
                            if (item.STATUS == 2000 || item.STATUS == 2005)
                            {

                                if (item.STATUS == 2000)
                                {
                                    CCItem.BatchStatus = "Many to Many Matched";
                                    CCItem.BatchNo = item.EFMATCHDETID.ToString();
                                }
                                if (item.STATUS == 2005)
                                {
                                    CCItem.BatchStatus = "Enforce Matched";
                                    CCItem.BatchNo = item.EFMATCHDETID.ToString();
                                }

                            }

                            InquiryEntityList.Add(CCItem);
                        }
                    }
                }
                return InquiryEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "InquiryPageCtrlLogic", "ReserveTransActions");
                return InquiryEntityList;
            }
        }

        public List<MatchedTransEntity> GetMatchedTransaction(int ItemId, int StatusNo, string SelectedType)
        {

            var MatchedTransEntityList = new List<MatchedTransEntity>();
            //var bsUploadList = new List<TBL_BSUPLOADDETAIL>();
            var ccUploadList = new List<TBL_MSUPLOADDETAIL>();

            try
            {
                if (SelectedType == "Cash Book")
                {
                    var RecItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == ItemId);
                    var cbItem = sBRSEntities.TBL_CASHBOOK_DETAILS.FirstOrDefault(x => x.ID == ItemId);
                    if (cbItem.STATUS == 400 || cbItem.STATUS == 401 || cbItem.STATUS == 450 || cbItem.STATUS == 475)
                    {
                        if (cbItem.AMOUNT > 0)
                        {
                            var RecList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.SETOFFID == cbItem.ID).ToList();
                            foreach (var recItem in RecList)
                            {

                                var matchedTransEntity = new MatchedTransEntity();
                                matchedTransEntity.AMOUNT = Convert.ToDecimal(recItem.AMOUNT);
                                matchedTransEntity.DOCUMENTNO = recItem.DOCUMENTNO;
                                matchedTransEntity.TransactionDate = Convert.ToDateTime(recItem.TRANSACTION_DATE);
                                matchedTransEntity.BankName = recItem.CASH_BOOK_ID;
                                matchedTransEntity.Branch = recItem.SITE_NAME;
                                matchedTransEntity.TYPE = "REC";
                                MatchedTransEntityList.Add(matchedTransEntity);
                            }
                        }
                        else
                        {
                            var RecList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ID == cbItem.SETOFFID).ToList();
                            foreach (var recItem in RecList)
                            {

                                var matchedTransEntity = new MatchedTransEntity();
                                matchedTransEntity.AMOUNT = Convert.ToDecimal(recItem.AMOUNT);
                                matchedTransEntity.DOCUMENTNO = recItem.DOCUMENTNO;
                                matchedTransEntity.TransactionDate = Convert.ToDateTime(recItem.TRANSACTION_DATE);
                                matchedTransEntity.BankName = recItem.CASH_BOOK_ID;
                                matchedTransEntity.Branch = recItem.SITE_NAME;
                                matchedTransEntity.TYPE = "REC";
                                MatchedTransEntityList.Add(matchedTransEntity);
                            }
                        }

                    }
                    if (RecItem != null)
                    {
                        if (RecItem.TRANSACTIONPAYMENTMODE != 1)
                        {
                            if (RecItem.STATUS == 20 || RecItem.STATUS == 40 || RecItem.STATUS == 55 || RecItem.STATUS == 150 || RecItem.STATUS == 350 || RecItem.STATUS == 355 || RecItem.STATUS == 280 || RecItem.STATUS == 380 || RecItem.STATUS == 385 || RecItem.STATUS == 710 || RecItem.STATUS == 720 || RecItem.STATUS == 725)
                            {

                                var bsList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.EFMATCHDETID == RecItem.CASHBOOKID).ToList();
                                foreach (var bsItem in bsList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.DebitAMOUNT = Convert.ToDecimal(bsItem.DEBITAMOUNT);
                                    matchedTransEntity.CreditAMOUNT = Convert.ToDecimal(bsItem.CREDITAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = bsItem.DOCUMENTNO;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(bsItem.TRANSACTIONDATE);
                                    matchedTransEntity.BankName = bsItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = bsItem.BRANCH;
                                    matchedTransEntity.TYPE = "BS";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }
                            }
                            else if (RecItem.STATUS == 400 || RecItem.STATUS == 401 || RecItem.STATUS == 450 || RecItem.STATUS == 475)
                            {

                            }
                            else
                            {
                                var bsList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ID == RecItem.STATEMENTID).ToList();
                                foreach (var bsItem in bsList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.DebitAMOUNT = Convert.ToDecimal(bsItem.DEBITAMOUNT);
                                    matchedTransEntity.CreditAMOUNT = Convert.ToDecimal(bsItem.CREDITAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = bsItem.DOCUMENTNO;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(bsItem.TRANSACTIONDATE);
                                    matchedTransEntity.BankName = bsItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = bsItem.BRANCH;
                                    matchedTransEntity.TYPE = "BS";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }

                            }
                        }
                        else
                        {
                            if (RecItem.STATUS == 80 || RecItem.STATUS == 390 || RecItem.STATUS == 715 || RecItem.STATUS == 360)
                            {

                                var CCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.EFMATCHDETID == RecItem.CASHBOOKID).ToList();
                                foreach (var ccItem in CCList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.AMOUNT = Convert.ToDecimal(ccItem.GROSSAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = ccItem.CARDSUFFIX;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(ccItem.POSTDATE);
                                    matchedTransEntity.BankName = ccItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = ccItem.BRANCH;
                                    matchedTransEntity.TYPE = "CC";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }
                            }
                            else if (RecItem.STATUS == 400 || RecItem.STATUS == 401 || RecItem.STATUS == 450 || RecItem.STATUS == 475)
                            {

                            }
                            else
                            {
                                var CCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ID == RecItem.STATEMENTID).ToList();
                                foreach (var ccItem in CCList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.AMOUNT = Convert.ToDecimal(ccItem.GROSSAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = ccItem.CARDSUFFIX;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(ccItem.POSTDATE);
                                    matchedTransEntity.BankName = ccItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = ccItem.BRANCH;
                                    matchedTransEntity.TYPE = "CC";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }

                            }
                        }

                    }
                }
                else if (SelectedType == "Bank Statement")
                {
                    var BSItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ID == ItemId);
                    if (BSItem != null)
                    {

                        if (BSItem.STATUS == 20 || BSItem.STATUS == 40 || BSItem.STATUS == 55 || BSItem.STATUS == 150 || BSItem.STATUS == 350 || BSItem.STATUS == 355 || BSItem.STATUS == 280 || BSItem.STATUS == 380 || BSItem.STATUS == 385 || BSItem.STATUS == 710 || BSItem.STATUS == 720 || BSItem.STATUS == 725)
                        {

                            var RecList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.CASHBOOKID == BSItem.EFMATCHDETID && x.TRANSACTIONPAYMENTMODE != 1).ToList();
                            foreach (var recItem in RecList)
                            {

                                var matchedTransEntity = new MatchedTransEntity();
                                matchedTransEntity.AMOUNT = Convert.ToDecimal(recItem.AMOUNT);
                                matchedTransEntity.DOCUMENTNO = recItem.DOCUMENTNO;
                                matchedTransEntity.TransactionDate = Convert.ToDateTime(recItem.TRANSACTIONDATE);
                                matchedTransEntity.BankName = recItem.TBL_BANKMASTER.NAME;
                                matchedTransEntity.Branch = recItem.TBL_SITEMASTER.SITECODE;
                                matchedTransEntity.TYPE = "REC";
                                MatchedTransEntityList.Add(matchedTransEntity);
                            }
                        }
                        else if (BSItem.STATUS == 500 || BSItem.STATUS == 402)
                        {
                            if (BSItem.DR_CR_TYPE ==1)
                            {
                                var bsList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.SETOFFID == BSItem.ID).ToList();
                                foreach (var bsItem in bsList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.DebitAMOUNT = Convert.ToDecimal(bsItem.DEBITAMOUNT);
                                    matchedTransEntity.CreditAMOUNT = Convert.ToDecimal(bsItem.CREDITAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = bsItem.DOCUMENTNO;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(bsItem.TRANSACTIONDATE);
                                    matchedTransEntity.BankName = bsItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = bsItem.BRANCH;
                                    matchedTransEntity.TYPE = "BS";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }
                            }
                            else
                            {
                                var bsList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ID == BSItem.SETOFFID).ToList();
                                foreach (var bsItem in bsList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.DebitAMOUNT = Convert.ToDecimal(bsItem.DEBITAMOUNT);
                                    matchedTransEntity.CreditAMOUNT = Convert.ToDecimal(bsItem.CREDITAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = bsItem.DOCUMENTNO;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(bsItem.TRANSACTIONDATE);
                                    matchedTransEntity.BankName = bsItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = bsItem.BRANCH;
                                    matchedTransEntity.TYPE = "BS";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }
                            }
                           
                        }
                        else
                        {
                            var RecList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.STATEMENTID == BSItem.ID && x.TRANSACTIONPAYMENTMODE != 1).ToList();
                            foreach (var recItem in RecList)
                            {

                                var matchedTransEntity = new MatchedTransEntity();
                                matchedTransEntity.AMOUNT = Convert.ToDecimal(recItem.AMOUNT);
                                matchedTransEntity.DOCUMENTNO = recItem.DOCUMENTNO;
                                matchedTransEntity.TransactionDate = Convert.ToDateTime(recItem.TRANSACTIONDATE);
                                matchedTransEntity.BankName = recItem.TBL_BANKMASTER.NAME;
                                matchedTransEntity.Branch = recItem.TBL_SITEMASTER.SITECODE;
                                matchedTransEntity.TYPE = "REC";
                                MatchedTransEntityList.Add(matchedTransEntity);
                            }

                        }
                    }
                }
                else if (SelectedType == "CC Statement")
                {
                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == ItemId);
                    if (CCItem != null)
                    {

                        if (CCItem.STATUS == 80 || CCItem.STATUS == 390 || CCItem.STATUS == 715 || CCItem.STATUS == 360)
                        {

                            var RecList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.CASHBOOKID == CCItem.EFMATCHDETID && x.TRANSACTIONPAYMENTMODE == 1).ToList();
                            foreach (var recItem in RecList)
                            {

                                var matchedTransEntity = new MatchedTransEntity();
                                matchedTransEntity.AMOUNT = Convert.ToDecimal(recItem.AMOUNT);
                                matchedTransEntity.DOCUMENTNO = recItem.DOCUMENTNO;
                                matchedTransEntity.TransactionDate = Convert.ToDateTime(recItem.TRANSACTIONDATE);
                                matchedTransEntity.BankName = recItem.TBL_BANKMASTER.NAME;
                                matchedTransEntity.Branch = recItem.TBL_SITEMASTER.SITECODE;
                                matchedTransEntity.TYPE = "REC";
                                MatchedTransEntityList.Add(matchedTransEntity);
                            }
                        }
                        else if (CCItem.STATUS == 403 || CCItem.STATUS ==  502)
                        {
                            if (CCItem.GROSSAMOUNT>0)
                            {
                                var CCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.SETOFFID == CCItem.ID).ToList();
                                foreach (var ccItem in CCList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.AMOUNT = Convert.ToDecimal(ccItem.GROSSAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = ccItem.CARDSUFFIX;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(ccItem.POSTDATE);
                                    matchedTransEntity.BankName = ccItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = ccItem.BRANCH;
                                    matchedTransEntity.TYPE = "CC";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }
                            }
                            else
                            {
                                var CCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ID == CCItem.SETOFFID).ToList();
                                foreach (var ccItem in CCList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.AMOUNT = Convert.ToDecimal(ccItem.GROSSAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = ccItem.CARDSUFFIX;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(ccItem.POSTDATE);
                                    matchedTransEntity.BankName = ccItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = ccItem.BRANCH;
                                    matchedTransEntity.TYPE = "CC";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }
                            }
                        }
                        else
                        {
                            var RecList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.STATEMENTID == CCItem.ID && x.TRANSACTIONPAYMENTMODE == 1).ToList();
                            foreach (var recItem in RecList)
                            {

                                var matchedTransEntity = new MatchedTransEntity();
                                matchedTransEntity.AMOUNT = Convert.ToDecimal(recItem.AMOUNT);
                                matchedTransEntity.DOCUMENTNO = recItem.DOCUMENTNO;
                                matchedTransEntity.TransactionDate = Convert.ToDateTime(recItem.TRANSACTIONDATE);
                                matchedTransEntity.BankName = recItem.TBL_BANKMASTER.NAME;
                                matchedTransEntity.Branch = recItem.TBL_SITEMASTER.SITECODE;
                                matchedTransEntity.TYPE = "REC";
                                MatchedTransEntityList.Add(matchedTransEntity);
                            }

                        }
                    }
                }
                return MatchedTransEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "InquiryPageCtrlLogic", "GetSuggestedTransList");
                return MatchedTransEntityList;
            }
        }

        public List<MatchedTransEntity> GetMatchedTransactionEF(int ItemId, int StatusNo,string Mode,string BtachNo, string SelectedType)
        {

            var MatchedTransEntityList = new List<MatchedTransEntity>();
            //var bsUploadList = new List<TBL_BSUPLOADDETAIL>();
            var ccUploadList = new List<TBL_MSUPLOADDETAIL>();

            try
            {
                if (SelectedType == "Cash Book")
                {
                    var RecItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == ItemId);
                    var cbItem = sBRSEntities.TBL_CASHBOOK_DETAILS.FirstOrDefault(x => x.ID == ItemId);
                    if (cbItem.STATUS == 400 || cbItem.STATUS == 401 || cbItem.STATUS == 450 || cbItem.STATUS == 475)
                    {
                        if (cbItem.AMOUNT > 0)
                        {
                            var RecList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.SETOFFID == cbItem.ID).ToList();
                            foreach (var recItem in RecList)
                            {

                                var matchedTransEntity = new MatchedTransEntity();
                                matchedTransEntity.AMOUNT = Convert.ToDecimal(recItem.AMOUNT);
                                matchedTransEntity.DOCUMENTNO = recItem.DOCUMENTNO;
                                matchedTransEntity.TransactionDate = Convert.ToDateTime(recItem.TRANSACTION_DATE);
                                matchedTransEntity.BankName = recItem.CASH_BOOK_ID;
                                matchedTransEntity.Branch = recItem.SITE_NAME;
                                matchedTransEntity.TYPE = "REC";
                                MatchedTransEntityList.Add(matchedTransEntity);
                            }
                        }
                        else
                        {
                            var RecList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ID == cbItem.SETOFFID).ToList();
                            foreach (var recItem in RecList)
                            {

                                var matchedTransEntity = new MatchedTransEntity();
                                matchedTransEntity.AMOUNT = Convert.ToDecimal(recItem.AMOUNT);
                                matchedTransEntity.DOCUMENTNO = recItem.DOCUMENTNO;
                                matchedTransEntity.TransactionDate = Convert.ToDateTime(recItem.TRANSACTION_DATE);
                                matchedTransEntity.BankName = recItem.CASH_BOOK_ID;
                                matchedTransEntity.Branch = recItem.SITE_NAME;
                                matchedTransEntity.TYPE = "REC";
                                MatchedTransEntityList.Add(matchedTransEntity);
                            }
                        }

                    }
                    if (RecItem != null)
                    {
                        if (RecItem.TRANSACTIONPAYMENTMODE != 1)
                        {
                            if (RecItem.STATUS == 20 || RecItem.STATUS == 40 || RecItem.STATUS == 55 || RecItem.STATUS == 150 || RecItem.STATUS == 350 || RecItem.STATUS == 355 || RecItem.STATUS == 280 || RecItem.STATUS == 380 || RecItem.STATUS == 385 || RecItem.STATUS == 710 || RecItem.STATUS == 720 || RecItem.STATUS == 725)
                            {

                                var bsList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.EFMATCHDETID == RecItem.CASHBOOKID).ToList();
                                foreach (var bsItem in bsList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.DebitAMOUNT = Convert.ToDecimal(bsItem.DEBITAMOUNT);
                                    matchedTransEntity.CreditAMOUNT = Convert.ToDecimal(bsItem.CREDITAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = bsItem.DOCUMENTNO;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(bsItem.TRANSACTIONDATE);
                                    matchedTransEntity.BankName = bsItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = bsItem.BRANCH;
                                    matchedTransEntity.TYPE = "BS";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }
                            }
                            else if (RecItem.STATUS == 400 || RecItem.STATUS == 401 || RecItem.STATUS == 450 || RecItem.STATUS == 475)
                            {

                            }
                            else
                            {
                                var bsList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ID == RecItem.STATEMENTID).ToList();
                                foreach (var bsItem in bsList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.DebitAMOUNT = Convert.ToDecimal(bsItem.DEBITAMOUNT);
                                    matchedTransEntity.CreditAMOUNT = Convert.ToDecimal(bsItem.CREDITAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = bsItem.DOCUMENTNO;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(bsItem.TRANSACTIONDATE);
                                    matchedTransEntity.BankName = bsItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = bsItem.BRANCH;
                                    matchedTransEntity.TYPE = "BS";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }

                            }
                        }
                        else
                        {
                            if (RecItem.STATUS == 80 || RecItem.STATUS == 390 || RecItem.STATUS == 715 || RecItem.STATUS == 360)
                            {

                                var CCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.EFMATCHDETID == RecItem.CASHBOOKID).ToList();
                                foreach (var ccItem in CCList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.AMOUNT = Convert.ToDecimal(ccItem.GROSSAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = ccItem.CARDSUFFIX;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(ccItem.POSTDATE);
                                    matchedTransEntity.BankName = ccItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = ccItem.BRANCH;
                                    matchedTransEntity.TYPE = "CC";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }
                            }
                            else if (RecItem.STATUS == 400 || RecItem.STATUS == 401 || RecItem.STATUS == 450 || RecItem.STATUS == 475)
                            {

                            }
                            else
                            {
                                var CCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ID == RecItem.STATEMENTID).ToList();
                                foreach (var ccItem in CCList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.AMOUNT = Convert.ToDecimal(ccItem.GROSSAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = ccItem.CARDSUFFIX;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(ccItem.POSTDATE);
                                    matchedTransEntity.BankName = ccItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = ccItem.BRANCH;
                                    matchedTransEntity.TYPE = "CC";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }

                            }
                        }

                    }
                }
                else if (SelectedType == "Bank Statement")
                {
                    var BSItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ID == ItemId);
                    if (BSItem != null)
                    {

                        if (BSItem.STATUS == 20 || BSItem.STATUS == 40 || BSItem.STATUS == 55 || BSItem.STATUS == 150 || BSItem.STATUS == 350 || BSItem.STATUS == 355 || BSItem.STATUS == 280 || BSItem.STATUS == 380 || BSItem.STATUS == 385 || BSItem.STATUS == 710 || BSItem.STATUS == 720 || BSItem.STATUS == 725)
                        {

                            var RecList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.CASHBOOKID == BSItem.EFMATCHDETID && x.TRANSACTIONPAYMENTMODE != 1).ToList();
                            foreach (var recItem in RecList)
                            {

                                var matchedTransEntity = new MatchedTransEntity();
                                matchedTransEntity.AMOUNT = Convert.ToDecimal(recItem.AMOUNT);
                                matchedTransEntity.DOCUMENTNO = recItem.DOCUMENTNO;
                                matchedTransEntity.TransactionDate = Convert.ToDateTime(recItem.TRANSACTIONDATE);
                                matchedTransEntity.BankName = recItem.TBL_BANKMASTER.NAME;
                                matchedTransEntity.Branch = recItem.TBL_SITEMASTER.SITECODE;
                                matchedTransEntity.TYPE = "REC";
                                MatchedTransEntityList.Add(matchedTransEntity);
                            }
                        }
                        else if (BSItem.STATUS == 500 || BSItem.STATUS == 402)
                        {
                            if (BSItem.DR_CR_TYPE == 1)
                            {
                                var bsList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.SETOFFID == BSItem.ID).ToList();
                                foreach (var bsItem in bsList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.DebitAMOUNT = Convert.ToDecimal(bsItem.DEBITAMOUNT);
                                    matchedTransEntity.CreditAMOUNT = Convert.ToDecimal(bsItem.CREDITAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = bsItem.DOCUMENTNO;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(bsItem.TRANSACTIONDATE);
                                    matchedTransEntity.BankName = bsItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = bsItem.BRANCH;
                                    matchedTransEntity.TYPE = "BS";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }
                            }
                            else
                            {
                                var bsList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ID == BSItem.SETOFFID).ToList();
                                foreach (var bsItem in bsList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.DebitAMOUNT = Convert.ToDecimal(bsItem.DEBITAMOUNT);
                                    matchedTransEntity.CreditAMOUNT = Convert.ToDecimal(bsItem.CREDITAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = bsItem.DOCUMENTNO;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(bsItem.TRANSACTIONDATE);
                                    matchedTransEntity.BankName = bsItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = bsItem.BRANCH;
                                    matchedTransEntity.TYPE = "BS";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }
                            }

                        }
                        else
                        {
                            var RecList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.STATEMENTID == BSItem.ID && x.TRANSACTIONPAYMENTMODE != 1).ToList();
                            foreach (var recItem in RecList)
                            {

                                var matchedTransEntity = new MatchedTransEntity();
                                matchedTransEntity.AMOUNT = Convert.ToDecimal(recItem.AMOUNT);
                                matchedTransEntity.DOCUMENTNO = recItem.DOCUMENTNO;
                                matchedTransEntity.TransactionDate = Convert.ToDateTime(recItem.TRANSACTIONDATE);
                                matchedTransEntity.BankName = recItem.TBL_BANKMASTER.NAME;
                                matchedTransEntity.Branch = recItem.TBL_SITEMASTER.SITECODE;
                                matchedTransEntity.TYPE = "REC";
                                MatchedTransEntityList.Add(matchedTransEntity);
                            }

                        }
                    }
                }
                else if (SelectedType == "CC Statement")
                {
                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == ItemId);
                    if (CCItem != null)
                    {

                        if (CCItem.STATUS == 80 || CCItem.STATUS == 390 || CCItem.STATUS == 715 || CCItem.STATUS == 360)
                        {

                            var RecList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.CASHBOOKID == CCItem.EFMATCHDETID && x.TRANSACTIONPAYMENTMODE == 1).ToList();
                            foreach (var recItem in RecList)
                            {

                                var matchedTransEntity = new MatchedTransEntity();
                                matchedTransEntity.AMOUNT = Convert.ToDecimal(recItem.AMOUNT);
                                matchedTransEntity.DOCUMENTNO = recItem.DOCUMENTNO;
                                matchedTransEntity.TransactionDate = Convert.ToDateTime(recItem.TRANSACTIONDATE);
                                matchedTransEntity.BankName = recItem.TBL_BANKMASTER.NAME;
                                matchedTransEntity.Branch = recItem.TBL_SITEMASTER.SITECODE;
                                matchedTransEntity.TYPE = "REC";
                                MatchedTransEntityList.Add(matchedTransEntity);
                            }
                        }
                        else if (CCItem.STATUS == 403 || CCItem.STATUS == 502)
                        {
                            if (CCItem.GROSSAMOUNT > 0)
                            {
                                var CCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.SETOFFID == CCItem.ID).ToList();
                                foreach (var ccItem in CCList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.AMOUNT = Convert.ToDecimal(ccItem.GROSSAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = ccItem.CARDSUFFIX;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(ccItem.POSTDATE);
                                    matchedTransEntity.BankName = ccItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = ccItem.BRANCH;
                                    matchedTransEntity.TYPE = "CC";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }
                            }
                            else
                            {
                                var CCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ID == CCItem.SETOFFID).ToList();
                                foreach (var ccItem in CCList)
                                {

                                    var matchedTransEntity = new MatchedTransEntity();
                                    matchedTransEntity.AMOUNT = Convert.ToDecimal(ccItem.GROSSAMOUNT);
                                    matchedTransEntity.DOCUMENTNO = ccItem.CARDSUFFIX;
                                    matchedTransEntity.TransactionDate = Convert.ToDateTime(ccItem.POSTDATE);
                                    matchedTransEntity.BankName = ccItem.TBL_BANKMASTER.NAME;
                                    matchedTransEntity.Branch = ccItem.BRANCH;
                                    matchedTransEntity.TYPE = "CC";
                                    MatchedTransEntityList.Add(matchedTransEntity);
                                }
                            }
                        }
                        else
                        {
                            var RecList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.STATEMENTID == CCItem.ID && x.TRANSACTIONPAYMENTMODE == 1).ToList();
                            foreach (var recItem in RecList)
                            {

                                var matchedTransEntity = new MatchedTransEntity();
                                matchedTransEntity.AMOUNT = Convert.ToDecimal(recItem.AMOUNT);
                                matchedTransEntity.DOCUMENTNO = recItem.DOCUMENTNO;
                                matchedTransEntity.TransactionDate = Convert.ToDateTime(recItem.TRANSACTIONDATE);
                                matchedTransEntity.BankName = recItem.TBL_BANKMASTER.NAME;
                                matchedTransEntity.Branch = recItem.TBL_SITEMASTER.SITECODE;
                                matchedTransEntity.TYPE = "REC";
                                MatchedTransEntityList.Add(matchedTransEntity);
                            }

                        }
                    }
                }
                return MatchedTransEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "InquiryPageCtrlLogic", "GetSuggestedTransList");
                return MatchedTransEntityList;
            }
        }
        public List<TransactionRecGLEntity> RetrieveGLTransActions(int StatusNo, string Mode, string BtachNo)
        {
            var TransactionRecGLEntityList = new List<TransactionRecGLEntity>();
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        DateTime stDate;
                        DateTime endDate;
                        var efMatchId = Convert.ToInt32(BtachNo);
                        var RecGlList = new List<TBL_RECONCILEGLDETAIL>();
                        var BankStatementList = new List<TBL_BSUPLOADDETAIL>();
                        var CCDetailList = new List<TBL_MSUPLOADDETAIL>();
                        RecGlList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.EFMATCHDETID == efMatchId && (x.STATUS == 2000 || x.STATUS ==2005)).ToList();
                        
                        if (RecGlList.Count > 0)
                        {
                            foreach (var item in RecGlList)
                            {
                                var cashbookItem = new TransactionRecGLEntity();
                                cashbookItem.ID = Convert.ToInt32(item.ID);
                                cashbookItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                                cashbookItem.DocumentNo = item.DOCUMENTNO;
                                cashbookItem.Amount = Convert.ToDecimal(item.AMOUNT);
                                cashbookItem.SIte = item.TBL_SITEMASTER;
                                cashbookItem.Bank = item.TBL_BANKMASTER;
                                cashbookItem.Mode = sBRSEntities.TBL_PAYMENTMODE.FirstOrDefault(x => x.ID == item.TRANSACTIONPAYMENTMODE);
                                cashbookItem.Status = Convert.ToInt32(item.STATUS);
                                cashbookItem.VoucherNo = item.VOUCHERNO;
                                TransactionRecGLEntityList.Add(cashbookItem);
                            }
                        }
                        return TransactionRecGLEntityList;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "InquiryPageCtrlLogic", "RetrieveGLTransActions-Transaction");
                        transaction.Rollback();
                        return TransactionRecGLEntityList;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "InquiryPageCtrlLogic", "RetrieveGLTransActions");
                return TransactionRecGLEntityList;
            }
        }

        public List<TransactionStatementEntity> RetrieveSTMTTransActions(int StatusNo, string Mode, string BtachNo, string SelectedType)
        {
            var TransactionStatementEntityList = new List<TransactionStatementEntity>();

            try
            {
                DateTime stDate;
                DateTime endDate;
                var BankStatementList = new List<TBL_BSUPLOADDETAIL>();
                var CCDetailList = new List<TBL_MSUPLOADDETAIL>();
                var efMatchId = Convert.ToInt32(BtachNo);
                if (SelectedType == "Cash Book") 
                {
                    if (Mode == "CREDIT CARD")
                    {
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.EFMATCHDETID == efMatchId && (x.STATUS == 2000 || x.STATUS == 2005)).ToList();
                        if (CCDetailList.Count > 0)
                        {

                            foreach (var item in CCDetailList)
                            {
                                var StatementItem = new TransactionStatementEntity();
                                StatementItem.ID = Convert.ToInt32(item.ID);
                                StatementItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                                StatementItem.DocumentNo = item.CARDSUFFIX;
                                StatementItem.Amount = Convert.ToDecimal(item.GROSSAMOUNT);
                                StatementItem.SIte = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ID == item.SITEID);
                                StatementItem.Bank = item.TBL_BANKMASTER;
                                StatementItem.Status = Convert.ToInt32(item.STATUS);
                                StatementItem.StatementType = "CC";
                                TransactionStatementEntityList.Add(StatementItem);
                            }
                        }
                    }
                    else
                    {
                        BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.EFMATCHDETID == efMatchId && (x.STATUS == 2000 || x.STATUS == 2005)).ToList();
                        if (BankStatementList.Count > 0)
                        {
                            foreach (var item in BankStatementList)
                            {
                                var StatementItem = new TransactionStatementEntity();
                                StatementItem.ID = Convert.ToInt32(item.ID);
                                StatementItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                                StatementItem.DocumentNo = item.DOCUMENTNO;
                                StatementItem.Amount = Convert.ToDecimal(item.CREDITAMOUNT) + (Convert.ToDecimal(item.DEBITAMOUNT) * -1);
                                var siteId = 0;
                                if (item.SITE_ID != "0" && item.SITE_ID != null && item.SITE_ID != "")
                                {
                                    siteId = Convert.ToInt32(item.SITE_ID);
                                    StatementItem.SIte = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ID == siteId);
                                }
                                else
                                {
                                    StatementItem.SIte = null;
                                }
                                StatementItem.Bank = item.TBL_BANKMASTER;
                                StatementItem.Status = Convert.ToInt32(item.STATUS);
                                StatementItem.StatementType = "BS";
                                TransactionStatementEntityList.Add(StatementItem);
                            }
                        }
                    }
                }
                else if (SelectedType == "CC Statement")
                {
                    CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.EFMATCHDETID == efMatchId && (x.STATUS == 2000 || x.STATUS == 2005)).ToList();
                    if (CCDetailList.Count > 0)
                    {
                        foreach (var item in CCDetailList)
                        {
                            var StatementItem = new TransactionStatementEntity();
                            StatementItem.ID = Convert.ToInt32(item.ID);
                            StatementItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                            StatementItem.DocumentNo = item.CARDSUFFIX;
                            StatementItem.Amount = Convert.ToDecimal(item.GROSSAMOUNT);
                            StatementItem.SIte = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ID == item.SITEID);
                            StatementItem.Bank = item.TBL_BANKMASTER;
                            StatementItem.Status = Convert.ToInt32(item.STATUS);
                            StatementItem.StatementType = "CC";
                            TransactionStatementEntityList.Add(StatementItem);
                        }
                    }
                }
                else if (SelectedType == "Bank Statement")
                {
                    BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.EFMATCHDETID == efMatchId && (x.STATUS == 2000 || x.STATUS == 2005)).ToList();
                    if (BankStatementList.Count > 0)
                    {
                        foreach (var item in BankStatementList)
                        {
                            var StatementItem = new TransactionStatementEntity();
                            StatementItem.ID = Convert.ToInt32(item.ID);
                            StatementItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                            StatementItem.DocumentNo = item.DOCUMENTNO;
                            StatementItem.Amount = Convert.ToDecimal(item.CREDITAMOUNT) + (Convert.ToDecimal(item.DEBITAMOUNT) * -1);
                            var siteId = 0;
                            if (item.SITE_ID != "0" && item.SITE_ID != null && item.SITE_ID != "")
                            {
                                siteId = Convert.ToInt32(item.SITE_ID);
                                StatementItem.SIte = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ID == siteId);
                            }
                            else
                            {
                                StatementItem.SIte = null;
                            }
                            StatementItem.Bank = item.TBL_BANKMASTER;
                            StatementItem.Status = Convert.ToInt32(item.STATUS);
                            StatementItem.StatementType = "BS";
                            TransactionStatementEntityList.Add(StatementItem);
                        }
                    }
                }





                return TransactionStatementEntityList;


            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "InquiryPageCtrlLogic", "RetrieveSTMTTransActions");
                return TransactionStatementEntityList;
            }
        }

        public struct TransactionRecGLEntity
        {
            public int ID { get; set; }
            public bool IsSelected { get; set; }
            public string TransactionDate { get; set; }
            public string DocumentNo { get; set; }
            public decimal Amount { get; set; }
            public TBL_SITEMASTER SIte { get; set; }
            public TBL_BANKMASTER Bank { get; set; }
            public TBL_PAYMENTMODE Mode { get; set; }
            public int Status { get; set; }
            public string VoucherNo { get; set; }
        }

        public struct TransactionStatementEntity
        {
            public int ID { get; set; }
            public bool IsSelected { get; set; }
            public string TransactionDate { get; set; }
            public string DocumentNo { get; set; }
            public decimal Amount { get; set; }
            public TBL_SITEMASTER SIte { get; set; }
            public TBL_BANKMASTER Bank { get; set; }
            public TBL_PAYMENTMODE Mode { get; set; }
            public string StatementType { get; set; }
            public int Status { get; set; }
        }
        public struct MatchedTransEntity
        {
            public string DOCUMENTNO { get; set; }
            public decimal AMOUNT { get; set; }
            public decimal DebitAMOUNT { get; set; }
            public decimal CreditAMOUNT { get; set; }
            public string DocumentType { get; set; }
            public string BankName { get; set; }

            public string TYPE { get; set; }
            public string Branch { get; set; }
            public TBL_BANKMASTER SelectedBank { get; set; }
            public DateTime TransactionDate { get; set; }
            public int rawIndex { get; set; }

            public int StatementiD { get; set; }
        }

        public struct TransactionInquiryEntity
        {
            public DateTime TransactionDate { get; set; }
            public DateTime PostDate { get; set; }
            public string DocumentNo { get; set; }
            public string VoucherNo { get; set; }
            public string MerchantID { get; set; }
            public string MerchantName { get; set; }
            public string CardNum { get; set; }
            public string AuthCode { get; set; }
            public decimal NetAmount { get; set; }
            public decimal DebitAmount { get; set; }
            public decimal CreditAmount { get; set; }
            public decimal ComAmount { get; set; }
            public decimal Amount { get; set; }
            public string SIteID { get; set; }
            public string SIteName { get; set; }
            public string Bank { get; set; }
            public string Mode { get; set; }
            public string Status { get; set; }
            public int StatusNo { get; set; }
            public DateTime ModifiedDate { get; set; }
            public string ModifiedBy { get; set; }
            public string CBRemark { get; set; }
            public string CBTransType { get; set; }
            public string CBReference { get; set; }
            public string CBCustomerId { get; set; }
            public string CBSeriesId { get; set; }
            public string CBBranch { get; set; }
            public string BSBranch { get; set; }
            public string BSDescription { get; set; }
            public string CCBranch { get; set; }
            public string Remark01 { get; set; }
            public string Remark02 { get; set; }
            public string StmtType { get; set; }
            public int ItemId { get; set; }
            public int ReferenceId { get; set; }
            public string BatchNo { get; set; }
            public string BatchStatus { get; set; }

        }
    }
}

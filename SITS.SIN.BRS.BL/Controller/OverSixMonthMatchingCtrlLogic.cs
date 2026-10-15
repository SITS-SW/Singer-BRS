using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class OverSixMonthMatchingCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<BatchReferenceEntity> RetrieveAdjustmentTrans(string BatchNo, string currentUser, string currentLocation, string employeeType)
        {

            var BatchReferenceEntityList = new List<BatchReferenceEntity>();
            var ReferenceMode = "";
            try
            {


                var BatchEntryMaster = sBRSEntities.TBL_BATCHENTRYMASTER.Where(x => x.ISACTIVE == 1 && x.BATCHTYPE == "OS" && x.BATCHNO == BatchNo && x.STATUS == 3045).ToList();
                if (BatchEntryMaster.Count > 0)
                {
                    foreach (var item in BatchEntryMaster)
                    {
                        var ReferenceItem = new BatchReferenceEntity();
                        ReferenceItem.BatchEntryID = Convert.ToInt32(item.ID);
                        ReferenceItem.BatchNo = item.BATCHNO;
                        ReferenceItem.BankId = Convert.ToInt32(item.TRANSACTIONBANKID);
                        ReferenceItem.Amount = Convert.ToDecimal(item.AMOUNT);
                        ReferenceItem.BankName = sBRSEntities.TBL_BANKMASTER.Find(item.TRANSACTIONBANKID).NAME;
                        BatchReferenceEntityList.Add(ReferenceItem);
                    }
                }

                return BatchReferenceEntityList;


            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "OverSixMonthMatchingCtrlLogic", "RetrieveSTMTTransActions");
                return BatchReferenceEntityList;
            }
        }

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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "OverSixMonthMatchingCtrlLogic", "GetActiveBankMaster");
                return BankList;
            }
        }
        public List<BatchReferenceEntity> RetrieveRGLTransActions(string BatchNo, string currentUser, string currentLocation, string employeeType)
        {

            var BatchReferenceEntityList = new List<BatchReferenceEntity>();
            var ReferenceMode = "";
            try
            {
                var tblCashBookDetails = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.DOCUMENT_TYPE == "CHECK" && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.REMARKS == BatchNo).ToList();
                if (tblCashBookDetails.Count > 0)
                {
                    foreach (var item in tblCashBookDetails)
                    {
                        var recItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);
                        if (recItem != null)
                        {
                            var ReferenceItem = new BatchReferenceEntity();
                            ReferenceItem.BatchEntryID = Convert.ToInt32(recItem.ID);
                            ReferenceItem.BatchNo = item.REMARKS;
                            ReferenceItem.BankId = Convert.ToInt32(recItem.TRANSACTIONBANKID);
                            ReferenceItem.Amount = Convert.ToDecimal(recItem.AMOUNT);
                            ReferenceItem.BankName = sBRSEntities.TBL_BANKMASTER.Find(recItem.TRANSACTIONBANKID).NAME;
                            BatchReferenceEntityList.Add(ReferenceItem);
                        }

                    }
                }

                return BatchReferenceEntityList;


            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "OverSixMonthMatchingCtrlLogic", "RetrieveSTMTTransActions");
                return BatchReferenceEntityList;
            }
        }

        public List<TransactionEntity> RetrieveMatchedTrans(string StartDate, string EndDate, int BankId)
        {
            var TransactionEntityList = new List<TransactionEntity>();

            try
            {
                DateTime stDate;
                DateTime endDate;
                stDate = Convert.ToDateTime(StartDate);
                endDate = Convert.ToDateTime(EndDate);

                var OsMatchedList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0  && x.STATUS == 3055 && x.TRANSACTIONBANKID== BankId && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate)).ToList();
                if (OsMatchedList.Count > 0)
                {
                    foreach (var item in OsMatchedList)
                    {
                        var StatementItem = new TransactionEntity();
                        StatementItem.ID = Convert.ToInt32(item.ID);
                        StatementItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                        StatementItem.DocumentNo = item.DOCUMENTNO;
                        StatementItem.Amount = Convert.ToDecimal(item.AMOUNT);
                        StatementItem.Bank = item.TBL_BANKMASTER.NAME;
                        if (item.NOTE == "OSREMOVE")
                        {
                            StatementItem.Status = "Tagged as Removed from Matched";
                        }
                        else if (item.NOTE == "PLTRANSFERED")
                        {
                            StatementItem.Status = "Tagged as P/L Transfered from Matched";
                        }
                        else
                        {
                            StatementItem.Status = "Over Six Month Matched";
                        }

                        var batchMaster = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.ID == item.BATCHID);
                        if (batchMaster != null)
                        {
                            StatementItem.BatchNo = batchMaster.BATCHNO;
                        }
                        TransactionEntityList.Add(StatementItem);
                    }
                }




                return TransactionEntityList;


            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "OverSixMonthMatchingCtrlLogic", "RetrieveMatchedTrans");
                return TransactionEntityList;
            }
        }
        public bool ProcessTransActions(List<BatchReferenceEntity> GLTransactioList, List<BatchReferenceEntity> STMTTransactioList, string Remarks, string currentUser, string currentLocation, string employeeType)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        var BatchMasterId = 0;

                        if (GLTransactioList.Count > 0 && STMTTransactioList.Count > 0)
                        {
                            foreach (var STitem in STMTTransactioList)
                            {
                                var batchEntryMaster = sBRSEntities.TBL_BATCHENTRYMASTER.Find(STitem.BatchEntryID);
                                if (batchEntryMaster != null)
                                {
                                    batchEntryMaster.STATUS = 3050;
                                    batchEntryMaster.MODIFIEDBY = currentUser;
                                    batchEntryMaster.MODIFIEDDATETIME = DateTime.Now;
                                    batchEntryMaster.MODIFIEDLOCATION = currentLocation;

                                    var recBatchList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.STATUS == 3045 && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BATCHID == batchEntryMaster.ID).ToList();

                                    if (recBatchList.Count > 0)
                                    {
                                        foreach (var item in recBatchList)
                                        {
                                            item.STATUS = 3055;
                                            var CashBookDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID);
                                            if (CashBookDetail != null)
                                            {
                                                CashBookDetail.STATUS = 3055;
                                            }



                                            var recHistory = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == item.ID);
                                            if (recHistory != null)
                                            {
                                                recHistory.ISACTIVE = 0;
                                                var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = item.ID, DOCUMENTNO = recHistory.DOCUMENTNO, AMOUNT = recHistory.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = recHistory.UNDERREMITANCESTATUS, TRANSACTIONBANKID = recHistory.TRANSACTIONBANKID, REASONID = recHistory.REASONID, TRANSACTIONPAYMENTMODE = recHistory.TRANSACTIONPAYMENTMODE.ToString(), MANUALPUNCHSTATUS = recHistory.MANUALPUNCHSTATUS, CCOFFLINESTATUS = recHistory.CCOFFLINESTATUS, ACCOUNTTYPE = recHistory.ACCOUNTTYPE, ISSUEDCHEQUESTATUS = recHistory.ISSUEDCHEQUESTATUS, HEADOFFICEDEPOSITSTATUS = recHistory.HEADOFFICEDEPOSITSTATUS, NOTE = Remarks, STATUS = 3055, TRANSACTIONDATE = recHistory.TRANSACTIONDATE, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                            }
                                        }
                                    }
                                    var stAmoun = STitem.Amount * -1;
                                    var GLtran = GLTransactioList.FirstOrDefault(x => x.BankId == STitem.BankId && x.Amount == stAmoun);
                                    if (GLtran.BatchNo != "")
                                    {
                                        var recDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.Find(GLtran.BatchEntryID);
                                        if (recDetail != null)
                                        {
                                            recDetail.STATUS = 3050;
                                            recDetail.MODIFIEDBY = currentUser;
                                            recDetail.MODIFIEDDATETIME = DateTime.Now;
                                            recDetail.MODIFIEDLOCATION = currentLocation;
                                            recDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                            recDetail.STATEMENTID = batchEntryMaster.ID;

                                            var CashBookDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(recDetail.CASHBOOKID);
                                            if (CashBookDetail != null)
                                            {
                                                CashBookDetail.STATUS = 3050;
                                            }



                                            var recHistory = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == recDetail.ID);
                                            if (recHistory != null)
                                            {
                                                recHistory.ISACTIVE = 0;
                                                var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = recDetail.ID, DOCUMENTNO = recHistory.DOCUMENTNO, AMOUNT = recHistory.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = recHistory.UNDERREMITANCESTATUS, TRANSACTIONBANKID = recHistory.TRANSACTIONBANKID, REASONID = recHistory.REASONID, TRANSACTIONPAYMENTMODE = recHistory.TRANSACTIONPAYMENTMODE.ToString(), MANUALPUNCHSTATUS = recHistory.MANUALPUNCHSTATUS, CCOFFLINESTATUS = recHistory.CCOFFLINESTATUS, ACCOUNTTYPE = recHistory.ACCOUNTTYPE, ISSUEDCHEQUESTATUS = recHistory.ISSUEDCHEQUESTATUS, HEADOFFICEDEPOSITSTATUS = recHistory.HEADOFFICEDEPOSITSTATUS, NOTE = Remarks, STATUS = 3050, TRANSACTIONDATE = recHistory.TRANSACTIONDATE, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                            }



                                            sBRSEntities.SaveChanges();
                                        }
                                    }
                                }

                            }


                        }
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "OverSixMonthMatchingCtrlLogic", "ProcessTransActions-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "OverSixMonthMatchingCtrlLogic", "ProcessTransActions");
                return false;
            }
        }

        public bool ProcessPLTransActions(List<SelectedDetailEntity> FiteredIdList, string currentUser, string currentLocation, string employeeType)
        {

            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {


                        if (FiteredIdList.Count > 0)
                        {
                            foreach (var item in FiteredIdList)
                            {
                                var Tbl_recDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == item.ItemId);

                                if (Tbl_recDetail != null)
                                {
                                    Tbl_recDetail.NOTE = "PLTRANSFERED";
                                    Tbl_recDetail.MODIFIEDDATETIME = DateTime.Now;
                                    Tbl_recDetail.MODIFIEDBY = currentUser;
                                    Tbl_recDetail.MODIFIEDLOCATION = currentLocation;
                                }
                            }


                        }
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;

                    }
                    catch (Exception ex)
                    {

                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "OverSixMonthMatchingCtrlLogic", "ProcessPLTransActions-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "OverSixMonthMatchingCtrlLogic", "ProcessPLTransActions");
                return false;
            }
        }

        public bool ProcessRemoveTransActions(List<SelectedDetailEntity> FiteredIdList, string currentUser, string currentLocation, string employeeType)
        {

            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {


                        if (FiteredIdList.Count > 0)
                        {

                            foreach (var item in FiteredIdList)
                            {
                                var Tbl_recDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == item.ItemId);

                                if (Tbl_recDetail != null)
                                {
                                    Tbl_recDetail.NOTE = "OSREMOVE";
                                    Tbl_recDetail.MODIFIEDDATETIME = DateTime.Now;
                                    Tbl_recDetail.MODIFIEDBY = currentUser;
                                    Tbl_recDetail.MODIFIEDLOCATION = currentLocation;
                                }
                            }

                        }



                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;

                    }
                    catch (Exception ex)
                    {

                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "OverSixMonthMatchingCtrlLogic", "ProcessTransActions-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "OverSixMonthMatchingCtrlLogic", "ProcessTransActions");
                return false;
            }
        }

        public struct TransactionEntity
        {
            public int ID { get; set; }
            public bool IsSelected { get; set; }
            public string TransactionDate { get; set; }
            public string DocumentNo { get; set; }
            public decimal Amount { get; set; }
            public string Bank { get; set; }
            public string Status { get; set; }
            public string BatchNo { get; set; }
        }
        public struct BatchReferenceEntity
        {
            public int BatchEntryID { get; set; }
            public string BatchNo { get; set; }
            public decimal Amount { get; set; }
            public string BankName { get; set; }
            public int BankId { get; set; }
        }

        public struct SelectedDetailEntity
        {
            public int ItemId { get; set; }
        }
    }
}

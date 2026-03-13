using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Utility;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.IFS.DataAccess;
using SITS.SIN.BRS.Utility.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class ReconciliationStartupCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public List<TBL_BANKMASTER> GetActiveBankMaster()
        {

            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();

            try
            {

                tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();

                return tBL_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "ReconciliationStartupCtrlLogic", "GetActiveBankMaster");
                return tBL_BANKMASTERList;
            }
        }
        public List<TBL_PAYMENTMODE> GetActivePaymentTypeList()
        {

            var tBL_PAYMENTMODEList = new List<TBL_PAYMENTMODE>();

            try
            {

                tBL_PAYMENTMODEList = sBRSEntities.TBL_PAYMENTMODE.Where(x => x.ISACTIVE == 1).ToList();

                return tBL_PAYMENTMODEList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "ReconciliationStartupCtrlLogic", "GetActivePaymentTypeList");
                return tBL_PAYMENTMODEList;
            }
        }
        public List<TBL_RSLPERIODMASTER> GetActiveRslPeriodList()
        {
            var tBL_RSLPERIODMASTERList = new List<TBL_RSLPERIODMASTER>();
            var tBL_RSLPERIODMASTERListRet = new List<TBL_RSLPERIODMASTER>();
            try
            {
                tBL_RSLPERIODMASTERList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1 && x.STATUS != "300").ToList();
                tBL_RSLPERIODMASTERListRet = tBL_RSLPERIODMASTERList.OrderByDescending(x => x.STARTDATE).ToList();
                return tBL_RSLPERIODMASTERListRet;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "ReconciliationStartupCtrlLogic", "GetActiveRslPeriodList");
                return tBL_RSLPERIODMASTERListRet;
            }
        }

        public decimal GetBankBalance(string GlCode, int RslPeriodId)
        {


            var RunningBalanceList = new List<TBL_BSUPLOADDETAIL>();
            decimal runningBalance = 0;
            try
            {

                var startDate = sBRSEntities.TBL_RSLPERIODMASTER.FirstOrDefault(x => x.ID == RslPeriodId).STARTDATE;
                var endDate = sBRSEntities.TBL_RSLPERIODMASTER.FirstOrDefault(x => x.ID == RslPeriodId).ENDDATE;
                if (GlCode == "All")
                {
                    RunningBalanceList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= startDate)).ToList();
                    runningBalance = Convert.ToDecimal(RunningBalanceList.Select(x => x.RUNNINGBALANCE).LastOrDefault());
                    return runningBalance;
                }
                else
                {
                    var BankMaster = sBRSEntities.TBL_BANKMASTER.FirstOrDefault(x => x.GLCODE == GlCode);
                    if (BankMaster != null)
                    {
                        RunningBalanceList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.BANKMASTERID == BankMaster.ID && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= startDate)).ToList();
                        runningBalance = Convert.ToDecimal(RunningBalanceList.Select(x => x.RUNNINGBALANCE).LastOrDefault());
                        return runningBalance;
                    }


                }
                return runningBalance;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "ReconciliationStartupCtrlLogic", "GetActiveRslPeriodList");
                return runningBalance;
            }
        }

        public string ProcessReconcileBS(int bankId, int rslPeriodId, int PaymentModeId, string GlCode, string ShortCode, string paymentMode, DateTime fromDate, DateTime ReconDate, decimal bankBalance, string note, string CurrentUser, string CurrentLocation)
        {
            string TransStatus = "";
            //  IFSDataAccess iFSDataAccess = new IFSDataAccess();

            try
            {
                DateTime reconDate = Convert.ToDateTime(ReconDate);
                sBRSEntities.Database.CommandTimeout = 180;
                var ReservedList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.RESSTATUS == 1).ToList();
                var RecSummeryId = 0;
                if (ReservedList.Count > 0)
                {
                    TransStatus = "DataReserved";
                }
                else
                {
                    var BSUploadDetailList = new List<TBL_BSUPLOADDETAIL>();

                    var AcivePaymentModeIdList = sBRSEntities.TBL_PAYMENTMODE.Where(x => x.ISACTIVE == 1).ToList();
                    if (paymentMode == "Bank Slip")
                    {
                        var TarnsPaymentModeId = 3;
                        TarnsPaymentModeId = Convert.ToInt32(AcivePaymentModeIdList.FirstOrDefault(x => x.NAME == "Bank Slip").ID);
                        var BSReconList = new List<TBL_CASHBOOK_DETAILS>();
                        if (GlCode == "ALL")
                        {
                            BSReconList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE ==1 && x.ISDELETE == 0 && x.DOCUMENT_TYPE == "BS" && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 630 || x.STATUS == 600 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                        }
                        else
                        {
                            BSReconList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENT_TYPE == "BS" && (x.CASH_BOOK_ID == GlCode || x.CASH_BOOK_ID == ShortCode) && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 630 || x.STATUS == 600 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                        }

                        if (BSReconList.Count > 0)
                        {
                            if (bankId == 0)
                            {
                                BSUploadDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => (x.TRANSACTIONDATE >= fromDate && x.TRANSACTIONDATE <= reconDate) && x.STATUS == 0).ToList();
                            }
                            else
                            {
                                BSUploadDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.BANKMASTERID == bankId && (x.TRANSACTIONDATE >= fromDate && x.TRANSACTIONDATE <= reconDate) && x.STATUS == 0).ToList();
                            }


                            if (BSUploadDetailList.Count == 0)
                            {
                                TransStatus = "NoUploadedData";
                                return TransStatus;
                            }
                            else
                            {

                                var tBL_RECONCILEGLSUMMARY = new TBL_RECONCILEGLSUMMARY();
                                tBL_RECONCILEGLSUMMARY = new TBL_RECONCILEGLSUMMARY { BANKMASTERID = bankId, RSLPERIODID = rslPeriodId, PAYMENTMODEID = PaymentModeId, BANKBALANCE = bankBalance, RECONCILATIONDATE = reconDate, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, STATUS = 1, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, NOTE = note };
                                sBRSEntities.TBL_RECONCILEGLSUMMARY.Add(tBL_RECONCILEGLSUMMARY);
                                sBRSEntities.SaveChanges();
                                Common.UpdatePIPStatus(1);

                                RecSummeryId = Convert.ToInt32(tBL_RECONCILEGLSUMMARY.ID);

                                var tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL();
                                var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY();
                                foreach (var item in BSReconList)
                                {
                                    var RfromDateBs = item.TRANSACTION_DATE.Value.AddDays(-30);
                                    var RtodateBs = item.TRANSACTION_DATE.Value.AddDays(30);

                                    var RDfromDateBs = item.TRANSACTION_DATE.Value.AddDays(-180);
                                    var RDtodateBs = item.TRANSACTION_DATE.Value.AddDays(180);
                                    var stateMentId = 0;
                                    var BankId = 0;
                                    var curBankId = 0;
                                    var SiteId = 0;
                                    var status = 0;
                                    var BankMaster = sBRSEntities.TBL_BANKMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && (x.GLCODE == item.CASH_BOOK_ID || x.BANKCODE == item.CASH_BOOK_ID));
                                    var SiteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.SITECODE == item.SITE_ID);

                                    if (BankMaster != null && SiteMaster != null)
                                    {
                                        BankId = Convert.ToInt32(BankMaster.ID);
                                        SiteId = Convert.ToInt32(SiteMaster.ID);
                                    }
                                    if (BankId != 0 && SiteId != 0)
                                    {
                                        var accountType = "";
                                        var SITEID = SiteId.ToString();
                                        if (!string.IsNullOrEmpty(item.DOCUMENTNO))
                                        {

                                            if (item.AMOUNT > 0)
                                            {
                                                accountType = "Credit";
                                                var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE ==1 && x.ISDELETE == 0 && x.BANKMASTERID == BankId && x.TRANSACTIONDATE >= RfromDateBs && x.TRANSACTIONDATE <= RtodateBs && x.SITE_ID == SITEID && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                if (ReconcileItem != null)
                                                {
                                                    status = 10;
                                                    stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                    ReconcileItem.STATUS = 10;
                                                    ReconcileItem.MODIFIEDBY = CurrentUser;
                                                    ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                    ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                    item.STATUS = 10;
                                                }
                                                else
                                                {
                                                    ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankId && x.TRANSACTIONDATE >= RfromDateBs && x.TRANSACTIONDATE <= RtodateBs && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                    if (ReconcileItem != null)
                                                    {
                                                        status = 15;
                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                        ReconcileItem.STATUS = 15;
                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                        item.STATUS = 15;
                                                    }
                                                    else
                                                    {
                                                        ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDateBs && x.TRANSACTIONDATE <= RtodateBs && x.SITE_ID == SITEID && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 410;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 410;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                            item.STATUS = 410;
                                                        }
                                                        else
                                                        {
                                                            ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDateBs && x.TRANSACTIONDATE <= RtodateBs && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                            if (ReconcileItem != null)
                                                            {
                                                                status = 415;
                                                                stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                ReconcileItem.STATUS = 415;
                                                                ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                item.STATUS = 415;
                                                            }
                                                            else
                                                            {

                                                                var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDateBs && x.TRANSACTIONDATE <= RtodateBs && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();

                                                                if (ReconcileItemBSList.Count > 0)
                                                                {
                                                                    var TotAmount = ReconcileItemBSList.Sum(x => x.CREDITAMOUNT);
                                                                    if (item.AMOUNT == TotAmount)
                                                                    {
                                                                        item.STATUS = 20;
                                                                        foreach (var RecItem in ReconcileItemBSList)
                                                                        {

                                                                            status = 20;
                                                                            stateMentId = Convert.ToInt32(RecItem.ID);
                                                                            RecItem.STATUS = 20;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                            RecItem.EFMATCHDETID = item.ID;
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                        if (ReconcileItemList.Count > 0)
                                                                        {
                                                                            var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                            if (item.AMOUNT == POIAmount)
                                                                            {
                                                                                item.STATUS = 150;
                                                                                foreach (var RecItem in ReconcileItemList)
                                                                                {

                                                                                    status = 150;
                                                                                    stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                    RecItem.STATUS = 150;
                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                    if (RecItem.STATEMENTTYPE == "BS")
                                                                                    {
                                                                                        var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                        if (BsItem != null)
                                                                                        {
                                                                                            BsItem.STATUS = 150;
                                                                                            BsItem.MODIFIEDBY = CurrentUser;
                                                                                            BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                            BsItem.EFMATCHDETID = item.ID;
                                                                                        }
                                                                                    }
                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 5;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 5;
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 5;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 5;
                                                                            }

                                                                        }


                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                    if (ReconcileItemList.Count > 0)
                                                                    {
                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                        if (item.AMOUNT == POIAmount)
                                                                        {
                                                                            item.STATUS = 150;
                                                                            foreach (var RecItem in ReconcileItemList)
                                                                            {

                                                                                status = 150;
                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                RecItem.STATUS = 150;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                                {
                                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                    if (BsItem != null)
                                                                                    {
                                                                                        BsItem.STATUS = 150;
                                                                                        BsItem.MODIFIEDBY = CurrentUser;
                                                                                        BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                        BsItem.EFMATCHDETID = item.ID;
                                                                                    }
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 5;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 5;
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 5;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 5;
                                                                        }

                                                                    }


                                                                }
                                                            }
                                                        }

                                                    }
                                                }
                                            }
                                            else if (item.AMOUNT < 0)
                                            {
                                                accountType = "Debit";
                                                var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankId && x.TRANSACTIONDATE >= RDfromDateBs && x.TRANSACTIONDATE <= RDtodateBs && x.SITE_ID == SITEID && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                if (ReconcileItem != null)
                                                {
                                                    status = 10;
                                                    stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                    ReconcileItem.STATUS = 10;
                                                    ReconcileItem.MODIFIEDBY = CurrentUser;
                                                    ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                    ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                    item.STATUS = 10;
                                                }
                                                else
                                                {
                                                    ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankId && x.TRANSACTIONDATE >= RDfromDateBs && x.TRANSACTIONDATE <= RDtodateBs && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                    if (ReconcileItem != null)
                                                    {
                                                        status = 15;
                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                        ReconcileItem.STATUS = 15;
                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                        item.STATUS = 15;
                                                    }
                                                    else
                                                    {
                                                        ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDateBs && x.TRANSACTIONDATE <= RDtodateBs && x.SITE_ID == SITEID && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 410;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 410;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                            item.STATUS = 410;
                                                        }
                                                        else
                                                        {
                                                            ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDateBs && x.TRANSACTIONDATE <= RDtodateBs && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                            if (ReconcileItem != null)
                                                            {
                                                                status = 415;
                                                                stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                ReconcileItem.STATUS = 415;
                                                                ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                item.STATUS = 415;
                                                            }
                                                            else
                                                            {

                                                                var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDateBs && x.TRANSACTIONDATE <= RDtodateBs && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();

                                                                if (ReconcileItemBSList.Count > 0)
                                                                {
                                                                    var TotAmount = ReconcileItemBSList.Sum(x => x.DEBITAMOUNT);
                                                                    if (item.AMOUNT == (TotAmount * -1))
                                                                    {
                                                                        item.STATUS = 20;
                                                                        foreach (var RecItem in ReconcileItemBSList)
                                                                        {

                                                                            status = 20;
                                                                            stateMentId = Convert.ToInt32(RecItem.ID);
                                                                            RecItem.STATUS = 20;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                            RecItem.EFMATCHDETID = item.ID;
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                        if (ReconcileItemList.Count > 0)
                                                                        {
                                                                            var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                            if (item.AMOUNT == POIAmount)
                                                                            {
                                                                                item.STATUS = 150;
                                                                                foreach (var RecItem in ReconcileItemList)
                                                                                {

                                                                                    status = 150;
                                                                                    stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                    RecItem.STATUS = 150;
                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                    if (RecItem.STATEMENTTYPE == "BS")
                                                                                    {
                                                                                        var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                        if (BsItem != null)
                                                                                        {
                                                                                            BsItem.STATUS = 150;
                                                                                            BsItem.MODIFIEDBY = CurrentUser;
                                                                                            BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                            BsItem.EFMATCHDETID = item.ID;
                                                                                        }
                                                                                    }
                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 5;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 5;
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 5;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 5;
                                                                            }

                                                                        }


                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                    if (ReconcileItemList.Count > 0)
                                                                    {
                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                        if (item.AMOUNT == POIAmount)
                                                                        {
                                                                            item.STATUS = 150;
                                                                            foreach (var RecItem in ReconcileItemList)
                                                                            {

                                                                                status = 150;
                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                RecItem.STATUS = 150;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                                {
                                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                    if (BsItem != null)
                                                                                    {
                                                                                        BsItem.STATUS = 150;
                                                                                        BsItem.MODIFIEDBY = CurrentUser;
                                                                                        BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                        BsItem.EFMATCHDETID = item.ID;
                                                                                    }
                                                                                }
                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 5;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 5;
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 5;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 5;
                                                                        }

                                                                    }


                                                                }
                                                            }
                                                        }

                                                    }
                                                }
                                            }

                                        }
                                        else
                                        {
                                            if (item.AMOUNT > 0)
                                            {
                                                accountType = "Credit";
                                            }
                                            else
                                            {
                                                accountType = "Debit";
                                            }
                                            if (item.STATUS == 290 || item.STATUS == 790)
                                            {
                                                status = Convert.ToInt32(item.STATUS);
                                                stateMentId = 0;
                                            }
                                            else
                                            {
                                                status = 5;
                                                stateMentId = 0;
                                                item.STATUS = 5;
                                            }
                                        }

                                        var tBL_RECONCILEGLDETAILExists = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);

                                        //var tblBSUploadDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(stateMentId);
                                        //if (tblBSUploadDetail != null)
                                        //{
                                        //    tblBSUploadDetail.STATUS = status;
                                        //    tblBSUploadDetail.MODIFIEDDATETIME = DateTime.Now;
                                        //    tblBSUploadDetail.MODIFIEDLOCATION = CurrentLocation;
                                        //    tblBSUploadDetail.MODIFIEDBY = CurrentUser;
                                        //}


                                        if (tBL_RECONCILEGLDETAILExists == null)
                                        {
                                            if (status == 15 || status == 10 || status == 150 || status == 410 || status == 415 || status == 20)
                                            {
                                                tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL { RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID, DOCUMENTNO = item.DOCUMENTNO, VOUCHERNO = item.VOUCHER_NO, AMOUNT = item.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId, MNUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", TRANSACTIONMATCHEDDATE = DateTime.Now, STATUS = status, SITEID = SiteId, TRANSACTIONDATE = item.TRANSACTION_DATE, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, CASHBOOKID = item.ID, ISDELETE = 0 };
                                                sBRSEntities.TBL_RECONCILEGLDETAIL.Add(tBL_RECONCILEGLDETAIL);
                                                sBRSEntities.SaveChanges();

                                                if (status == 410 || status == 415)
                                                {

                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, PREVBANKID = BankId, CURRENTBANKID = curBankId, AMOUNT = item.AMOUNT, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }

                                                //                      UpdateAuditTrails("Reconcile GL Detail Data Saved",
                                                //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAIL.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                                                //CurrentUser, CurrentLocation);

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = item.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                            }
                                            else
                                            {
                                                tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL { RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID, DOCUMENTNO = item.DOCUMENTNO, VOUCHERNO = item.VOUCHER_NO, AMOUNT = item.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId, MNUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", TRANSACTIONMATCHEDDATE = null, STATUS = status, SITEID = SiteId, TRANSACTIONDATE = item.TRANSACTION_DATE, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, CASHBOOKID = item.ID, ISDELETE = 0 };
                                                sBRSEntities.TBL_RECONCILEGLDETAIL.Add(tBL_RECONCILEGLDETAIL);
                                                sBRSEntities.SaveChanges();

                                                //                      UpdateAuditTrails("Reconcile GL Detail Data Saved",
                                                //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAIL.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                                                //CurrentUser, CurrentLocation);

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = item.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                            }

                                            // sBRSEntities.SaveChanges();
                                        }
                                        else
                                        {
                                            if (status == 15 || status == 10 || status == 150 || status == 410 || status == 415 || status == 20)
                                            {
                                                // var datachange = string.Empty;
                                                //  BankBalance = BankBalance + Convert.ToDouble(item.AMOUNT);
                                                //datachange = datachange + "Field:NAME :Pre-Val:" + tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID + ": New-Val:" + tBL_RECONCILEGLSUMMARY.ID + ";";
                                                tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID;
                                                tBL_RECONCILEGLDETAILExists.DOCUMENTNO = item.DOCUMENTNO;
                                                tBL_RECONCILEGLDETAILExists.VOUCHERNO = item.VOUCHER_NO;
                                                tBL_RECONCILEGLDETAILExists.AMOUNT = Convert.ToDecimal(item.AMOUNT);
                                                tBL_RECONCILEGLDETAILExists.MATCHEDSTATUS = "";
                                                tBL_RECONCILEGLDETAILExists.UNDERREMITANCESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONBANKID = BankId;
                                                tBL_RECONCILEGLDETAILExists.REASONID = null;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONPAYMENTMODE = TarnsPaymentModeId;
                                                tBL_RECONCILEGLDETAILExists.MNUALPUNCHSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.CCOFFLINESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.ACCOUNTTYPE = accountType;
                                                tBL_RECONCILEGLDETAILExists.ISSUEDCHEQUESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.HEADOFFICEDEPOSITSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.NOTE = "";
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                //datachange = datachange + "Field:NAME :Pre-Val:" + tBL_RECONCILEGLDETAILExists.STATUS + ": New-Val:" + status + ";";
                                                tBL_RECONCILEGLDETAILExists.STATUS = status;
                                                tBL_RECONCILEGLDETAILExists.SITEID = SiteId;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONDATE = item.TRANSACTION_DATE;
                                                tBL_RECONCILEGLDETAILExists.STATEMENTID = stateMentId;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDBY = CurrentUser;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDDATETIME = DateTime.Now;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.ISACTIVE = 1;

                                                if (status == 410 || status == 415)
                                                {
                                                    var tblReconcileBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                   
                                                    if (tblReconcileBankChangeExist != null)
                                                    {
                                                        tblReconcileBankChangeExist.ISACTIVE = 0;
                                                    }

                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, PREVBANKID = BankId, CURRENTBANKID = curBankId, AMOUNT = item.AMOUNT, STATEMENTID=stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }

                                                var tBL_RECONCILEGLHISTORYExist = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID);
                                                if (tBL_RECONCILEGLHISTORYExist != null)
                                                {
                                                    tBL_RECONCILEGLHISTORYExist.ISACTIVE = 0;
                                                }

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = item.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                //sBRSEntities.SaveChanges();
                                                //                   UpdateAuditTrails("Reconcile GL Data Changed",
                                                //"DOCUMENTNO:" + tBL_RECONCILEGLDETAILExists.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAILExists.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);
                                            }
                                            else if (status == 290 || status == 790)
                                            {

                                            }
                                            else
                                            {
                                                //var datachange = string.Empty;
                                                //BankBalance = BankBalance + Convert.ToDouble(item.AMOUNT);
                                                //datachange = datachange + "Field:NAME :Pre-Val:" + tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID + ": New-Val:" + tBL_RECONCILEGLSUMMARY.ID + ";";
                                                tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID;
                                                tBL_RECONCILEGLDETAILExists.DOCUMENTNO = item.DOCUMENTNO;
                                                tBL_RECONCILEGLDETAILExists.VOUCHERNO = item.VOUCHER_NO;
                                                tBL_RECONCILEGLDETAILExists.AMOUNT = item.AMOUNT;
                                                tBL_RECONCILEGLDETAILExists.MATCHEDSTATUS = "";
                                                tBL_RECONCILEGLDETAILExists.UNDERREMITANCESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONBANKID = BankId;
                                                tBL_RECONCILEGLDETAILExists.REASONID = null;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONPAYMENTMODE = TarnsPaymentModeId;
                                                tBL_RECONCILEGLDETAILExists.MNUALPUNCHSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.CCOFFLINESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.ACCOUNTTYPE = accountType;
                                                tBL_RECONCILEGLDETAILExists.ISSUEDCHEQUESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.HEADOFFICEDEPOSITSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.NOTE = "";
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = null;
                                                //datachange = datachange + "Field:NAME :Pre-Val:" + tBL_RECONCILEGLDETAILExists.STATUS + ": New-Val:" + status + ";";
                                                tBL_RECONCILEGLDETAILExists.STATUS = status;
                                                tBL_RECONCILEGLDETAILExists.SITEID = SiteId;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONDATE = item.TRANSACTION_DATE;
                                                tBL_RECONCILEGLDETAILExists.STATEMENTID = stateMentId;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDBY = CurrentUser;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDDATETIME = DateTime.Now;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.ISACTIVE = 1;

                                                var tBL_RECONCILEGLHISTORYExist = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID);
                                                if (tBL_RECONCILEGLHISTORYExist != null)
                                                {
                                                    tBL_RECONCILEGLHISTORYExist.ISACTIVE = 0;
                                                }

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = item.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                //sBRSEntities.SaveChanges();
                                                //                   UpdateAuditTrails("Reconcile GL Data Changed",
                                                //"DOCUMENTNO:" + tBL_RECONCILEGLDETAILExists.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAILExists.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);
                                            }

                                        }

                                        // item.STATUS = status;
                                    }

                                    sBRSEntities.SaveChanges();
                                }


                            }
                        }
                        else
                        {
                            TransStatus = "NoDataInIFS";
                            return TransStatus;
                        }
                    }

                }
                sBRSEntities.SaveChanges();
                UpdateTresuryAttend();
                Common.UpdatePIPStatus(0);
                return TransStatus;



            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "ReconciliationStartupCtrlLogic", "ProcessReconcileBS");
                TransStatus = "Error";
                Common.UpdatePIPStatus(0);
                return TransStatus;
            }
        }

        public string ProcessReconcileCH(int bankId, int rslPeriodId, int PaymentModeId, string GlCode, string ShortCode, string paymentMode, DateTime fromDate, DateTime ReconDate, decimal bankBalance, string note, string CurrentUser, string CurrentLocation)
        {
            string TransStatus = "";
            //  IFSDataAccess iFSDataAccess = new IFSDataAccess();

            try
            {
                DateTime reconDate = Convert.ToDateTime(ReconDate);
                // var PaymentMode = "CHECK";

                var ReservedList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.RESSTATUS == 1).ToList();
                // var stateMentId = 0;
                var RecSummeryId = 0;
                if (ReservedList.Count > 0)
                {
                    TransStatus = "DataReserved";
                }
                else
                {

                    //var BankId = 0;
                    //var SiteId = 0;
                    var BSUploadDetailList = new List<TBL_BSUPLOADDETAIL>();
                    //var CCUploadDetailList = new List<TBL_MSUPLOADDETAIL>();
                    //var MSUploadDetailList = new List<TBL_CCSUPLOADDETAIL>();

                    var AcivePaymentModeIdList = sBRSEntities.TBL_PAYMENTMODE.Where(x => x.ISACTIVE == 1).ToList();

                    if (paymentMode == "Cheque")
                    {
                        var TarnsPaymentModeId = 2;
                        TarnsPaymentModeId = Convert.ToInt32(AcivePaymentModeIdList.FirstOrDefault(x => x.NAME == "Cheque").ID);
                        var CheckReconList = new List<TBL_CASHBOOK_DETAILS>();
                        if (GlCode == "ALL")
                        {
                            CheckReconList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENT_TYPE == "CHECK" && (x.STATUS == 0 || x.STATUS == 25 || x.STATUS == 305 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 630 || x.STATUS == 605 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                        }
                        else
                        {
                            CheckReconList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENT_TYPE == "CHECK" && (x.CASH_BOOK_ID == GlCode || x.CASH_BOOK_ID == ShortCode) && (x.STATUS == 0 || x.STATUS == 25 || x.STATUS == 305 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 630 || x.STATUS == 605 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                        }

                        // var ifsGLDataList = iFSDataAccess.GetIFSGL_Details(GlCode, PaymentMode, fromDate, reconDate);
                        if (CheckReconList.Count > 0)
                        {
                            if (bankId == 0)
                            {
                                BSUploadDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => (x.TRANSACTIONDATE >= fromDate && x.TRANSACTIONDATE <= reconDate) && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                            }
                            else
                            {
                                BSUploadDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.BANKMASTERID == bankId && (x.TRANSACTIONDATE >= fromDate && x.TRANSACTIONDATE <= reconDate) && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                            }

                            if (BSUploadDetailList.Count == 0)
                            {
                                TransStatus = "NoUploadedData";
                                return TransStatus;
                            }
                            else
                            {
                                var tBL_RECONCILEGLSUMMARY = new TBL_RECONCILEGLSUMMARY();
                                tBL_RECONCILEGLSUMMARY = new TBL_RECONCILEGLSUMMARY { BANKMASTERID = bankId, RSLPERIODID = rslPeriodId, PAYMENTMODEID = PaymentModeId, BANKBALANCE = bankBalance, RECONCILATIONDATE = reconDate, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, STATUS = 1, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, NOTE = note };
                                sBRSEntities.TBL_RECONCILEGLSUMMARY.Add(tBL_RECONCILEGLSUMMARY);
                                sBRSEntities.SaveChanges();
                                Common.UpdatePIPStatus(1);

                                RecSummeryId = Convert.ToInt32(tBL_RECONCILEGLSUMMARY.ID);

                                var tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL();
                                var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY();
                                // double BankBalance = 0;
                                foreach (var item in CheckReconList)
                                {

                                    var RfromDateCh = item.TRANSACTION_DATE.Value.AddDays(-30);
                                    var RtodateCh = item.TRANSACTION_DATE.Value.AddDays(30);
                                    var RDfromDateCh = item.TRANSACTION_DATE.Value.AddDays(-180);
                                    var RDtodateCh = item.TRANSACTION_DATE.Value.AddDays(180);
                                    var BankId = 0;
                                    var SiteId = 0;
                                    var curBankId = 0;
                                    var status = 0;
                                    var stateMentId = 0;
                                    var BankMaster = sBRSEntities.TBL_BANKMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && (x.GLCODE == item.CASH_BOOK_ID || x.BANKCODE == item.CASH_BOOK_ID));
                                    var SiteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.SITECODE == item.SITE_ID);


                                    if (BankMaster != null && SiteMaster != null)
                                    {
                                        BankId = Convert.ToInt32(BankMaster.ID);
                                        SiteId = Convert.ToInt32(SiteMaster.ID);
                                        var accountType = "";
                                        var SITEID = SiteId.ToString();
                                        if (!string.IsNullOrEmpty(item.DOCUMENTNO))
                                        {
                                            if (item.AMOUNT > 0)
                                            {
                                                accountType = "Credit";

                                                var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankId && x.TRANSACTIONDATE >= RfromDateCh && x.TRANSACTIONDATE <= RtodateCh && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                if (ReconcileItem != null)
                                                {
                                                    status = 30;
                                                    stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                    ReconcileItem.STATUS = 30;
                                                    ReconcileItem.MODIFIEDBY = CurrentUser;
                                                    ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                    ReconcileItem.MODIFIEDDATETIME = DateTime.Now;

                                                    item.STATUS = 30;
                                                }
                                                else
                                                {
                                                    ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == item.DOCUMENTNO && x.TRANSACTIONDATE >= RfromDateCh && x.TRANSACTIONDATE <= RtodateCh && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                    if (ReconcileItem != null)
                                                    {
                                                        status = 35;
                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                        ReconcileItem.STATUS = 35;
                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                        curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                        item.STATUS = 35;
                                                    }
                                                    else
                                                    {

                                                        var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDateCh && x.TRANSACTIONDATE <= RtodateCh && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                                                        if (ReconcileItemBSList.Count > 0)
                                                        {
                                                            var TotAmount = ReconcileItemBSList.Sum(x => x.CREDITAMOUNT);
                                                            if (item.AMOUNT == TotAmount)
                                                            {
                                                                item.STATUS = 40;
                                                                foreach (var RecItem in ReconcileItemBSList)
                                                                {

                                                                    status = 40;
                                                                    stateMentId = Convert.ToInt32(RecItem.ID);
                                                                    RecItem.STATUS = 40;
                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    RecItem.EFMATCHDETID = item.ID;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                if (ReconcileItemList.Count > 0)
                                                                {
                                                                    var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                    if (item.AMOUNT == POIAmount)
                                                                    {
                                                                        item.STATUS = 350;
                                                                        foreach (var RecItem in ReconcileItemList)
                                                                        {

                                                                            status = 350;
                                                                            stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                            RecItem.STATUS = 350;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                            if (RecItem.STATEMENTTYPE == "BS")
                                                                            {
                                                                                var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                if (BsItem != null)
                                                                                {
                                                                                    BsItem.STATUS = 350;
                                                                                    BsItem.MODIFIEDBY = CurrentUser;
                                                                                    BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                    BsItem.EFMATCHDETID = item.ID;
                                                                                }
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 25;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 25;
                                                                        }

                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                    {
                                                                        status = Convert.ToInt32(item.STATUS);
                                                                        stateMentId = 0;
                                                                    }
                                                                    else
                                                                    {
                                                                        status = 25;
                                                                        stateMentId = 0;
                                                                        item.STATUS = 25;
                                                                    }

                                                                }


                                                            }
                                                        }
                                                        else
                                                        {
                                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                            if (ReconcileItemList.Count > 0)
                                                            {
                                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                if (item.AMOUNT == POIAmount)
                                                                {
                                                                    item.STATUS = 350;
                                                                    foreach (var RecItem in ReconcileItemList)
                                                                    {

                                                                        status = 350;
                                                                        stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                        RecItem.STATUS = 350;
                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                        if (RecItem.STATEMENTTYPE == "BS")
                                                                        {
                                                                            var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                            if (BsItem != null)
                                                                            {
                                                                                BsItem.STATUS = 350;
                                                                                BsItem.MODIFIEDBY = CurrentUser;
                                                                                BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                BsItem.EFMATCHDETID = item.ID;
                                                                            }
                                                                        }
                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                    {
                                                                        status = Convert.ToInt32(item.STATUS);
                                                                        stateMentId = 0;
                                                                    }
                                                                    else
                                                                    {
                                                                        status = 25;
                                                                        stateMentId = 0;
                                                                        item.STATUS = 25;
                                                                    }

                                                                }

                                                            }
                                                            else
                                                            {
                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                {
                                                                    status = Convert.ToInt32(item.STATUS);
                                                                    stateMentId = 0;
                                                                }
                                                                else
                                                                {
                                                                    status = 25;
                                                                    stateMentId = 0;
                                                                    item.STATUS = 25;
                                                                }

                                                            }


                                                        }



                                                    }
                                                }

                                            }
                                            else if (item.AMOUNT < 0)
                                            {
                                                accountType = "Debit";
                                                var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankId && x.TRANSACTIONDATE >= RDfromDateCh && x.TRANSACTIONDATE <= RDtodateCh && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                if (ReconcileItem != null)
                                                {
                                                    status = 30;
                                                    stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                    ReconcileItem.STATUS = 30;
                                                    ReconcileItem.MODIFIEDBY = CurrentUser;
                                                    ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                    ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                    item.STATUS = 30;
                                                }
                                                else
                                                {
                                                    ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO == item.DOCUMENTNO && x.TRANSACTIONDATE >= RDfromDateCh && x.TRANSACTIONDATE <= RDtodateCh && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                    if (ReconcileItem != null)
                                                    {
                                                        status = 35;
                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                        ReconcileItem.STATUS = 35;
                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                        curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                        item.STATUS = 35;
                                                    }
                                                    else
                                                    {

                                                        var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDateCh && x.TRANSACTIONDATE <= RDtodateCh && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                                                        if (ReconcileItemBSList.Count > 0)
                                                        {
                                                            var TotAmount = ReconcileItemBSList.Sum(x => x.DEBITAMOUNT);
                                                            if (item.AMOUNT == (TotAmount * -1))
                                                            {
                                                                item.STATUS = 40;
                                                                foreach (var RecItem in ReconcileItemBSList)
                                                                {
                                                                    status = 40;
                                                                    stateMentId = Convert.ToInt32(RecItem.ID);
                                                                    RecItem.STATUS = 40;
                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    RecItem.EFMATCHDETID = item.ID;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                if (ReconcileItemList.Count > 0)
                                                                {
                                                                    var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                    if (item.AMOUNT == POIAmount)
                                                                    {
                                                                        item.STATUS = 350;
                                                                        foreach (var RecItem in ReconcileItemList)
                                                                        {

                                                                            status = 350;
                                                                            stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                            RecItem.STATUS = 350;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                            if (RecItem.STATEMENTTYPE == "BS")
                                                                            {
                                                                                var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                if (BsItem != null)
                                                                                {
                                                                                    BsItem.STATUS = 350;
                                                                                    BsItem.MODIFIEDBY = CurrentUser;
                                                                                    BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                    BsItem.EFMATCHDETID = item.ID;
                                                                                }
                                                                            }
                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 25;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 25;
                                                                        }

                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                    {
                                                                        status = Convert.ToInt32(item.STATUS);
                                                                        stateMentId = 0;
                                                                    }
                                                                    else
                                                                    {
                                                                        status = 25;
                                                                        stateMentId = 0;
                                                                        item.STATUS = 25;
                                                                    }

                                                                }


                                                            }
                                                        }
                                                        else
                                                        {
                                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                            if (ReconcileItemList.Count > 0)
                                                            {
                                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                if (item.AMOUNT == POIAmount)
                                                                {
                                                                    item.STATUS = 350;
                                                                    foreach (var RecItem in ReconcileItemList)
                                                                    {

                                                                        status = 350;
                                                                        stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                        RecItem.STATUS = 350;
                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                        if (RecItem.STATEMENTTYPE == "BS")
                                                                        {
                                                                            var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                            if (BsItem != null)
                                                                            {
                                                                                BsItem.STATUS = 350;
                                                                                BsItem.MODIFIEDBY = CurrentUser;
                                                                                BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                BsItem.EFMATCHDETID = item.ID;
                                                                            }
                                                                        }
                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                    {
                                                                        status = Convert.ToInt32(item.STATUS);
                                                                        stateMentId = 0;
                                                                    }
                                                                    else
                                                                    {
                                                                        status = 25;
                                                                        stateMentId = 0;
                                                                        item.STATUS = 25;
                                                                    }

                                                                }

                                                            }
                                                            else
                                                            {
                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                {
                                                                    status = Convert.ToInt32(item.STATUS);
                                                                    stateMentId = 0;
                                                                }
                                                                else
                                                                {
                                                                    status = 25;
                                                                    stateMentId = 0;
                                                                    item.STATUS = 25;
                                                                }

                                                            }


                                                        }



                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (item.AMOUNT > 0)
                                            {
                                                accountType = "Credit";
                                            }
                                            else
                                            {
                                                accountType = "Debit";
                                            }
                                            if (item.STATUS == 290 || item.STATUS == 790)
                                            {
                                                status = Convert.ToInt32(item.STATUS);
                                                stateMentId = 0;
                                            }
                                            else
                                            {
                                                status = 25;
                                                stateMentId = 0;
                                                item.STATUS = 25;
                                            }
                                        }
                                        var tBL_RECONCILEGLDETAILExists = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);


                                        //if (status == 150)
                                        //{
                                        //    var tblTransactionBoking = sBRSEntities.TBL_TRANSACTIONBOOKING.Find(stateMentId);
                                        //    if (tblTransactionBoking!= null)
                                        //    {
                                        //        tblTransactionBoking.STATUS = status;
                                        //    }
                                        //}
                                        //else
                                        //{
                                        //    var tblBSUploadDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(stateMentId);
                                        //    if (tblBSUploadDetail != null)
                                        //    {
                                        //        tblBSUploadDetail.STATUS = status;
                                        //    }

                                        //}

                                        if (tBL_RECONCILEGLDETAILExists == null)
                                        {
                                            if (status == 30 || status == 35 || status == 350 || status == 40)
                                            {
                                                tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL { RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID, DOCUMENTNO = item.DOCUMENTNO, VOUCHERNO = item.VOUCHER_NO, AMOUNT = item.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId, MNUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", TRANSACTIONMATCHEDDATE = DateTime.Now, STATUS = status, SITEID = SiteId, TRANSACTIONDATE = item.TRANSACTION_DATE, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, CASHBOOKID = item.ID, ISDELETE = 0 };
                                                sBRSEntities.TBL_RECONCILEGLDETAIL.Add(tBL_RECONCILEGLDETAIL);
                                                sBRSEntities.SaveChanges();
                                                if (status == 35)
                                                {
                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, PREVBANKID = BankId, CURRENTBANKID = curBankId, AMOUNT = item.AMOUNT,STATEMENTID= stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }

                                                //                         UpdateAuditTrails("Reconcile GL Detail Data Saved",
                                                //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAIL.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                                                //CurrentUser, CurrentLocation);

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = item.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                            }
                                            else
                                            {
                                                tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL { RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID, DOCUMENTNO = item.DOCUMENTNO, VOUCHERNO = item.VOUCHER_NO, AMOUNT = item.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId, MNUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", TRANSACTIONMATCHEDDATE = null, STATUS = status, SITEID = SiteId, TRANSACTIONDATE = item.TRANSACTION_DATE, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, CASHBOOKID = item.ID, ISDELETE = 0 };
                                                sBRSEntities.TBL_RECONCILEGLDETAIL.Add(tBL_RECONCILEGLDETAIL);
                                                sBRSEntities.SaveChanges();

                                                //                         UpdateAuditTrails("Reconcile GL Detail Data Saved",
                                                //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAIL.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                                                //CurrentUser, CurrentLocation);

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = item.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                            }

                                            //sBRSEntities.SaveChanges();
                                        }
                                        else
                                        {
                                            if (status == 30 || status == 35 || status == 350 || status == 40)
                                            {
                                                var datachange = string.Empty;

                                                //BankBalance = BankBalance + Convert.ToInt32(item.AMOUNT);
                                                //datachange = datachange + "Field:NAME :Pre-Val:" + tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID + ": New-Val:" + tBL_RECONCILEGLSUMMARY.ID + ";";
                                                tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID;
                                                tBL_RECONCILEGLDETAILExists.DOCUMENTNO = item.DOCUMENTNO;
                                                tBL_RECONCILEGLDETAILExists.VOUCHERNO = item.VOUCHER_NO;
                                                tBL_RECONCILEGLDETAILExists.AMOUNT = Convert.ToDecimal(item.AMOUNT);
                                                tBL_RECONCILEGLDETAILExists.MATCHEDSTATUS = "";
                                                tBL_RECONCILEGLDETAILExists.UNDERREMITANCESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONBANKID = BankId;
                                                tBL_RECONCILEGLDETAILExists.REASONID = null;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONPAYMENTMODE = TarnsPaymentModeId;
                                                tBL_RECONCILEGLDETAILExists.MNUALPUNCHSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.CCOFFLINESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.ACCOUNTTYPE = accountType;
                                                tBL_RECONCILEGLDETAILExists.ISSUEDCHEQUESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.HEADOFFICEDEPOSITSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.NOTE = "";
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                tBL_RECONCILEGLDETAILExists.STATUS = status;
                                                tBL_RECONCILEGLDETAILExists.SITEID = SiteId;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONDATE = item.TRANSACTION_DATE;
                                                tBL_RECONCILEGLDETAILExists.STATEMENTID = stateMentId;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDBY = CurrentUser;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDDATETIME = DateTime.Now;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.ISACTIVE = 1;

                                                if (status == 35)
                                                {
                                                    var tblReconcileBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                    if (tblReconcileBankChangeExist != null)
                                                    {
                                                        tblReconcileBankChangeExist.ISACTIVE = 0;
                                                    }

                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, PREVBANKID = BankId, CURRENTBANKID = curBankId, AMOUNT = item.AMOUNT,STATEMENTID= stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }

                                                var tBL_RECONCILEGLHISTORYExist = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID);
                                                if (tBL_RECONCILEGLHISTORYExist != null)
                                                {
                                                    tBL_RECONCILEGLHISTORYExist.ISACTIVE = 0;
                                                }

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                // sBRSEntities.SaveChanges();

                                                //                        UpdateAuditTrails("Reconcile GL Data Changed",
                                                //"DOCUMENTNO:" + tBL_RECONCILEGLDETAILExists.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAILExists.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);

                                            }
                                            else if (status == 290 || status == 790)
                                            {

                                            }
                                            else
                                            {
                                                //var datachange = string.Empty;

                                                //BankBalance = BankBalance + Convert.ToInt32(item.AMOUNT);
                                                //datachange = datachange + "Field:NAME :Pre-Val:" + tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID + ": New-Val:" + tBL_RECONCILEGLSUMMARY.ID + ";";
                                                tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID;
                                                tBL_RECONCILEGLDETAILExists.DOCUMENTNO = item.DOCUMENTNO;
                                                tBL_RECONCILEGLDETAILExists.VOUCHERNO = item.VOUCHER_NO;
                                                tBL_RECONCILEGLDETAILExists.AMOUNT = Convert.ToDecimal(item.AMOUNT);
                                                tBL_RECONCILEGLDETAILExists.MATCHEDSTATUS = "";
                                                tBL_RECONCILEGLDETAILExists.UNDERREMITANCESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONBANKID = BankId;
                                                tBL_RECONCILEGLDETAILExists.REASONID = null;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONPAYMENTMODE = TarnsPaymentModeId;
                                                tBL_RECONCILEGLDETAILExists.MNUALPUNCHSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.CCOFFLINESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.ACCOUNTTYPE = accountType;
                                                tBL_RECONCILEGLDETAILExists.ISSUEDCHEQUESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.HEADOFFICEDEPOSITSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.NOTE = "";
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = null;
                                                tBL_RECONCILEGLDETAILExists.STATUS = status;
                                                tBL_RECONCILEGLDETAILExists.SITEID = SiteId;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONDATE = item.TRANSACTION_DATE;
                                                tBL_RECONCILEGLDETAILExists.STATEMENTID = stateMentId;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDBY = CurrentUser;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDDATETIME = DateTime.Now;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.ISACTIVE = 1;


                                                var tBL_RECONCILEGLHISTORYExist = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID);
                                                if (tBL_RECONCILEGLHISTORYExist != null)
                                                {
                                                    tBL_RECONCILEGLHISTORYExist.ISACTIVE = 0;
                                                }

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                //sBRSEntities.SaveChanges();

                                                //                        UpdateAuditTrails("Reconcile GL Data Changed",
                                                //"DOCUMENTNO:" + tBL_RECONCILEGLDETAILExists.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAILExists.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);

                                            }

                                        }

                                        //item.STATUS = status;
                                    }

                                    sBRSEntities.SaveChanges();


                                }
                            }
                        }
                        else
                        {

                            TransStatus = "NoDataInIFS";
                            return TransStatus;
                        }
                    }
                }
                sBRSEntities.SaveChanges();
                UpdateTresuryAttend();
                Common.UpdatePIPStatus(0);
                return TransStatus;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "ReconciliationStartupCtrlLogic", "ProcessReconcileCH");
                TransStatus = "Error";
                Common.UpdatePIPStatus(0);
                return TransStatus;
            }
        }

        public string ProcessReconcileCC(int bankId, int rslPeriodId, int PaymentModeId, string GlCode, string ShortCode, string paymentMode, DateTime fromDate, DateTime ReconDate, decimal bankBalance, string note, string CurrentUser, string CurrentLocation)
        {
            string TransStatus = "";
            //  IFSDataAccess iFSDataAccess = new IFSDataAccess();

            try
            {


                DateTime reconDate = Convert.ToDateTime(ReconDate);
                //var PaymentMode = "CREDIT CARD";

                var ReservedList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.RESSTATUS == 1).ToList();
                // var stateMentId = 0;
                var RecSummeryId = 0;
                if (ReservedList.Count > 0)
                {
                    TransStatus = "DataReserved";
                }
                else
                {



                    var CCUploadDetailList = new List<TBL_MSUPLOADDETAIL>();
                    var AcivePaymentModeIdList = sBRSEntities.TBL_PAYMENTMODE.Where(x => x.ISACTIVE == 1).ToList();

                    if (paymentMode == "Credit Card")
                    {
                        var TarnsPaymentModeId = 1;
                        TarnsPaymentModeId = Convert.ToInt32(AcivePaymentModeIdList.FirstOrDefault(x => x.NAME == "Credit Card").ID);
                        var CCReconList = new List<TBL_CASHBOOK_DETAILS>();
                        if (GlCode == "ALL")
                        {
                            CCReconList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENT_TYPE == "CREDIT CARD" && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 630 || x.STATUS == 620 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                        }
                        else
                        {
                            CCReconList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENT_TYPE == "CREDIT CARD" && (x.CASH_BOOK_ID == GlCode || x.CASH_BOOK_ID == ShortCode) && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 630 || x.STATUS == 620 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                        }

                        //  var ifsGLDataList = iFSDataAccess.GetIFSGL_Details(GlCode, PaymentMode, fromDate, reconDate);
                        if (CCReconList.Count > 0)
                        {
                            if (bankId == 0)
                            {
                                CCUploadDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => (x.TRANSACTIONDATE >= fromDate && x.TRANSACTIONDATE <= reconDate) && x.STATUS == 0).ToList();

                            }
                            else
                            {

                                CCUploadDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.BANKMASTERID == bankId && (x.TRANSACTIONDATE >= fromDate && x.TRANSACTIONDATE <= reconDate) && x.STATUS == 0).ToList();
                            }


                            if (CCUploadDetailList.Count == 0)
                            {
                                TransStatus = "NoUploadedData";
                                return TransStatus;
                            }
                            else
                            {
                                var tBL_RECONCILEGLSUMMARY = new TBL_RECONCILEGLSUMMARY();
                                tBL_RECONCILEGLSUMMARY = new TBL_RECONCILEGLSUMMARY { BANKMASTERID = bankId, RSLPERIODID = rslPeriodId, PAYMENTMODEID = PaymentModeId, BANKBALANCE = bankBalance, RECONCILATIONDATE = reconDate, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, STATUS = 1, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                sBRSEntities.TBL_RECONCILEGLSUMMARY.Add(tBL_RECONCILEGLSUMMARY);
                                sBRSEntities.SaveChanges();
                                Common.UpdatePIPStatus(1);
                                RecSummeryId = Convert.ToInt32(tBL_RECONCILEGLSUMMARY.ID);

                                var tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL();
                                var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY();
                                //double BankBalance = 0;
                                foreach (var item in CCReconList)
                                {
                                    var RfromDateCC = item.TRANSACTION_DATE.Value.AddDays(-30);
                                    var RtodateCC = item.TRANSACTION_DATE.Value.AddDays(30);
                                    var RDfromDateCC = item.TRANSACTION_DATE.Value.AddDays(-180);
                                    var RDtodateCC = item.TRANSACTION_DATE.Value.AddDays(180);
                                    var BankId = 0;
                                    var SiteId = 0;
                                    var curBankId = 0;
                                    var status = 0;
                                    var stateMentId = 0;
                                    var BankMaster = sBRSEntities.TBL_BANKMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && (x.GLCODE == item.CASH_BOOK_ID || x.BANKCODE == item.CASH_BOOK_ID));
                                    var SiteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.SITECODE == item.SITE_ID);

                                    if (BankMaster != null && SiteMaster != null)
                                    {
                                        BankId = Convert.ToInt32(BankMaster.ID);
                                        SiteId = Convert.ToInt32(SiteMaster.ID);
                                    }
                                    if (BankId != 0 && SiteId != 0)
                                    {
                                        var reconcileCCItem = new TBL_MSUPLOADDETAIL();
                                        if (!string.IsNullOrEmpty(item.DOCUMENTNO))
                                        {


                                            reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX == item.DOCUMENTNO && x.POSTDATE >= RfromDateCC && x.POSTDATE <= RtodateCC && x.GROSSAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.SITEID == SiteId && x.STATUS == 0);
                                            // var reconcileCCItem = CCUploadDetailList.FirstOrDefault(x => x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == Convert.ToDecimal(item.AMOUNT) && x.AUTHCODE == item.VOUCHER_NO && x.BANKMASTERID == BankId && x.SITEID == SiteId);
                                            if (reconcileCCItem != null)
                                            {
                                                status = 65;
                                                stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                reconcileCCItem.STATUS = 65;
                                                reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                item.STATUS = 65;
                                            }
                                            else
                                            {
                                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX == item.DOCUMENTNO && x.POSTDATE >= RfromDateCC && x.POSTDATE <= RtodateCC && x.GROSSAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.SITEID == SiteId && x.STATUS == 0);
                                                if (reconcileCCItem != null)
                                                {
                                                    status = 70;
                                                    stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                    reconcileCCItem.STATUS = 70;
                                                    reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                    reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                    reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                    item.STATUS = 70;
                                                }
                                                else
                                                {
                                                    reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX == item.DOCUMENTNO && x.POSTDATE >= RfromDateCC && x.POSTDATE <= RtodateCC && x.GROSSAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.STATUS == 0);
                                                    if (reconcileCCItem != null)
                                                    {
                                                        status = 75;
                                                        stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                        reconcileCCItem.STATUS = 75;
                                                        reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                        reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                        reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                        item.STATUS = 75;
                                                    }
                                                    else
                                                    {
                                                        reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDateCC && x.POSTDATE <= RtodateCC && x.CARDSUFFIX == item.DOCUMENTNO && x.AUTHCODE == item.VOUCHER_NO && x.SITEID == SiteId && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                        if (reconcileCCItem != null)
                                                        {
                                                            status = 165;
                                                            stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                            reconcileCCItem.STATUS = 165;
                                                            reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                            reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                            reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                            curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                            item.STATUS = 165;
                                                            // CALL BANK CAHNGE
                                                        }
                                                        else
                                                        {
                                                            reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDateCC && x.POSTDATE <= RtodateCC && x.CARDSUFFIX == item.DOCUMENTNO && x.SITEID == SiteId && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                            if (reconcileCCItem != null)
                                                            {
                                                                status = 170;
                                                                stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                reconcileCCItem.STATUS = 170;
                                                                reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                item.STATUS = 170;
                                                                // CALL BANK CAHNGE
                                                            }
                                                            else
                                                            {
                                                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDateCC && x.POSTDATE <= RtodateCC && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                if (reconcileCCItem != null)
                                                                {
                                                                    status = 175;
                                                                    stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                    reconcileCCItem.STATUS = 175;
                                                                    reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                    reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    item.STATUS = 175;
                                                                    curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                    // CALL BANK CAHNGE
                                                                }
                                                                else
                                                                {

                                                                    var ReconcileItemCCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDateCC && x.POSTDATE <= RtodateCC && x.CARDSUFFIX == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0).ToList();
                                                                    if (ReconcileItemCCList.Count > 0)
                                                                    {
                                                                        var TotAmount = ReconcileItemCCList.Sum(x => x.GROSSAMOUNT);
                                                                        if (item.AMOUNT == TotAmount)
                                                                        {
                                                                            item.STATUS = 80;
                                                                            foreach (var RecItem in ReconcileItemCCList)
                                                                            {

                                                                                status = 80;
                                                                                stateMentId = Convert.ToInt32(RecItem.ID);
                                                                                RecItem.STATUS = 80;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                RecItem.EFMATCHDETID = item.ID;
                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "CC" && x.STATUS == 100).ToList();

                                                                            if (ReconcileItemList.Count > 0)
                                                                            {
                                                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                if (item.AMOUNT == POIAmount)
                                                                                {
                                                                                    item.STATUS = 360;
                                                                                    foreach (var RecItem in ReconcileItemList)
                                                                                    {

                                                                                        status = 360;
                                                                                        stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                        RecItem.STATUS = 360;
                                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;


                                                                                        if (RecItem.STATEMENTTYPE == "CC")
                                                                                        {
                                                                                            var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                            if (CCItem != null)
                                                                                            {
                                                                                                CCItem.STATUS = 360;
                                                                                                CCItem.MODIFIEDBY = CurrentUser;
                                                                                                CCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                CCItem.EFMATCHDETID = item.ID;
                                                                                            }
                                                                                        }
                                                                                    }

                                                                                }
                                                                                else
                                                                                {
                                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                                    {
                                                                                        status = Convert.ToInt32(item.STATUS);
                                                                                        stateMentId = 0;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        status = 60;
                                                                                        stateMentId = 0;
                                                                                        item.STATUS = 60;
                                                                                    }

                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 60;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 60;
                                                                                }

                                                                            }


                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "CC" && x.STATUS == 100).ToList();


                                                                        if (ReconcileItemList.Count > 0)
                                                                        {
                                                                            var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                            if (item.AMOUNT == POIAmount)
                                                                            {
                                                                                item.STATUS = 360;
                                                                                foreach (var RecItem in ReconcileItemList)
                                                                                {

                                                                                    status = 360;
                                                                                    stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                    RecItem.STATUS = 360;
                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;


                                                                                    if (RecItem.STATEMENTTYPE == "CC")
                                                                                    {
                                                                                        var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                        if (CCItem != null)
                                                                                        {
                                                                                            CCItem.STATUS = 360;
                                                                                            CCItem.MODIFIEDBY = CurrentUser;
                                                                                            CCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                            CCItem.EFMATCHDETID = item.ID;
                                                                                        }
                                                                                    }
                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 60;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 60;
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 60;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 60;
                                                                            }

                                                                        }


                                                                    }



                                                                }

                                                            }

                                                        }

                                                    }
                                                }
                                            }

                                        }
                                        else
                                        {
                                            if (item.STATUS == 290 || item.STATUS == 790)
                                            {
                                                status = Convert.ToInt32(item.STATUS);
                                                stateMentId = 0;
                                            }
                                            else
                                            {
                                                status = 60;
                                                stateMentId = 0;
                                                item.STATUS = 60;
                                            }
                                        }
                                        var tBL_RECONCILEGLDETAILExists = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);
                                        var accountType = "";

                                        //var tblCCUploadDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(stateMentId);
                                        //if (tblCCUploadDetail != null)
                                        //{
                                        //    tblCCUploadDetail.STATUS = status;
                                        //    tblCCUploadDetail.MODIFIEDBY = CurrentUser;
                                        //    tblCCUploadDetail.MODIFIEDLOCATION = CurrentLocation;
                                        //    tblCCUploadDetail.MODIFIEDDATETIME = DateTime.Now;
                                        //}
                                        if (tBL_RECONCILEGLDETAILExists == null)
                                        {
                                            if (item.AMOUNT > 0)
                                            {
                                                accountType = "Credit";

                                            }
                                            else
                                            {
                                                accountType = "Debit";
                                            }

                                            if (status == 165 || status == 170 || status == 175 || status == 65 || status == 70 || status == 75 || status == 360 || status == 80)
                                            {
                                                tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL { RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID, DOCUMENTNO = item.DOCUMENTNO, VOUCHERNO = item.VOUCHER_NO, AMOUNT = item.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId, MNUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", TRANSACTIONMATCHEDDATE = DateTime.Now, STATUS = status, SITEID = SiteId, TRANSACTIONDATE = item.TRANSACTION_DATE, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, CASHBOOKID = item.ID, ISDELETE = 0 };
                                                sBRSEntities.TBL_RECONCILEGLDETAIL.Add(tBL_RECONCILEGLDETAIL);
                                                sBRSEntities.SaveChanges();
                                                if (status == 165 || status == 170 || status == 175)
                                                {
                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, PREVBANKID = BankId, CURRENTBANKID = reconcileCCItem.BANKMASTERID, AMOUNT = item.AMOUNT, STATEMENTID= stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }

                                                //                       AuditTrail.UpdateAuditTrails("Reconcile GL Detail Data Saved",
                                                //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAIL.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                                                //CurrentUser, CurrentLocation);

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                // sBRSEntities.SaveChanges();
                                            }
                                            else
                                            {
                                                tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL { RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID, DOCUMENTNO = item.DOCUMENTNO, VOUCHERNO = item.VOUCHER_NO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId, MNUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", TRANSACTIONMATCHEDDATE = null, STATUS = status, SITEID = SiteId, TRANSACTIONDATE = item.TRANSACTION_DATE, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, CASHBOOKID = item.ID, ISDELETE = 0 };
                                                sBRSEntities.TBL_RECONCILEGLDETAIL.Add(tBL_RECONCILEGLDETAIL);
                                                sBRSEntities.SaveChanges();

                                                //                       AuditTrail.UpdateAuditTrails("Reconcile GL Detail Data Saved",
                                                //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAIL.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                                                //CurrentUser, CurrentLocation);

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                            }

                                        }
                                        else
                                        {
                                            // var datachange = string.Empty;
                                            if (item.AMOUNT > 0)
                                            {
                                                accountType = "Credit";

                                            }
                                            else
                                            {
                                                accountType = "Debit";
                                            }
                                            if (status == 165 || status == 170 || status == 175 || status == 65 || status == 70 || status == 75 || status == 360 || status == 80)
                                            {
                                                //datachange = datachange + "Field:NAME :Pre-Val:" + tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID + ": New-Val:" + tBL_RECONCILEGLSUMMARY.ID + ";";
                                                tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID;
                                                tBL_RECONCILEGLDETAILExists.DOCUMENTNO = item.DOCUMENTNO;
                                                tBL_RECONCILEGLDETAILExists.VOUCHERNO = item.VOUCHER_NO;
                                                tBL_RECONCILEGLDETAILExists.AMOUNT = Convert.ToDecimal(item.AMOUNT);
                                                tBL_RECONCILEGLDETAILExists.MATCHEDSTATUS = "";
                                                tBL_RECONCILEGLDETAILExists.UNDERREMITANCESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONBANKID = BankId;
                                                tBL_RECONCILEGLDETAILExists.REASONID = null;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONPAYMENTMODE = TarnsPaymentModeId;
                                                tBL_RECONCILEGLDETAILExists.MNUALPUNCHSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.CCOFFLINESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.ACCOUNTTYPE = accountType;
                                                tBL_RECONCILEGLDETAILExists.ISSUEDCHEQUESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.HEADOFFICEDEPOSITSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.NOTE = "";
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                //datachange = datachange + "Field:NAME :Pre-Val:" + tBL_RECONCILEGLDETAILExists.STATUS + ": New-Val:" + status + ";";
                                                tBL_RECONCILEGLDETAILExists.STATUS = status;
                                                tBL_RECONCILEGLDETAILExists.SITEID = SiteId;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONDATE = item.TRANSACTION_DATE;
                                                tBL_RECONCILEGLDETAILExists.STATEMENTID = stateMentId;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDBY = CurrentUser;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDDATETIME = DateTime.Now;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.ISACTIVE = 1;

                                                if (status == 165 || status == 170 || status == 175)
                                                {
                                                    var tblReconcileBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                    if (tblReconcileBankChangeExist != null)
                                                    {
                                                        tblReconcileBankChangeExist.ISACTIVE = 0;
                                                    }

                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, PREVBANKID = BankId, CURRENTBANKID = reconcileCCItem.BANKMASTERID, AMOUNT = item.AMOUNT,STATEMENTID= stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }

                                                var tBL_RECONCILEGLHISTORYExist = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID);
                                                if (tBL_RECONCILEGLHISTORYExist != null)
                                                {
                                                    tBL_RECONCILEGLHISTORYExist.ISACTIVE = 0;
                                                }

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                // sBRSEntities.SaveChanges();

                                                //                      AuditTrail.UpdateAuditTrails("Reconcile GL Data Changed",
                                                //"DOCUMENTNO:" + tBL_RECONCILEGLDETAILExists.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAILExists.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);

                                            }
                                            else if (status == 290 || status == 790)
                                            {

                                            }
                                            else
                                            {
                                                //datachange = datachange + "Field:NAME :Pre-Val:" + tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID + ": New-Val:" + tBL_RECONCILEGLSUMMARY.ID + ";";
                                                tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID;
                                                tBL_RECONCILEGLDETAILExists.DOCUMENTNO = item.DOCUMENTNO;
                                                tBL_RECONCILEGLDETAILExists.VOUCHERNO = item.VOUCHER_NO;
                                                tBL_RECONCILEGLDETAILExists.AMOUNT = Convert.ToDecimal(item.AMOUNT);
                                                tBL_RECONCILEGLDETAILExists.MATCHEDSTATUS = "";
                                                tBL_RECONCILEGLDETAILExists.UNDERREMITANCESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONBANKID = BankId;
                                                tBL_RECONCILEGLDETAILExists.REASONID = null;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONPAYMENTMODE = TarnsPaymentModeId;
                                                tBL_RECONCILEGLDETAILExists.MNUALPUNCHSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.CCOFFLINESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.ACCOUNTTYPE = accountType;
                                                tBL_RECONCILEGLDETAILExists.ISSUEDCHEQUESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.HEADOFFICEDEPOSITSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.NOTE = "";
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = null;
                                                //datachange = datachange + "Field:NAME :Pre-Val:" + tBL_RECONCILEGLDETAILExists.STATUS + ": New-Val:" + status + ";";
                                                tBL_RECONCILEGLDETAILExists.STATUS = status;
                                                tBL_RECONCILEGLDETAILExists.SITEID = SiteId;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONDATE = item.TRANSACTION_DATE;
                                                tBL_RECONCILEGLDETAILExists.STATEMENTID = stateMentId;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDBY = CurrentUser;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDDATETIME = DateTime.Now;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.ISACTIVE = 1;

                                               

                                                var tBL_RECONCILEGLHISTORYExist = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID);
                                                if (tBL_RECONCILEGLHISTORYExist != null)
                                                {
                                                    tBL_RECONCILEGLHISTORYExist.ISACTIVE = 0;
                                                }

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                // sBRSEntities.SaveChanges();

                                                //                      AuditTrail.UpdateAuditTrails("Reconcile GL Data Changed",
                                                //"DOCUMENTNO:" + tBL_RECONCILEGLDETAILExists.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAILExists.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);

                                            }

                                        }

                                        //  item.STATUS = status;
                                    }

                                    sBRSEntities.SaveChanges();

                                }

                            }

                        }
                        else
                        {
                            TransStatus = "NoDataInIFS";
                            return TransStatus;
                        }
                    }

                }
                sBRSEntities.SaveChanges();

                // transaction.Commit();
                UpdateTresuryAttend();
                Common.UpdatePIPStatus(0);
                return TransStatus;



            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "ReconciliationStartupCtrlLogic", "ProcessReconcileCC");
                TransStatus = "Error";
                Common.UpdatePIPStatus(0);
                return TransStatus;
            }
        }

        public string ProcessReconcileWU(int bankId, int rslPeriodId, int PaymentModeId, string GlCode, string ShortCode, string paymentMode, DateTime fromDate, DateTime ReconDate, decimal bankBalance, string note, string CurrentUser, string CurrentLocation)
        {
            string TransStatus = "";
            //  IFSDataAccess iFSDataAccess = new IFSDataAccess();

            try
            {


                DateTime reconDate = Convert.ToDateTime(ReconDate);


                //var PaymentMode = "WU";

                var ReservedList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.RESSTATUS == 1).ToList();
                // var stateMentId = 0;
                var RecSummeryId = 0;
                if (ReservedList.Count > 0)
                {
                    TransStatus = "DataReserved";
                }
                else
                {

                    //var BankId = 0;
                    //var SiteId = 0;
                    var BSUploadDetailList = new List<TBL_BSUPLOADDETAIL>();


                    var AcivePaymentModeIdList = sBRSEntities.TBL_PAYMENTMODE.Where(x => x.ISACTIVE == 1).ToList();

                    if (paymentMode == "Western Union")
                    {
                        var TarnsPaymentModeId = 4;
                        TarnsPaymentModeId = Convert.ToInt32(AcivePaymentModeIdList.FirstOrDefault(x => x.NAME == "Western Union").ID);

                        var WUReconList = new List<TBL_CASHBOOK_DETAILS>();
                        if (GlCode == "ALL")
                        {
                            WUReconList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENT_TYPE == "WU" && (x.STATUS == 0 || x.STATUS == 45 || x.STATUS == 310 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 630 || x.STATUS == 615 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                        }
                        else
                        {
                            WUReconList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENT_TYPE == "WU" && (x.CASH_BOOK_ID == GlCode || x.CASH_BOOK_ID == ShortCode) && (x.STATUS == 0 || x.STATUS == 45 || x.STATUS == 310 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 630 || x.STATUS == 615 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                        }

                        // var ifsGLDataList = iFSDataAccess.GetIFSGL_Details(GlCode, PaymentMode, fromDate, reconDate);
                        if (WUReconList.Count > 0)
                        {
                            if (bankId == 0)
                            {
                                BSUploadDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => (x.TRANSACTIONDATE >= fromDate && x.TRANSACTIONDATE <= reconDate) && x.STATUS == 0).ToList();
                            }
                            else
                            {
                                BSUploadDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.BANKMASTERID == bankId && (x.TRANSACTIONDATE >= fromDate && x.TRANSACTIONDATE <= reconDate) && x.STATUS == 0).ToList();
                            }

                            if (BSUploadDetailList.Count == 0)
                            {
                                TransStatus = "NoUploadedData";
                                return TransStatus;
                            }
                            else
                            {
                                var tBL_RECONCILEGLSUMMARY = new TBL_RECONCILEGLSUMMARY();
                                tBL_RECONCILEGLSUMMARY = new TBL_RECONCILEGLSUMMARY { BANKMASTERID = bankId, RSLPERIODID = rslPeriodId, PAYMENTMODEID = PaymentModeId, BANKBALANCE = bankBalance, RECONCILATIONDATE = reconDate, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, STATUS = 1, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, NOTE = note };
                                sBRSEntities.TBL_RECONCILEGLSUMMARY.Add(tBL_RECONCILEGLSUMMARY);
                                sBRSEntities.SaveChanges();
                                Common.UpdatePIPStatus(1);

                                RecSummeryId = Convert.ToInt32(tBL_RECONCILEGLSUMMARY.ID);

                                var tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL();
                                var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY();

                                // double BankBalance = 0;
                                foreach (var item in WUReconList)
                                {
                                    var RfromDateWu = item.TRANSACTION_DATE.Value.AddDays(-30);
                                    var RtodateWu = item.TRANSACTION_DATE.Value.AddDays(30);
                                    var RDfromDateWu = item.TRANSACTION_DATE.Value.AddDays(-180);
                                    var RDtodateWu = item.TRANSACTION_DATE.Value.AddDays(180);

                                    var BankId = 0;
                                    var SiteId = 0;
                                    var status = 0;
                                    var curBankId = 0;
                                    var stateMentId = 0;
                                    var BankMaster = sBRSEntities.TBL_BANKMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && (x.GLCODE == item.CASH_BOOK_ID || x.BANKCODE == item.CASH_BOOK_ID));
                                    var SiteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.SITECODE == item.SITE_ID);

                                    if (BankMaster != null && SiteMaster != null)
                                    {
                                        BankId = Convert.ToInt32(BankMaster.ID);
                                        SiteId = Convert.ToInt32(SiteMaster.ID);
                                    }
                                    if (BankId != 0 && SiteId != 0)
                                    {
                                        var accountType = "";
                                        var SITEID = SiteId.ToString();
                                        if (!string.IsNullOrEmpty(item.DOCUMENTNO))
                                        {
                                            if (item.AMOUNT > 0)
                                            {
                                                accountType = "Credit";

                                                var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDateWu && x.TRANSACTIONDATE <= RtodateWu && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                if (ReconcileItem != null)
                                                {
                                                    status = 50;
                                                    stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                    ReconcileItem.STATUS = 50;
                                                    ReconcileItem.MODIFIEDBY = CurrentUser;
                                                    ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                    ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                    item.STATUS = 50;
                                                }
                                                else
                                                {
                                                    ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDateWu && x.TRANSACTIONDATE <= RtodateWu && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                    if (ReconcileItem != null)
                                                    {
                                                        status = 85;
                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                        ReconcileItem.STATUS = 85;
                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                        curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                        item.STATUS = 85;
                                                    }
                                                    else
                                                    {
                                                        var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0  && x.TRANSACTIONDATE >= RfromDateWu && x.TRANSACTIONDATE <= RtodateWu && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                                                        if (ReconcileItemBSList.Count > 0)
                                                        {
                                                            var TotAmount = ReconcileItemBSList.Sum(x => x.CREDITAMOUNT);
                                                            if (item.AMOUNT == TotAmount)
                                                            {
                                                                item.STATUS = 55;
                                                                foreach (var RecItem in ReconcileItemBSList)
                                                                {

                                                                    status = 55;
                                                                    stateMentId = Convert.ToInt32(RecItem.ID);
                                                                    RecItem.STATUS = 55;
                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    RecItem.EFMATCHDETID = item.ID;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                if (ReconcileItemList.Count > 0)
                                                                {
                                                                    var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                    if (item.AMOUNT == POIAmount)
                                                                    {
                                                                        item.STATUS = 355;
                                                                        foreach (var RecItem in ReconcileItemList)
                                                                        {

                                                                            status = 355;
                                                                            stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                            RecItem.STATUS = 355;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                            if (RecItem.STATEMENTTYPE == "BS")
                                                                            {
                                                                                var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                if (BsItem != null)
                                                                                {
                                                                                    BsItem.STATUS = 355;
                                                                                    BsItem.MODIFIEDBY = CurrentUser;
                                                                                    BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                    BsItem.EFMATCHDETID = item.ID;
                                                                                }
                                                                            }
                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 45;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 45;
                                                                        }

                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                    {
                                                                        status = Convert.ToInt32(item.STATUS);
                                                                        stateMentId = 0;
                                                                    }
                                                                    else
                                                                    {
                                                                        status = 45;
                                                                        stateMentId = 0;
                                                                        item.STATUS = 45;
                                                                    }

                                                                }


                                                            }
                                                        }
                                                        else
                                                        {
                                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                            if (ReconcileItemList.Count > 0)
                                                            {
                                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                if (item.AMOUNT == POIAmount)
                                                                {
                                                                    item.STATUS = 355;
                                                                    foreach (var RecItem in ReconcileItemList)
                                                                    {

                                                                        status = 355;
                                                                        stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                        RecItem.STATUS = 355;
                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                        if (RecItem.STATEMENTTYPE == "BS")
                                                                        {
                                                                            var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                            if (BsItem != null)
                                                                            {
                                                                                BsItem.STATUS = 355;
                                                                                BsItem.MODIFIEDBY = CurrentUser;
                                                                                BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                BsItem.EFMATCHDETID = item.ID;
                                                                            }
                                                                        }


                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                    {
                                                                        status = Convert.ToInt32(item.STATUS);
                                                                        stateMentId = 0;
                                                                    }
                                                                    else
                                                                    {
                                                                        status = 45;
                                                                        stateMentId = 0;
                                                                        item.STATUS = 45;
                                                                    }

                                                                }

                                                            }
                                                            else
                                                            {
                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                {
                                                                    status = Convert.ToInt32(item.STATUS);
                                                                    stateMentId = 0;
                                                                }
                                                                else
                                                                {
                                                                    status = 45;
                                                                    stateMentId = 0;
                                                                    item.STATUS = 45;
                                                                }

                                                            }


                                                        }
                                                    }

                                                }

                                            }
                                            else if (item.AMOUNT < 0)
                                            {
                                                accountType = "Debit";

                                                var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDateWu && x.TRANSACTIONDATE <= RDtodateWu && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                if (ReconcileItem != null)
                                                {
                                                    status = 50;
                                                    stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                    ReconcileItem.STATUS = 50;
                                                    ReconcileItem.MODIFIEDBY = CurrentUser;
                                                    ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                    ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                    item.STATUS = 50;
                                                }
                                                else
                                                {
                                                    ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDateWu && x.TRANSACTIONDATE <= RDtodateWu && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                    if (ReconcileItem != null)
                                                    {
                                                        status = 85;
                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                        ReconcileItem.STATUS = 85;
                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                        curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                        item.STATUS = 85;
                                                    }
                                                    else
                                                    {
                                                        var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDateWu && x.TRANSACTIONDATE <= RDtodateWu && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                                                        if (ReconcileItemBSList.Count > 0)
                                                        {
                                                            var TotAmount = ReconcileItemBSList.Sum(x => x.DEBITAMOUNT);
                                                            if (item.AMOUNT == (TotAmount * -1))
                                                            {
                                                                item.STATUS = 55;
                                                                foreach (var RecItem in ReconcileItemBSList)
                                                                {

                                                                    status = 55;
                                                                    stateMentId = Convert.ToInt32(RecItem.ID);
                                                                    RecItem.STATUS = 55;
                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    RecItem.EFMATCHDETID = item.ID;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                if (ReconcileItemList.Count > 0)
                                                                {
                                                                    var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                    if (item.AMOUNT == POIAmount)
                                                                    {
                                                                        item.STATUS = 355;
                                                                        foreach (var RecItem in ReconcileItemList)
                                                                        {

                                                                            status = 355;
                                                                            stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                            RecItem.STATUS = 355;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                            if (RecItem.STATEMENTTYPE == "BS")
                                                                            {
                                                                                var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                if (BsItem != null)
                                                                                {
                                                                                    BsItem.STATUS = 355;
                                                                                    BsItem.MODIFIEDBY = CurrentUser;
                                                                                    BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                    BsItem.EFMATCHDETID = item.ID;
                                                                                }
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 45;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 45;
                                                                        }

                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                    {
                                                                        status = Convert.ToInt32(item.STATUS);
                                                                        stateMentId = 0;
                                                                    }
                                                                    else
                                                                    {
                                                                        status = 45;
                                                                        stateMentId = 0;
                                                                        item.STATUS = 45;
                                                                    }

                                                                }


                                                            }
                                                        }
                                                        else
                                                        {
                                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                            if (ReconcileItemList.Count > 0)
                                                            {
                                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                if (item.AMOUNT == POIAmount)
                                                                {
                                                                    item.STATUS = 355;
                                                                    foreach (var RecItem in ReconcileItemList)
                                                                    {

                                                                        status = 355;
                                                                        stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                        RecItem.STATUS = 355;
                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                        if (RecItem.STATEMENTTYPE == "BS")
                                                                        {
                                                                            var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                            if (BsItem != null)
                                                                            {
                                                                                BsItem.STATUS = 355;
                                                                                BsItem.MODIFIEDBY = CurrentUser;
                                                                                BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                BsItem.EFMATCHDETID = item.ID;
                                                                            }
                                                                        }
                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                    {
                                                                        status = Convert.ToInt32(item.STATUS);
                                                                        stateMentId = 0;
                                                                    }
                                                                    else
                                                                    {
                                                                        status = 45;
                                                                        stateMentId = 0;
                                                                        item.STATUS = 45;
                                                                    }

                                                                }

                                                            }
                                                            else
                                                            {
                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                {
                                                                    status = Convert.ToInt32(item.STATUS);
                                                                    stateMentId = 0;
                                                                }
                                                                else
                                                                {
                                                                    status = 45;
                                                                    stateMentId = 0;
                                                                    item.STATUS = 45;
                                                                }

                                                            }


                                                        }
                                                    }
                                                }

                                            }
                                        }
                                        else
                                        {
                                            if (item.AMOUNT > 0)
                                            {
                                                accountType = "Credit";
                                            }
                                            else
                                            {
                                                accountType = "Debit";
                                            }

                                            if (item.STATUS == 290 || item.STATUS == 790)
                                            {
                                                status = Convert.ToInt32(item.STATUS);
                                                stateMentId = 0;
                                            }
                                            else
                                            {
                                                status = 45;
                                                stateMentId = 0;
                                                item.STATUS = 45;
                                            }
                                        }

                                        var tBL_RECONCILEGLDETAILExists = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);

                                        //var tblBSUploadDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(stateMentId);
                                        //if (tblBSUploadDetail != null)
                                        //{
                                        //    tblBSUploadDetail.STATUS = status;
                                        //    tblBSUploadDetail.MODIFIEDDATETIME = DateTime.Now;
                                        //    tblBSUploadDetail.MODIFIEDLOCATION = CurrentLocation;
                                        //    tblBSUploadDetail.MODIFIEDBY = CurrentUser;
                                        //}

                                        if (tBL_RECONCILEGLDETAILExists == null)
                                        {
                                            if (status == 50 || status == 355 || status == 55 || status == 85)
                                            {

                                                tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL { RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID, DOCUMENTNO = item.DOCUMENTNO, VOUCHERNO = item.VOUCHER_NO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId, MNUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", TRANSACTIONMATCHEDDATE = DateTime.Now, STATUS = status, SITEID = SiteId, TRANSACTIONDATE = item.TRANSACTION_DATE, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, CASHBOOKID = item.ID, ISDELETE = 0 };
                                                sBRSEntities.TBL_RECONCILEGLDETAIL.Add(tBL_RECONCILEGLDETAIL);
                                                sBRSEntities.SaveChanges();

                                                if (status == 85)
                                                {
                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, PREVBANKID = BankId, CURRENTBANKID = curBankId, AMOUNT = item.AMOUNT,STATEMENTID=stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }

                                                //                          UpdateAuditTrails("Reconcile GL Detail Data Saved",
                                                //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAIL.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                                                //CurrentUser, CurrentLocation);

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                            }
                                            else
                                            {
                                                tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL { RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID, DOCUMENTNO = item.DOCUMENTNO, VOUCHERNO = item.VOUCHER_NO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId, MNUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", TRANSACTIONMATCHEDDATE = null, STATUS = status, SITEID = SiteId, TRANSACTIONDATE = item.TRANSACTION_DATE, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, CASHBOOKID = item.ID, ISDELETE = 0 };
                                                sBRSEntities.TBL_RECONCILEGLDETAIL.Add(tBL_RECONCILEGLDETAIL);
                                                sBRSEntities.SaveChanges();

                                                //                          UpdateAuditTrails("Reconcile GL Detail Data Saved",
                                                //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAIL.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                                                //CurrentUser, CurrentLocation);

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                            }

                                            // sBRSEntities.SaveChanges();
                                        }
                                        else
                                        {
                                            if (status == 50 || status == 355 || status == 55 || status == 85)
                                            {
                                                //var datachange = string.Empty;
                                                //BankBalance = BankBalance + Convert.ToDouble(item.AMOUNT);
                                                tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID;
                                                tBL_RECONCILEGLDETAILExists.DOCUMENTNO = item.DOCUMENTNO;
                                                tBL_RECONCILEGLDETAILExists.VOUCHERNO = item.VOUCHER_NO;
                                                tBL_RECONCILEGLDETAILExists.AMOUNT = Convert.ToDecimal(item.AMOUNT);
                                                tBL_RECONCILEGLDETAILExists.MATCHEDSTATUS = "";
                                                tBL_RECONCILEGLDETAILExists.UNDERREMITANCESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONBANKID = BankId;
                                                tBL_RECONCILEGLDETAILExists.REASONID = null;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONPAYMENTMODE = TarnsPaymentModeId;
                                                tBL_RECONCILEGLDETAILExists.MNUALPUNCHSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.CCOFFLINESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.ACCOUNTTYPE = accountType;
                                                tBL_RECONCILEGLDETAILExists.ISSUEDCHEQUESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.HEADOFFICEDEPOSITSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.NOTE = "";
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                tBL_RECONCILEGLDETAILExists.STATUS = status;
                                                tBL_RECONCILEGLDETAILExists.SITEID = SiteId;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONDATE = item.TRANSACTION_DATE;
                                                tBL_RECONCILEGLDETAILExists.CREATEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = null;
                                                tBL_RECONCILEGLDETAILExists.STATEMENTID = stateMentId;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDBY = CurrentUser;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDDATETIME = DateTime.Now;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.ISACTIVE = 1;

                                                if (status == 85)
                                                {
                                                    var tblReconcileBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                    if (tblReconcileBankChangeExist != null)
                                                    {
                                                        tblReconcileBankChangeExist.ISACTIVE = 0;
                                                    }

                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, PREVBANKID = BankId, CURRENTBANKID = curBankId, AMOUNT = item.AMOUNT,STATEMENTID=stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }


                                                var tBL_RECONCILEGLHISTORYExist = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID);
                                                if (tBL_RECONCILEGLHISTORYExist != null)
                                                {
                                                    tBL_RECONCILEGLHISTORYExist.ISACTIVE = 0;
                                                }

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                // sBRSEntities.SaveChanges();

                                                //                         UpdateAuditTrails("Reconcile GL Data Changed",
                                                //"DOCUMENTNO:" + tBL_RECONCILEGLDETAILExists.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAILExists.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);

                                            }
                                            else if (status == 290 || status == 790)
                                            {

                                            }
                                            else
                                            {
                                                //var datachange = string.Empty;
                                                //BankBalance = BankBalance + Convert.ToDouble(item.AMOUNT);
                                                tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID;
                                                tBL_RECONCILEGLDETAILExists.DOCUMENTNO = item.DOCUMENTNO;
                                                tBL_RECONCILEGLDETAILExists.VOUCHERNO = item.VOUCHER_NO;
                                                tBL_RECONCILEGLDETAILExists.AMOUNT = Convert.ToDecimal(item.AMOUNT);
                                                tBL_RECONCILEGLDETAILExists.MATCHEDSTATUS = "";
                                                tBL_RECONCILEGLDETAILExists.UNDERREMITANCESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONBANKID = BankId;
                                                tBL_RECONCILEGLDETAILExists.REASONID = null;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONPAYMENTMODE = TarnsPaymentModeId;
                                                tBL_RECONCILEGLDETAILExists.MNUALPUNCHSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.CCOFFLINESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.ACCOUNTTYPE = accountType;
                                                tBL_RECONCILEGLDETAILExists.ISSUEDCHEQUESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.HEADOFFICEDEPOSITSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.NOTE = "";
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = null;
                                                tBL_RECONCILEGLDETAILExists.STATUS = status;
                                                tBL_RECONCILEGLDETAILExists.SITEID = SiteId;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONDATE = item.TRANSACTION_DATE;
                                                tBL_RECONCILEGLDETAILExists.CREATEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = null;
                                                tBL_RECONCILEGLDETAILExists.STATEMENTID = stateMentId;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDBY = CurrentUser;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDDATETIME = DateTime.Now;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.ISACTIVE = 1;

                                                var tBL_RECONCILEGLHISTORYExist = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID);
                                                if (tBL_RECONCILEGLHISTORYExist != null)
                                                {
                                                    tBL_RECONCILEGLHISTORYExist.ISACTIVE = 0;
                                                }

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                // sBRSEntities.SaveChanges();

                                                //                         UpdateAuditTrails("Reconcile GL Data Changed",
                                                //"DOCUMENTNO:" + tBL_RECONCILEGLDETAILExists.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAILExists.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);

                                            }

                                        }

                                        // item.STATUS = status;
                                    }

                                    sBRSEntities.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            TransStatus = "NoDataInIFS";
                            return TransStatus;
                        }
                    }
                }
                sBRSEntities.SaveChanges();

                // transaction.Commit();
                UpdateTresuryAttend();
                Common.UpdatePIPStatus(0);
                return TransStatus;


            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "ReconciliationStartupCtrlLogic", "ProcessReconcileWU");
                TransStatus = "Error";
                Common.UpdatePIPStatus(0);
                return TransStatus;
            }
        }


        public string ProcessReconcileStartUPALL(int bankId, int rslPeriodId, int PaymentModeId, string GlCode, string ShortCode, string paymentMode, DateTime fromDate, DateTime ReconDate, decimal bankBalance, string note, string CurrentUser, string CurrentLocation)
        {
            string TransStatus = "";
            //  IFSDataAccess iFSDataAccess = new IFSDataAccess();

            try
            {

                DateTime reconDate = Convert.ToDateTime(ReconDate);
                var PaymentMode = "";
                // var TarnsPaymentModeId = 0;
                if (paymentMode == "ALL")
                {
                    PaymentMode = "ALL";

                }
                else if (paymentMode == "Bank Slip")
                {
                    PaymentMode = "BS";
                }
                else if (paymentMode == "Credit Card")
                {
                    PaymentMode = "CREDIT CARD";
                }
                else if (paymentMode == "Cheque")
                {
                    PaymentMode = "CHECK";
                }
                else if (paymentMode == "Western Union")
                {
                    PaymentMode = "WU";
                }
                var ReservedList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.RESSTATUS == 1).ToList();
                // var stateMentId = 0;
                var RecSummeryId = 0;
                if (ReservedList.Count > 0)
                {
                    TransStatus = "DataReserved";
                }
                else
                {

                    //var BankId = 0;
                    //var SiteId = 0;
                    var BSUploadDetailList = new List<TBL_BSUPLOADDETAIL>();
                    var CCUploadDetailList = new List<TBL_MSUPLOADDETAIL>();
                    var MSUploadDetailList = new List<TBL_CCSUPLOADDETAIL>();

                    var AcivePaymentModeIdList = sBRSEntities.TBL_PAYMENTMODE.Where(x => x.ISACTIVE == 1).ToList();

                    if (PaymentMode == "ALL")
                    {
                        var AllModeBankReconList = new List<TBL_CASHBOOK_DETAILS>();
                        if (GlCode == "ALL")
                        {
                            AllModeBankReconList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.DOCUMENT_TYPE == "CREDIT CARD" || x.DOCUMENT_TYPE == "CHECK" || x.DOCUMENT_TYPE == "BS" || x.DOCUMENT_TYPE == "WU") && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                        }
                        else
                        {
                            AllModeBankReconList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.DOCUMENT_TYPE == "CREDIT CARD" || x.DOCUMENT_TYPE == "CHECK" || x.DOCUMENT_TYPE == "BS" || x.DOCUMENT_TYPE == "WU") && (x.CASH_BOOK_ID == GlCode || x.CASH_BOOK_ID == ShortCode) && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                        }

                        // var ifsGLDataList = iFSDataAccess.GetIFSGL_Details(GlCode, PaymentMode, fromDate, reconDate);
                        if (AllModeBankReconList.Count > 0)
                        {
                            if (bankId == 0)
                            {
                                BSUploadDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= fromDate && x.TRANSACTIONDATE <= reconDate && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 320 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 795 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525)).ToList();

                                CCUploadDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE >= fromDate && x.POSTDATE <= reconDate) && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 795 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                            }
                            else
                            {
                                BSUploadDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == bankId && (x.TRANSACTIONDATE >= fromDate && x.TRANSACTIONDATE <= reconDate) && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 320 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 795 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525)).ToList();

                                CCUploadDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == bankId && (x.TRANSACTIONDATE >= fromDate && x.TRANSACTIONDATE <= reconDate) && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 795 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                            }


                            if (BSUploadDetailList.Count == 0 && CCUploadDetailList.Count == 0)
                            {
                                TransStatus = "NoUploadedData";
                                return TransStatus;
                            }
                            else
                            {
                                var tBL_RECONCILEGLSUMMARY = new TBL_RECONCILEGLSUMMARY();
                                tBL_RECONCILEGLSUMMARY = new TBL_RECONCILEGLSUMMARY { BANKMASTERID = bankId, RSLPERIODID = rslPeriodId, PAYMENTMODEID = PaymentModeId, BANKBALANCE = bankBalance, RECONCILATIONDATE = reconDate, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, STATUS = 1, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, NOTE = note };
                                sBRSEntities.TBL_RECONCILEGLSUMMARY.Add(tBL_RECONCILEGLSUMMARY);
                                sBRSEntities.SaveChanges();
                                Common.UpdatePIPStatus(1);
                                RecSummeryId = Convert.ToInt32(tBL_RECONCILEGLSUMMARY.ID);

                                var tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL();
                                var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY();
                                // double BankBalance = 0;
                              
                                foreach (var item in AllModeBankReconList)
                                {
                                      
                                        var RfromDate = item.TRANSACTION_DATE.Value.AddDays(-30);
                                        var Rtodate = item.TRANSACTION_DATE.Value.AddDays(30);
                                        var RDfromDate = item.TRANSACTION_DATE.Value.AddDays(-180);
                                        var RDtodate = item.TRANSACTION_DATE.Value.AddDays(180);
                                    var TarnsPaymentModeId = 0;
                                        var stateMentId = 0;
                                        var BankId = 0;
                                        var curBankId = 0;
                                        var SiteId = 0;
                                        var status = 0;
                                        var BankMaster = sBRSEntities.TBL_BANKMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && (x.GLCODE == item.CASH_BOOK_ID || x.BANKCODE == item.CASH_BOOK_ID));
                                        var SiteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.SITECODE == item.SITE_ID);


                                        if (BankMaster != null && SiteMaster != null)
                                        {
                                            BankId = Convert.ToInt32(BankMaster.ID);
                                            SiteId = Convert.ToInt32(SiteMaster.ID);
                                            var accountType = "";
                                            var SITEID = SiteId.ToString();
                                            if (!string.IsNullOrEmpty(item.DOCUMENTNO))
                                            {


                                                if (item.AMOUNT > 0)
                                                {
                                                    accountType = "Credit";
                                                    if (item.DOCUMENT_TYPE == "BS")
                                                    {
                                                        TarnsPaymentModeId = 3;
                                                        //prev was BSUploadDetailList

                                                        var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.BANKMASTERID == BankId && x.SITE_ID == SITEID && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 10;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 10;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            item.STATUS = 10;
                                                        }
                                                        else
                                                        {
                                                            ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.BANKMASTERID == BankId && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                            if (ReconcileItem != null)
                                                            {
                                                                status = 15;
                                                                stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                ReconcileItem.STATUS = 15;
                                                                ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                item.STATUS = 15;

                                                            }
                                                            else
                                                            {
                                                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.SITE_ID == SITEID && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                                if (ReconcileItem != null)
                                                                {
                                                                    status = 410;
                                                                    stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                    ReconcileItem.STATUS = 410;
                                                                    ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                    ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                    item.STATUS = 410;
                                                                }
                                                                else
                                                                {
                                                                    ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                                    if (ReconcileItem != null)
                                                                    {
                                                                        status = 415;
                                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                        ReconcileItem.STATUS = 415;
                                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                        item.STATUS = 415;
                                                                    }
                                                                    else
                                                                    {

                                                                        var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();

                                                                        if (ReconcileItemBSList.Count > 0)
                                                                        {
                                                                            var TotAmount = ReconcileItemBSList.Sum(x => x.CREDITAMOUNT);
                                                                            if (item.AMOUNT == TotAmount)
                                                                            {
                                                                                item.STATUS = 20;
                                                                                foreach (var RecItem in ReconcileItemBSList)
                                                                                {

                                                                                    status = 20;
                                                                                    stateMentId = Convert.ToInt32(RecItem.ID);
                                                                                    RecItem.STATUS = 20;
                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                    RecItem.EFMATCHDETID = item.ID;
                                                                                }
                                                                            }
                                                                            else
                                                                            {
                                                                                var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.STATEMENTTYPE == "BS" && x.BANKID == BankId && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                                if (ReconcileItemList.Count > 0)
                                                                                {
                                                                                    var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                    if (item.AMOUNT == POIAmount)
                                                                                    {
                                                                                        item.STATUS = 150;
                                                                                        foreach (var RecItem in ReconcileItemList)
                                                                                        {

                                                                                            status = 150;
                                                                                            stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                            RecItem.STATUS = 150;
                                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                            if (RecItem.STATEMENTTYPE == "BS")
                                                                                            {
                                                                                                var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                                if (BsItem != null)
                                                                                                {
                                                                                                    BsItem.STATUS = 150;
                                                                                                    BsItem.MODIFIEDBY = CurrentUser;
                                                                                                    BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                    BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                    BsItem.EFMATCHDETID = item.ID;
                                                                                                }
                                                                                            }

                                                                                        }

                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                                        {
                                                                                            status = Convert.ToInt32(item.STATUS);
                                                                                            stateMentId = 0;
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            status = 5;
                                                                                            stateMentId = 0;
                                                                                            item.STATUS = 5;
                                                                                        }

                                                                                    }

                                                                                }
                                                                                else
                                                                                {
                                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                                    {
                                                                                        status = Convert.ToInt32(item.STATUS);
                                                                                        stateMentId = 0;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        status = 5;
                                                                                        stateMentId = 0;
                                                                                        item.STATUS = 5;
                                                                                    }

                                                                                }


                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.STATEMENTTYPE == "BS" && x.BANKID == BankId && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                            if (ReconcileItemList.Count > 0)
                                                                            {
                                                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                if (item.AMOUNT == POIAmount)
                                                                                {
                                                                                    item.STATUS = 150;

                                                                                    foreach (var RecItem in ReconcileItemList)
                                                                                    {

                                                                                        status = 150;
                                                                                        stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                        RecItem.STATUS = 150;
                                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                        if (RecItem.STATEMENTTYPE == "BS")
                                                                                        {
                                                                                            var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                            if (BsItem != null)
                                                                                            {
                                                                                                BsItem.STATUS = 150;
                                                                                                BsItem.MODIFIEDBY = CurrentUser;
                                                                                                BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                BsItem.EFMATCHDETID = item.ID;
                                                                                            }
                                                                                        }
                                                                                    }

                                                                                }
                                                                                else
                                                                                {
                                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                                    {
                                                                                        status = Convert.ToInt32(item.STATUS);
                                                                                        stateMentId = 0;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        status = 5;
                                                                                        stateMentId = 0;
                                                                                        item.STATUS = 5;
                                                                                    }

                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 5;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 5;
                                                                                }

                                                                            }


                                                                        }
                                                                    }
                                                                }

                                                            }
                                                        }


                                                    }
                                                    else if ((item.DOCUMENT_TYPE == "CHECK"))
                                                    {
                                                        TarnsPaymentModeId = 2;
                                                        var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.BANKMASTERID == BankId && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 30;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 30;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            item.STATUS = 30;
                                                        }
                                                        else
                                                        {
                                                            ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                            if (ReconcileItem != null)
                                                            {
                                                                status = 35;
                                                                stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                ReconcileItem.STATUS = 35;
                                                                ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                item.STATUS = 35;
                                                            }
                                                            else
                                                            {

                                                                var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                                                                if (ReconcileItemBSList.Count > 0)
                                                                {
                                                                    var TotAmount = ReconcileItemBSList.Sum(x => x.CREDITAMOUNT);
                                                                    if (item.AMOUNT == TotAmount)
                                                                    {
                                                                        foreach (var RecItem in ReconcileItemBSList)
                                                                        {

                                                                            status = 40;
                                                                            stateMentId = Convert.ToInt32(RecItem.ID);
                                                                            RecItem.STATUS = 40;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                            item.STATUS = 40;
                                                                            RecItem.EFMATCHDETID = item.ID;
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();

                                                                        if (ReconcileItemList.Count > 0)
                                                                        {
                                                                            var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                            if (item.AMOUNT == POIAmount)
                                                                            {
                                                                                item.STATUS = 350;
                                                                                foreach (var RecItem in ReconcileItemList)
                                                                                {

                                                                                    status = 350;
                                                                                    stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                    RecItem.STATUS = 350;
                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                    if (RecItem.STATEMENTTYPE == "BS")
                                                                                    {
                                                                                        var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                        if (BsItem != null)
                                                                                        {
                                                                                            BsItem.STATUS = 350;
                                                                                            BsItem.MODIFIEDBY = CurrentUser;
                                                                                            BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                            BsItem.EFMATCHDETID = item.ID;
                                                                                        }
                                                                                    }

                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 25;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 25;
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 25;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 25;
                                                                            }

                                                                        }


                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                    if (ReconcileItemList.Count > 0)
                                                                    {
                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                        if (item.AMOUNT == POIAmount)
                                                                        {
                                                                            item.STATUS = 350;
                                                                            foreach (var RecItem in ReconcileItemList)
                                                                            {

                                                                                status = 350;
                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                RecItem.STATUS = 350;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                                {
                                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                    if (BsItem != null)
                                                                                    {
                                                                                        BsItem.STATUS = 350;
                                                                                        BsItem.MODIFIEDBY = CurrentUser;
                                                                                        BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                        BsItem.EFMATCHDETID = item.ID;
                                                                                    }
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 25;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 25;
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 25;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 25;
                                                                        }

                                                                    }


                                                                }



                                                            }
                                                        }

                                                    }
                                                    else if ((item.DOCUMENT_TYPE == "WU"))
                                                    {
                                                    TarnsPaymentModeId = 4;
                                                        var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 50;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 50;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            item.STATUS = 50;

                                                        }
                                                        else
                                                        {
                                                            ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                            if (ReconcileItem != null)
                                                            {
                                                                status = 85;
                                                                stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                ReconcileItem.STATUS = 85;
                                                                ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                item.STATUS = 85;
                                                            }
                                                            else
                                                            {
                                                                var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                                                                if (ReconcileItemBSList.Count > 0)
                                                                {
                                                                    var TotAmount = ReconcileItemBSList.Sum(x => x.CREDITAMOUNT);
                                                                    if (item.AMOUNT == TotAmount)
                                                                    {
                                                                        item.STATUS = 55;
                                                                        foreach (var RecItem in ReconcileItemBSList)
                                                                        {

                                                                            status = 55;
                                                                            stateMentId = Convert.ToInt32(RecItem.ID);
                                                                            RecItem.STATUS = 55;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                            RecItem.EFMATCHDETID = item.ID;
                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                        if (ReconcileItemList.Count > 0)
                                                                        {
                                                                            var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                            if (item.AMOUNT == POIAmount)
                                                                            {
                                                                                item.STATUS = 355;
                                                                                foreach (var RecItem in ReconcileItemList)
                                                                                {

                                                                                    status = 355;
                                                                                    stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                    RecItem.STATUS = 355;
                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                    if (RecItem.STATEMENTTYPE == "BS")
                                                                                    {
                                                                                        var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                        if (BsItem != null)
                                                                                        {
                                                                                            BsItem.STATUS = 355;
                                                                                            BsItem.MODIFIEDBY = CurrentUser;
                                                                                            BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                            BsItem.EFMATCHDETID = item.ID;
                                                                                        }
                                                                                    }

                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 45;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 45;
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 45;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 45;
                                                                            }

                                                                        }


                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();

                                                                    if (ReconcileItemList.Count > 0)
                                                                    {
                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                        if (item.AMOUNT == POIAmount)
                                                                        {
                                                                            item.STATUS = 355;
                                                                            foreach (var RecItem in ReconcileItemList)
                                                                            {

                                                                                status = 355;
                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                RecItem.STATUS = 355;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                                {
                                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                    if (BsItem != null)
                                                                                    {
                                                                                        BsItem.STATUS = 355;
                                                                                        BsItem.MODIFIEDBY = CurrentUser;
                                                                                        BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                        BsItem.EFMATCHDETID = item.ID;
                                                                                    }
                                                                                }


                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 45;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 45;
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 45;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 45;
                                                                        }

                                                                    }


                                                                }
                                                            }
                                                        }


                                                    }
                                                    else if ((item.DOCUMENT_TYPE == "CREDIT CARD"))
                                                    {
                                                    TarnsPaymentModeId = 1;
                                                        var reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.AUTHCODE == item.VOUCHER_NO && x.BANKMASTERID == BankId && x.SITEID == SiteId && x.STATUS == 0);
                                                        if (reconcileCCItem != null)
                                                        {
                                                            status = 65;
                                                            stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                            reconcileCCItem.STATUS = 65;
                                                            reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                            reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                            reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                            item.STATUS = 65;
                                                        }
                                                        else
                                                        {
                                                            reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.SITEID == SiteId && x.STATUS == 0);
                                                            if (reconcileCCItem != null)
                                                            {
                                                                status = 70;
                                                                stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                reconcileCCItem.STATUS = 70;
                                                                reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                item.STATUS = 70;
                                                            }
                                                            else
                                                            {
                                                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.STATUS == 0);
                                                                if (reconcileCCItem != null)
                                                                {
                                                                    status = 75;
                                                                    stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                    reconcileCCItem.STATUS = 75;
                                                                    reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                    reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    item.STATUS = 75;
                                                                }
                                                                else
                                                                {
                                                                    reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.AUTHCODE == item.VOUCHER_NO && x.SITEID == SiteId && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                    if (reconcileCCItem != null)
                                                                    {
                                                                        status = 165;
                                                                        stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                        reconcileCCItem.STATUS = 165;
                                                                        reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                        reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                        item.STATUS = 165;
                                                                        // CALL BANK CAHNGE
                                                                    }
                                                                    else
                                                                    {
                                                                        reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.SITEID == SiteId && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                        if (reconcileCCItem != null)
                                                                        {
                                                                            status = 170;
                                                                            stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                            reconcileCCItem.STATUS = 170;
                                                                            reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                            reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                            curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                            item.STATUS = 170;
                                                                            // CALL BANK CAHNGE
                                                                        }
                                                                        else
                                                                        {
                                                                            reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                            if (reconcileCCItem != null)
                                                                            {
                                                                                status = 175;
                                                                                stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                                reconcileCCItem.STATUS = 175;
                                                                                reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                                reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                                item.STATUS = 175;
                                                                                // CALL BANK CAHNGE
                                                                            }
                                                                            else
                                                                            {

                                                                                var ReconcileItemCCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0).ToList();
                                                                                if (ReconcileItemCCList.Count > 0)
                                                                                {
                                                                                    var TotAmount = ReconcileItemCCList.Sum(x => x.GROSSAMOUNT);
                                                                                    if (item.AMOUNT == TotAmount)
                                                                                    {
                                                                                        item.STATUS = 80;
                                                                                        foreach (var RecItem in ReconcileItemCCList)
                                                                                        {

                                                                                            status = 80;
                                                                                            stateMentId = Convert.ToInt32(RecItem.ID);
                                                                                            RecItem.STATUS = 80;
                                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                            RecItem.EFMATCHDETID = item.ID;
                                                                                        }
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "CC" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();

                                                                                        if (ReconcileItemList.Count > 0)
                                                                                        {
                                                                                            var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                            if (item.AMOUNT == POIAmount)
                                                                                            {
                                                                                                item.STATUS = 360;
                                                                                                foreach (var RecItem in ReconcileItemList)
                                                                                                {
                                                                                                    status = 360;
                                                                                                    stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                                    RecItem.STATUS = 360;
                                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                                    if (RecItem.STATEMENTTYPE == "CC")
                                                                                                    {
                                                                                                        var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                                        if (CCItem != null)
                                                                                                        {
                                                                                                            CCItem.STATUS = 360;
                                                                                                            CCItem.MODIFIEDBY = CurrentUser;
                                                                                                            CCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                            CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                            CCItem.EFMATCHDETID = item.ID;
                                                                                                        }
                                                                                                    }
                                                                                                }

                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                                {
                                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                                    stateMentId = 0;
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    status = 60;
                                                                                                    stateMentId = 0;
                                                                                                    item.STATUS = 60;
                                                                                                }

                                                                                            }

                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                                            {
                                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                                stateMentId = 0;
                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                status = 60;
                                                                                                stateMentId = 0;
                                                                                                item.STATUS = 60;
                                                                                            }

                                                                                        }


                                                                                    }
                                                                                }
                                                                                else
                                                                                {
                                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "CC" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                                    if (ReconcileItemList.Count > 0)
                                                                                    {
                                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                        if (item.AMOUNT == POIAmount)
                                                                                        {
                                                                                            item.STATUS = 360;

                                                                                            foreach (var RecItem in ReconcileItemList)
                                                                                            {

                                                                                                status = 360;
                                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                                RecItem.STATUS = 360;
                                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                                if (RecItem.STATEMENTTYPE == "CC")
                                                                                                {
                                                                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                                    if (CCItem != null)
                                                                                                    {
                                                                                                        CCItem.STATUS = 360;
                                                                                                        CCItem.MODIFIEDBY = CurrentUser;
                                                                                                        CCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                        CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                        CCItem.EFMATCHDETID = item.ID;
                                                                                                    }
                                                                                                }
                                                                                            }

                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                                            {
                                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                                stateMentId = 0;
                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                status = 60;
                                                                                                stateMentId = 0;
                                                                                                item.STATUS = 60;
                                                                                            }

                                                                                        }

                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                                        {
                                                                                            status = Convert.ToInt32(item.STATUS);
                                                                                            stateMentId = 0;
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            status = 60;
                                                                                            stateMentId = 0;
                                                                                            item.STATUS = 60;
                                                                                        }

                                                                                    }


                                                                                }



                                                                            }

                                                                        }

                                                                    }

                                                                }

                                                            }
                                                        }
                                                    }

                                                }

                                                else if (item.AMOUNT<0)
                                                {
                                                    accountType = "Debit";
                                                    if (item.DOCUMENT_TYPE == "BS")
                                                    {
                                                    TarnsPaymentModeId = 3;

                                                        var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.BANKMASTERID == BankId && x.SITE_ID == SITEID && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 10;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 10;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            item.STATUS = 10;
                                                        }
                                                        else
                                                        {
                                                            ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.BANKMASTERID == BankId && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                            if (ReconcileItem != null)
                                                            {
                                                                status = 15;
                                                                stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                ReconcileItem.STATUS = 15;
                                                                ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                item.STATUS = 15;
                                                            }
                                                            else
                                                            {
                                                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.SITE_ID == SITEID && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                                if (ReconcileItem != null)
                                                                {
                                                                    status = 410;
                                                                    stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                    ReconcileItem.STATUS = 410;
                                                                    ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                    ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                    item.STATUS = 410;
                                                                }
                                                                else
                                                                {
                                                                    ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                                    if (ReconcileItem != null)
                                                                    {
                                                                        status = 415;
                                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                        ReconcileItem.STATUS = 415;
                                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                        item.STATUS = 415;
                                                                    }
                                                                    else
                                                                    {

                                                                        var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();

                                                                        if (ReconcileItemBSList.Count > 0)
                                                                        {
                                                                            var TotAmount = ReconcileItemBSList.Sum(x => x.DEBITAMOUNT);
                                                                            if (item.AMOUNT == (TotAmount * -1))
                                                                            {
                                                                                item.STATUS = 20;
                                                                                foreach (var RecItem in ReconcileItemBSList)
                                                                                {

                                                                                    status = 20;
                                                                                    stateMentId = Convert.ToInt32(RecItem.ID);
                                                                                    RecItem.STATUS = 20;
                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                    RecItem.EFMATCHDETID = item.ID;
                                                                                }
                                                                            }
                                                                            else
                                                                            {
                                                                                var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                                if (ReconcileItemList.Count > 0)
                                                                                {
                                                                                    var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                    if (item.AMOUNT == (POIAmount * -1))
                                                                                    {
                                                                                        item.STATUS = 150;
                                                                                        foreach (var RecItem in ReconcileItemList)
                                                                                        {

                                                                                            status = 150;
                                                                                            stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                            RecItem.STATUS = 150;
                                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                            if (RecItem.STATEMENTTYPE == "BS")
                                                                                            {
                                                                                                var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                                if (BsItem != null)
                                                                                                {
                                                                                                    BsItem.STATUS = 150;
                                                                                                    BsItem.MODIFIEDBY = CurrentUser;
                                                                                                    BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                    BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                    BsItem.EFMATCHDETID = item.ID;
                                                                                                }
                                                                                            }

                                                                                        }

                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                                        {
                                                                                            status = Convert.ToInt32(item.STATUS);
                                                                                            stateMentId = 0;
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            status = 5;
                                                                                            stateMentId = 0;
                                                                                            item.STATUS = 5;
                                                                                        }

                                                                                    }

                                                                                }
                                                                                else
                                                                                {
                                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                                    {
                                                                                        status = Convert.ToInt32(item.STATUS);
                                                                                        stateMentId = 0;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        status = 5;
                                                                                        stateMentId = 0;
                                                                                        item.STATUS = 5;
                                                                                    }

                                                                                }


                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                            if (ReconcileItemList.Count > 0)
                                                                            {
                                                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                if (item.AMOUNT == (POIAmount * -1))
                                                                                {

                                                                                    foreach (var RecItem in ReconcileItemList)
                                                                                    {

                                                                                        status = 150;
                                                                                        stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                        RecItem.STATUS = 150;
                                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                        item.STATUS = 150;


                                                                                        if (RecItem.STATEMENTTYPE == "BS")
                                                                                        {
                                                                                            var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                            if (BsItem != null)
                                                                                            {
                                                                                                BsItem.STATUS = 150;
                                                                                                BsItem.MODIFIEDBY = CurrentUser;
                                                                                                BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                BsItem.EFMATCHDETID = item.ID;
                                                                                            }
                                                                                        }
                                                                                    }

                                                                                }
                                                                                else
                                                                                {
                                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                                    {
                                                                                        status = Convert.ToInt32(item.STATUS);
                                                                                        stateMentId = 0;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        status = 5;
                                                                                        stateMentId = 0;
                                                                                        item.STATUS = 5;
                                                                                    }

                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 5;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 5;
                                                                                }

                                                                            }


                                                                        }
                                                                    }

                                                                }

                                                            }
                                                        }
                                                    }
                                                    else if ((item.DOCUMENT_TYPE == "CHECK"))
                                                    {
                                                    TarnsPaymentModeId = 2;
                                                        var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.BANKMASTERID == BankId && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 30;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 30;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            item.STATUS = 30;
                                                        }
                                                        else
                                                        {
                                                            ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                            if (ReconcileItem != null)
                                                            {
                                                                status = 35;
                                                                stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                ReconcileItem.STATUS = 35;
                                                                ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                item.STATUS = 35;
                                                            }
                                                            else
                                                            {

                                                                var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                                                                if (ReconcileItemBSList.Count > 0)
                                                                {
                                                                    var TotAmount = ReconcileItemBSList.Sum(x => x.DEBITAMOUNT);
                                                                    if (item.AMOUNT == (TotAmount * -1))
                                                                    {
                                                                        item.STATUS = 40;
                                                                        foreach (var RecItem in ReconcileItemBSList)
                                                                        {

                                                                            status = 40;
                                                                            stateMentId = Convert.ToInt32(RecItem.ID);
                                                                            RecItem.STATUS = 40;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                            RecItem.EFMATCHDETID = item.ID;
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                        if (ReconcileItemList.Count > 0)
                                                                        {
                                                                            var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                            if (item.AMOUNT == (POIAmount * -1))
                                                                            {
                                                                                item.STATUS = 350;
                                                                                foreach (var RecItem in ReconcileItemList)
                                                                                {

                                                                                    status = 350;
                                                                                    stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                    RecItem.STATUS = 350;
                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                    if (RecItem.STATEMENTTYPE == "BS")
                                                                                    {
                                                                                        var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                        if (BsItem != null)
                                                                                        {
                                                                                            BsItem.STATUS = 350;
                                                                                            BsItem.MODIFIEDBY = CurrentUser;
                                                                                            BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                            BsItem.EFMATCHDETID = item.ID;
                                                                                        }
                                                                                    }

                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 25;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 25;
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 25;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 25;
                                                                            }

                                                                        }


                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                    if (ReconcileItemList.Count > 0)
                                                                    {
                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                        if (item.AMOUNT == (POIAmount * -1))
                                                                        {
                                                                            item.STATUS = 350;
                                                                            foreach (var RecItem in ReconcileItemList)
                                                                            {

                                                                                status = 350;
                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                RecItem.STATUS = 350;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                                {
                                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                    if (BsItem != null)
                                                                                    {
                                                                                        BsItem.STATUS = 350;
                                                                                        BsItem.MODIFIEDBY = CurrentUser;
                                                                                        BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                        BsItem.EFMATCHDETID = item.ID;
                                                                                    }
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 25;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 25;
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 25;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 25;
                                                                        }

                                                                    }


                                                                }



                                                            }
                                                        }

                                                    }
                                                    else if ((item.DOCUMENT_TYPE == "WU"))
                                                    {
                                                    TarnsPaymentModeId = 4;
                                                        var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.BANKMASTERID == BankId && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 50;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 50;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            item.STATUS = 50;
                                                        }
                                                        else
                                                        {
                                                            ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                            if (ReconcileItem != null)
                                                            {
                                                                status = 85;
                                                                stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                ReconcileItem.STATUS = 85;
                                                                ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                item.STATUS = 85;
                                                            }
                                                            else
                                                            {
                                                                var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                                                                if (ReconcileItemBSList.Count > 0)
                                                                {
                                                                    var TotAmount = ReconcileItemBSList.Sum(x => x.DEBITAMOUNT);
                                                                    if (item.AMOUNT == (TotAmount * -1))
                                                                    {
                                                                        item.STATUS = 55;
                                                                        foreach (var RecItem in ReconcileItemBSList)
                                                                        {

                                                                            status = 55;
                                                                            stateMentId = Convert.ToInt32(RecItem.ID);
                                                                            RecItem.STATUS = 55;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                            RecItem.EFMATCHDETID = item.ID;
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                        if (ReconcileItemList.Count > 0)
                                                                        {
                                                                            var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                            if (item.AMOUNT == (POIAmount * -1))
                                                                            {
                                                                                item.STATUS = 355;
                                                                                foreach (var RecItem in ReconcileItemList)
                                                                                {

                                                                                    status = 355;
                                                                                    stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                    RecItem.STATUS = 355;
                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                    if (RecItem.STATEMENTTYPE == "BS")
                                                                                    {
                                                                                        var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                        if (BsItem != null)
                                                                                        {
                                                                                            BsItem.STATUS = 355;
                                                                                            BsItem.MODIFIEDBY = CurrentUser;
                                                                                            BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                            BsItem.EFMATCHDETID = item.ID;
                                                                                        }
                                                                                    }

                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 45;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 45;
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 45;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 45;
                                                                            }

                                                                        }


                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                    if (ReconcileItemList.Count > 0)
                                                                    {
                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                        if (item.AMOUNT == (POIAmount * -1))
                                                                        {
                                                                            item.STATUS = 355;
                                                                            foreach (var RecItem in ReconcileItemList)
                                                                            {

                                                                                status = 355;
                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                RecItem.STATUS = 355;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                                {
                                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                    if (BsItem != null)
                                                                                    {
                                                                                        BsItem.STATUS = 355;
                                                                                        BsItem.MODIFIEDBY = CurrentUser;
                                                                                        BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                        BsItem.EFMATCHDETID = item.ID;
                                                                                    }
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 45;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 45;
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 45;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 45;
                                                                        }

                                                                    }


                                                                }
                                                            }

                                                        }

                                                    }
                                                    else if ((item.DOCUMENT_TYPE == "CREDIT CARD"))
                                                    {
                                                    TarnsPaymentModeId = 1;
                                                        var reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.AUTHCODE == item.VOUCHER_NO && x.BANKMASTERID == BankId && x.SITEID == SiteId && x.STATUS == 0);
                                                        if (reconcileCCItem != null)
                                                        {
                                                            status = 65;
                                                            stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                            reconcileCCItem.STATUS = 65;
                                                            reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                            reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                            reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                            item.STATUS = 65;
                                                        }
                                                        else
                                                        {
                                                            reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.SITEID == SiteId && x.STATUS == 0);
                                                            if (reconcileCCItem != null)
                                                            {
                                                                status = 70;
                                                                stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                reconcileCCItem.STATUS = 70;
                                                                reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                item.STATUS = 70;
                                                            }
                                                            else
                                                            {
                                                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.STATUS == 0);
                                                                if (reconcileCCItem != null)
                                                                {
                                                                    status = 75;
                                                                    stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                    reconcileCCItem.STATUS = 75;
                                                                    reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                    reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    item.STATUS = 75;
                                                                }
                                                                else
                                                                {
                                                                    reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.AUTHCODE == item.VOUCHER_NO && x.SITEID == SiteId && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                    if (reconcileCCItem != null)
                                                                    {
                                                                        status = 165;
                                                                        stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                        reconcileCCItem.STATUS = 165;
                                                                        reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                        reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                        item.STATUS = 165;
                                                                        // CALL BANK CAHNGE

                                                                    }
                                                                    else
                                                                    {
                                                                        reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.SITEID == SiteId && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                        if (reconcileCCItem != null)
                                                                        {
                                                                            status = 170;
                                                                            stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                            reconcileCCItem.STATUS = 170;
                                                                            reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                            reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                            curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                            item.STATUS = 170;
                                                                            // CALL BANK CAHNGE
                                                                        }
                                                                        else
                                                                        {
                                                                            reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                            if (reconcileCCItem != null)
                                                                            {
                                                                                status = 175;
                                                                                stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                                reconcileCCItem.STATUS = 175;
                                                                                reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                                reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                                item.STATUS = 175;
                                                                                // CALL BANK CAHNGE
                                                                            }
                                                                            else
                                                                            {

                                                                                var ReconcileItemCCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0).ToList();
                                                                                if (ReconcileItemCCList.Count > 0)
                                                                                {
                                                                                    var TotAmount = ReconcileItemCCList.Sum(x => x.GROSSAMOUNT);
                                                                                    if (item.AMOUNT == TotAmount)
                                                                                    {
                                                                                        item.STATUS = 80;
                                                                                        foreach (var RecItem in ReconcileItemCCList)
                                                                                        {

                                                                                            status = 80;
                                                                                            stateMentId = Convert.ToInt32(RecItem.ID);
                                                                                            RecItem.STATUS = 80;
                                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                            RecItem.EFMATCHDETID = item.ID;
                                                                                        }
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "CC" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();

                                                                                        if (ReconcileItemList.Count > 0)
                                                                                        {
                                                                                            var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                            if (item.AMOUNT == POIAmount)
                                                                                            {
                                                                                                item.STATUS = 360;
                                                                                                foreach (var RecItem in ReconcileItemList)
                                                                                                {

                                                                                                    status = 360;
                                                                                                    stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                                    RecItem.STATUS = 360;
                                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                    if (RecItem.STATEMENTTYPE == "CC")
                                                                                                    {
                                                                                                        var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                                        if (CCItem != null)
                                                                                                        {
                                                                                                            CCItem.STATUS = 360;
                                                                                                            CCItem.MODIFIEDBY = CurrentUser;
                                                                                                            CCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                            CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                            CCItem.EFMATCHDETID = item.ID;
                                                                                                        }
                                                                                                    }

                                                                                                }

                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                                {
                                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                                    stateMentId = 0;
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    status = 60;
                                                                                                    stateMentId = 0;
                                                                                                    item.STATUS = 60;
                                                                                                }

                                                                                            }

                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                                            {
                                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                                stateMentId = 0;
                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                status = 60;
                                                                                                stateMentId = 0;
                                                                                                item.STATUS = 60;
                                                                                            }

                                                                                        }


                                                                                    }
                                                                                }
                                                                                else
                                                                                {
                                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "CC" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                                    if (ReconcileItemList.Count > 0)
                                                                                    {
                                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                        if (item.AMOUNT == POIAmount)
                                                                                        {
                                                                                            item.STATUS = 360;
                                                                                            foreach (var RecItem in ReconcileItemList)
                                                                                            {

                                                                                                status = 360;
                                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                                RecItem.STATUS = 360;
                                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                                if (RecItem.STATEMENTTYPE == "CC")
                                                                                                {
                                                                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                                    if (CCItem != null)
                                                                                                    {
                                                                                                        CCItem.STATUS = 360;
                                                                                                        CCItem.MODIFIEDBY = CurrentUser;
                                                                                                        CCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                        CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                        CCItem.EFMATCHDETID = item.ID;
                                                                                                    }
                                                                                                }
                                                                                            }

                                                                                        }
                                                                                        else
                                                                                        {

                                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                                            {
                                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                                stateMentId = 0;
                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                status = 60;
                                                                                                stateMentId = 0;
                                                                                                item.STATUS = 60;
                                                                                            }

                                                                                        }

                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                                        {
                                                                                            status = Convert.ToInt32(item.STATUS);
                                                                                            stateMentId = 0;
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            status = 60;
                                                                                            stateMentId = 0;
                                                                                            item.STATUS = 60;
                                                                                        }

                                                                                    }


                                                                                }



                                                                            }

                                                                        }

                                                                    }

                                                                }
                                                            }
                                                        }

                                                    }
                                                }
                                            }
                                            else
                                            {
                                                if (item.AMOUNT > 0)
                                                {
                                                    accountType = "Credit";
                                                }
                                                else
                                                {
                                                    accountType = "Debit";
                                                }
                                                if (item.DOCUMENT_TYPE == "BS")
                                                {
                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                    {
                                                        status = Convert.ToInt32(item.STATUS);
                                                        stateMentId = 0;
                                                    }
                                                    else
                                                    {
                                                        status = 5;
                                                        stateMentId = 0;
                                                        item.STATUS = 5;
                                                    }
                                                }
                                                else if (item.DOCUMENT_TYPE == "CHECK")
                                                {
                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                    {
                                                        status = Convert.ToInt32(item.STATUS);
                                                        stateMentId = 0;
                                                    }
                                                    else
                                                    {
                                                        status = 25;
                                                        stateMentId = 0;
                                                        item.STATUS = 25;
                                                    }
                                                }
                                                else if (item.DOCUMENT_TYPE == "CREDIT CARD")
                                                {
                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                    {
                                                        status = Convert.ToInt32(item.STATUS);
                                                        stateMentId = 0;
                                                    }
                                                    else
                                                    {
                                                        status = 60;
                                                        stateMentId = 0;
                                                        item.STATUS = 60;
                                                    }
                                                }
                                                else if (item.DOCUMENT_TYPE == "WU")
                                                {
                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                    {
                                                        status = Convert.ToInt32(item.STATUS);
                                                        stateMentId = 0;
                                                    }
                                                    else
                                                    {
                                                        status = 45;
                                                        stateMentId = 0;
                                                        item.STATUS = 45;
                                                    }
                                                }
                                            }
                                            var tBL_RECONCILEGLDETAILExists = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);
                                            //if (tBL_RECONCILEGLDETAILExists != null)
                                            //{

                                            //}
                                            //if (status == 60 || status == 65 || status == 70 || status == 75)
                                            //{
                                            //    var tblCCUploadDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(stateMentId);
                                            //    if (tblCCUploadDetail != null)
                                            //    {
                                            //        tblCCUploadDetail.STATUS = status;
                                            //        tblCCUploadDetail.MODIFIEDBY = CurrentUser;
                                            //        tblCCUploadDetail.MODIFIEDLOCATION = CurrentLocation;
                                            //        tblCCUploadDetail.MODIFIEDDATETIME = DateTime.Now;
                                            //    }

                                            //}
                                            //else if(status == 150)
                                            //{
                                            //    var tblTransactionBooking = sBRSEntities.TBL_TRANSACTIONBOOKING.Find(stateMentId);
                                            //    if (tblTransactionBooking != null)
                                            //    {
                                            //        tblTransactionBooking.STATUS = status;
                                            //        tblTransactionBooking.MODIFIEDBY = CurrentUser;
                                            //        tblTransactionBooking.MODIFIEDLOCATION = CurrentLocation;
                                            //        tblTransactionBooking.MODIFIEDDATETIME = DateTime.Now;
                                            //    }
                                            //}
                                            //else
                                            //{
                                            //    var tblBSUploadDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(stateMentId);
                                            //    if (tblBSUploadDetail != null)
                                            //    {
                                            //        tblBSUploadDetail.STATUS = status;
                                            //        tblBSUploadDetail.MODIFIEDBY = CurrentUser;
                                            //        tblBSUploadDetail.MODIFIEDLOCATION = CurrentLocation;
                                            //        tblBSUploadDetail.MODIFIEDDATETIME = DateTime.Now;
                                            //    }
                                            //}

                                            if (tBL_RECONCILEGLDETAILExists == null)
                                            {
                                                if (status == 10 || status == 15 || status == 30 || status == 35 || status == 50 || status == 65 || status == 70 || status == 75 || status == 165 || status == 170 || status == 175 || status == 150 || status == 350 || status == 355 || status == 360 || status == 410 || status == 415 || status == 20 || status == 40 || status == 55 || status == 80 || status == 85)
                                                {
                                                    //  BankBalance = BankBalance + Convert.ToDouble(item.AMOUNT);
                                                    tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL { RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID, DOCUMENTNO = item.DOCUMENTNO, VOUCHERNO = item.VOUCHER_NO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId, MNUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", TRANSACTIONMATCHEDDATE = DateTime.Now, STATUS = status, SITEID = SiteId, TRANSACTIONDATE = item.TRANSACTION_DATE, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, CASHBOOKID = item.ID, ISDELETE = 0 };
                                                    sBRSEntities.TBL_RECONCILEGLDETAIL.Add(tBL_RECONCILEGLDETAIL);
                                                    sBRSEntities.SaveChanges();

                                                    if (status == 165 || status == 170 || status == 175 || status == 35 || status == 410 || status == 415 || status == 85)
                                                    {
                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, PREVBANKID = BankId, CURRENTBANKID = curBankId, AMOUNT = item.AMOUNT,STATEMENTID=stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                    }

                                                    //                      AuditTrail.UpdateAuditTrails("Reconcile GL Detail Data Saved",
                                                    //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAIL.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                                                    //CurrentUser, CurrentLocation);


                                                    tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = item.DOCUMENT_TYPE, MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                }
                                                else
                                                {
                                                    //BankBalance = BankBalance + Convert.ToDouble(item.AMOUNT);
                                                    tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL { RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID, DOCUMENTNO = item.DOCUMENTNO, VOUCHERNO = item.VOUCHER_NO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId, MNUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", TRANSACTIONMATCHEDDATE = null, STATUS = status, SITEID = SiteId, TRANSACTIONDATE = item.TRANSACTION_DATE, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, CASHBOOKID = item.ID, ISDELETE = 0 };
                                                    sBRSEntities.TBL_RECONCILEGLDETAIL.Add(tBL_RECONCILEGLDETAIL);
                                                    sBRSEntities.SaveChanges();

                                                    //                      AuditTrail.UpdateAuditTrails("Reconcile GL Detail Data Saved",
                                                    //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAIL.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                                                    //CurrentUser, CurrentLocation);


                                                    tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                }

                                                // sBRSEntities.SaveChanges();
                                            }
                                            else
                                            {
                                                if (status == 10 || status == 15 || status == 30 || status == 35 || status == 50 || status == 65 || status == 70 || status == 75 || status == 165 || status == 170 || status == 175 || status == 150 || status == 350 || status == 355 || status == 360 || status == 410 || status == 415 || status == 20 || status == 40 || status == 55 || status == 80 || status == 85)
                                                {


                                                    //var datachange = string.Empty;
                                                    //datachange = datachange + "Field:RECONCILEGLSUMMARYID :Pre-Val:" + tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID + ": New-Val:" + tBL_RECONCILEGLSUMMARY.ID + ";";
                                                    tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID;

                                                    tBL_RECONCILEGLDETAILExists.DOCUMENTNO = item.DOCUMENTNO;
                                                    tBL_RECONCILEGLDETAILExists.VOUCHERNO = item.VOUCHER_NO;
                                                    tBL_RECONCILEGLDETAILExists.AMOUNT = Convert.ToDecimal(item.AMOUNT);

                                                    tBL_RECONCILEGLDETAILExists.MATCHEDSTATUS = "";
                                                    tBL_RECONCILEGLDETAILExists.UNDERREMITANCESTATUS = 0;

                                                    tBL_RECONCILEGLDETAILExists.TRANSACTIONBANKID = BankId;
                                                    tBL_RECONCILEGLDETAILExists.REASONID = null;
                                                    tBL_RECONCILEGLDETAILExists.TRANSACTIONPAYMENTMODE = TarnsPaymentModeId;
                                                    tBL_RECONCILEGLDETAILExists.MNUALPUNCHSTATUS = 0;
                                                    tBL_RECONCILEGLDETAILExists.CCOFFLINESTATUS = 0;
                                                    tBL_RECONCILEGLDETAILExists.ACCOUNTTYPE = accountType;
                                                    tBL_RECONCILEGLDETAILExists.ISSUEDCHEQUESTATUS = 0;
                                                    tBL_RECONCILEGLDETAILExists.HEADOFFICEDEPOSITSTATUS = 0;
                                                    tBL_RECONCILEGLDETAILExists.NOTE = "";
                                                    tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    //datachange = datachange + "Field:STATUS :Pre-Val:" + tBL_RECONCILEGLDETAILExists.STATUS + ": New-Val:" + status + ";";
                                                    tBL_RECONCILEGLDETAILExists.STATUS = status;
                                                    tBL_RECONCILEGLDETAILExists.SITEID = SiteId;
                                                    tBL_RECONCILEGLDETAILExists.TRANSACTIONDATE = item.TRANSACTION_DATE;
                                                    tBL_RECONCILEGLDETAILExists.CREATEDLOCATION = CurrentLocation;
                                                    tBL_RECONCILEGLDETAILExists.STATEMENTID = stateMentId;
                                                    tBL_RECONCILEGLDETAILExists.MODIFIEDBY = CurrentUser;
                                                    tBL_RECONCILEGLDETAILExists.MODIFIEDDATETIME = DateTime.Now;
                                                    tBL_RECONCILEGLDETAILExists.MODIFIEDLOCATION = CurrentLocation;
                                                    tBL_RECONCILEGLDETAILExists.ISACTIVE = 1;

                                                    if (status == 165 || status == 170 || status == 175 || status == 35 || status == 410 || status == 415 || status == 85)
                                                    {
                                                    var tblReconcileBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                    if (tblReconcileBankChangeExist != null)
                                                        {
                                                            tblReconcileBankChangeExist.ISACTIVE = 0;
                                                        }

                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, PREVBANKID = BankId, CURRENTBANKID = curBankId, AMOUNT = item.AMOUNT,STATEMENTID=stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                    }

                                                    var tbl_ReconGlHistoryExist = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID && x.ISACTIVE == 1);
                                                    if (tbl_ReconGlHistoryExist != null)
                                                    {
                                                        tbl_ReconGlHistoryExist.ISACTIVE = 0;
                                                    }

                                                    tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                    //sBRSEntities.SaveChanges();
                                                    //                   AuditTrail.UpdateAuditTrails("Reconcile GL Detail Data Changed",
                                                    //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAILExists.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);
                                                }
                                                else if (status == 290 || status == 790)
                                                {

                                                }
                                                else
                                                {
                                                    //var datachange = string.Empty;
                                                    //datachange = datachange + "Field:RECONCILEGLSUMMARYID :Pre-Val:" + tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID + ": New-Val:" + tBL_RECONCILEGLSUMMARY.ID + ";";
                                                    tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID;

                                                    tBL_RECONCILEGLDETAILExists.DOCUMENTNO = item.DOCUMENTNO;
                                                    tBL_RECONCILEGLDETAILExists.VOUCHERNO = item.VOUCHER_NO;
                                                    tBL_RECONCILEGLDETAILExists.AMOUNT = Convert.ToDecimal(item.AMOUNT);

                                                    tBL_RECONCILEGLDETAILExists.MATCHEDSTATUS = "";
                                                    tBL_RECONCILEGLDETAILExists.UNDERREMITANCESTATUS = 0;

                                                    tBL_RECONCILEGLDETAILExists.TRANSACTIONBANKID = BankId;
                                                    tBL_RECONCILEGLDETAILExists.REASONID = null;
                                                    tBL_RECONCILEGLDETAILExists.TRANSACTIONPAYMENTMODE = TarnsPaymentModeId;
                                                    tBL_RECONCILEGLDETAILExists.MNUALPUNCHSTATUS = 0;
                                                    tBL_RECONCILEGLDETAILExists.CCOFFLINESTATUS = 0;
                                                    tBL_RECONCILEGLDETAILExists.ACCOUNTTYPE = accountType;
                                                    tBL_RECONCILEGLDETAILExists.ISSUEDCHEQUESTATUS = 0;
                                                    tBL_RECONCILEGLDETAILExists.HEADOFFICEDEPOSITSTATUS = 0;
                                                    tBL_RECONCILEGLDETAILExists.NOTE = "";
                                                    tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = null;
                                                    //datachange = datachange + "Field:STATUS :Pre-Val:" + tBL_RECONCILEGLDETAILExists.STATUS + ": New-Val:" + status + ";";
                                                    tBL_RECONCILEGLDETAILExists.STATUS = status;
                                                    tBL_RECONCILEGLDETAILExists.SITEID = SiteId;
                                                    tBL_RECONCILEGLDETAILExists.TRANSACTIONDATE = item.TRANSACTION_DATE;
                                                    tBL_RECONCILEGLDETAILExists.CREATEDLOCATION = CurrentLocation;
                                                    tBL_RECONCILEGLDETAILExists.STATEMENTID = stateMentId;
                                                    tBL_RECONCILEGLDETAILExists.MODIFIEDBY = CurrentUser;
                                                    tBL_RECONCILEGLDETAILExists.MODIFIEDDATETIME = DateTime.Now;
                                                    tBL_RECONCILEGLDETAILExists.MODIFIEDLOCATION = CurrentLocation;
                                                    tBL_RECONCILEGLDETAILExists.ISACTIVE = 1;

                                                    var tbl_ReconGlHistoryExist = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID && x.ISACTIVE == 1);
                                                    if (tbl_ReconGlHistoryExist != null)
                                                    {
                                                        tbl_ReconGlHistoryExist.ISACTIVE = 0;
                                                    }

                                                    tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                    //sBRSEntities.SaveChanges();
                                                    //                   AuditTrail.UpdateAuditTrails("Reconcile GL Detail Data Changed",
                                                    //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAILExists.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);
                                                }
                                            }

                                            // item.STATUS = status;
                                        }

                                        sBRSEntities.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            TransStatus = "NoDataInIFS";
                            return TransStatus;
                        }
                    }


                }
                sBRSEntities.SaveChanges();

                // transaction.Commit();
                UpdateTresuryAttend();
                Common.UpdatePIPStatus(0);
                return TransStatus;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "ReconciliationStartupCtrlLogic", "ProcessReconcileStartUPALL");
                TransStatus = "Error";
                Common.UpdatePIPStatus(0);
                return TransStatus;
            }
        }


        public string ProcessReconcileMultiple( int rslPeriodId, List<AccountList>accountList,  string fromDate, string todate, decimal bankBalance, string note, string CurrentUser, string CurrentLocation)
        {
            string TransStatus = "";
            //  IFSDataAccess iFSDataAccess = new IFSDataAccess();

            try
            {

                DateTime FromDate = Convert.ToDateTime(fromDate);
                DateTime ToDate = Convert.ToDateTime(todate);
                var PaymentMode = "Multiple";
                // var TarnsPaymentModeId = 0;
                
                var ReservedList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.RESSTATUS == 1).ToList();
                // var stateMentId = 0;
                var RecSummeryId = 0;
                if (ReservedList.Count > 0)
                {
                    TransStatus = "DataReserved";
                }
                else
                {

                    //var BankId = 0;
                    //var SiteId = 0;
                    var BSUploadDetailList = new List<TBL_BSUPLOADDETAIL>();
                    var CCUploadDetailList = new List<TBL_MSUPLOADDETAIL>();
                    var MSUploadDetailList = new List<TBL_CCSUPLOADDETAIL>();

                    var AcivePaymentModeIdList = sBRSEntities.TBL_PAYMENTMODE.Where(x => x.ISACTIVE == 1).ToList();

                    if (PaymentMode == "Multiple")
                    {

                        var MultipleModeBankReconList = new List<TBL_CASHBOOK_DETAILS>();
                        foreach (var ACCItem in accountList)
                        {
                            if (ACCItem.PaymentModeName == "Bank Slip")
                            {
                                PaymentMode = "BS";
                            }
                            else if (ACCItem.PaymentModeName == "Credit Card")
                            {
                                PaymentMode = "CREDIT CARD";
                            }
                            else if (ACCItem.PaymentModeName == "Cheque")
                            {
                                PaymentMode = "CHECK";
                            }
                            else if (ACCItem.PaymentModeName == "Western Union")
                            {
                                PaymentMode = "WU";
                            }
                            var listCashBook= sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.CASH_BOOK_ID == ACCItem.GLCode || x.CASH_BOOK_ID == ACCItem.BankCode) && (x.TRANSACTION_DATE >= FromDate && x.TRANSACTION_DATE <= ToDate) && x.DOCUMENT_TYPE == PaymentMode && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525)).ToList();

                            if (listCashBook.Count>0)
                            {
                                MultipleModeBankReconList.AddRange(listCashBook);
                            }

                            var BsList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == ACCItem.AccountID && (x.TRANSACTIONDATE >= FromDate && x.TRANSACTIONDATE <= ToDate) && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 320 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 795 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525)).ToList();

                            if (BsList.Count > 0)
                            {
                                BSUploadDetailList.AddRange(BsList);
                            }

                            var ccList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == ACCItem.AccountID && (x.TRANSACTIONDATE >= FromDate && x.TRANSACTIONDATE <= ToDate) && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 795 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525)).ToList();

                            if (CCUploadDetailList.Count > 0)
                            {
                                CCUploadDetailList.AddRange(ccList);
                            }
                        }
                      
                      
                        // var ifsGLDataList = iFSDataAccess.GetIFSGL_Details(GlCode, PaymentMode, fromDate, reconDate);
                        if (MultipleModeBankReconList.Count > 0)
                        {
                           


                            if (BSUploadDetailList.Count == 0 && CCUploadDetailList.Count == 0)
                            {
                                TransStatus = "NoUploadedData";
                                return TransStatus;
                            }
                            else
                            {
                                var tBL_RECONCILEGLSUMMARY = new TBL_RECONCILEGLSUMMARY();
                                tBL_RECONCILEGLSUMMARY = new TBL_RECONCILEGLSUMMARY { BANKMASTERID = 0, RSLPERIODID = rslPeriodId, PAYMENTMODEID = 0, BANKBALANCE = bankBalance, RECONCILATIONDATE = DateTime.Now, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, STATUS = 1, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, NOTE = note };
                                sBRSEntities.TBL_RECONCILEGLSUMMARY.Add(tBL_RECONCILEGLSUMMARY);
                                sBRSEntities.SaveChanges();
                                Common.UpdatePIPStatus(1);
                                RecSummeryId = Convert.ToInt32(tBL_RECONCILEGLSUMMARY.ID);

                                var tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL();
                                var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY();
                                // double BankBalance = 0;

                                foreach (var item in MultipleModeBankReconList)
                                {

                                    var RfromDate = item.TRANSACTION_DATE.Value.AddDays(-30);
                                    var Rtodate = item.TRANSACTION_DATE.Value.AddDays(30);
                                    var RDfromDate = item.TRANSACTION_DATE.Value.AddDays(-180);
                                    var RDtodate = item.TRANSACTION_DATE.Value.AddDays(180);
                                    var TarnsPaymentModeId = 0;
                                    var stateMentId = 0;
                                    var BankId = 0;
                                    var curBankId = 0;
                                    var SiteId = 0;
                                    var status = 0;
                                    var BankMaster = sBRSEntities.TBL_BANKMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && (x.GLCODE == item.CASH_BOOK_ID || x.BANKCODE == item.CASH_BOOK_ID));
                                    var SiteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.SITECODE == item.SITE_ID);


                                    if (BankMaster != null && SiteMaster != null)
                                    {
                                        BankId = Convert.ToInt32(BankMaster.ID);
                                        SiteId = Convert.ToInt32(SiteMaster.ID);
                                        var accountType = "";
                                        var SITEID = SiteId.ToString();
                                        if (!string.IsNullOrEmpty(item.DOCUMENTNO))
                                        {


                                            if (item.AMOUNT > 0)
                                            {
                                                accountType = "Credit";
                                                if (item.DOCUMENT_TYPE == "BS")
                                                {
                                                    TarnsPaymentModeId = Convert.ToInt32(AcivePaymentModeIdList.FirstOrDefault(x => x.NAME == "Bank Slip").ID);
                                                    //prev was BSUploadDetailList

                                                    var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.BANKMASTERID == BankId && x.SITE_ID == SITEID && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                    if (ReconcileItem != null)
                                                    {
                                                        status = 10;
                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                        ReconcileItem.STATUS = 10;
                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                        item.STATUS = 10;
                                                    }
                                                    else
                                                    {
                                                        ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.BANKMASTERID == BankId && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 15;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 15;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            item.STATUS = 15;

                                                        }
                                                        else
                                                        {
                                                            ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.SITE_ID == SITEID && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                            if (ReconcileItem != null)
                                                            {
                                                                status = 410;
                                                                stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                ReconcileItem.STATUS = 410;
                                                                ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                item.STATUS = 410;
                                                            }
                                                            else
                                                            {
                                                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                                if (ReconcileItem != null)
                                                                {
                                                                    status = 415;
                                                                    stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                    ReconcileItem.STATUS = 415;
                                                                    ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                    ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                    item.STATUS = 415;
                                                                }
                                                                else
                                                                {

                                                                    var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();

                                                                    if (ReconcileItemBSList.Count > 0)
                                                                    {
                                                                        var TotAmount = ReconcileItemBSList.Sum(x => x.CREDITAMOUNT);
                                                                        if (item.AMOUNT == TotAmount)
                                                                        {
                                                                            item.STATUS = 20;
                                                                            foreach (var RecItem in ReconcileItemBSList)
                                                                            {

                                                                                status = 20;
                                                                                stateMentId = Convert.ToInt32(RecItem.ID);
                                                                                RecItem.STATUS = 20;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                RecItem.EFMATCHDETID = item.ID;
                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.STATEMENTTYPE == "BS" && x.BANKID == BankId && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                            if (ReconcileItemList.Count > 0)
                                                                            {
                                                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                if (item.AMOUNT == POIAmount)
                                                                                {
                                                                                    item.STATUS = 150;
                                                                                    foreach (var RecItem in ReconcileItemList)
                                                                                    {

                                                                                        status = 150;
                                                                                        stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                        RecItem.STATUS = 150;
                                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                        if (RecItem.STATEMENTTYPE == "BS")
                                                                                        {
                                                                                            var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                            if (BsItem != null)
                                                                                            {
                                                                                                BsItem.STATUS = 150;
                                                                                                BsItem.MODIFIEDBY = CurrentUser;
                                                                                                BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                BsItem.EFMATCHDETID = item.ID;
                                                                                            }
                                                                                        }

                                                                                    }

                                                                                }
                                                                                else
                                                                                {
                                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                                    {
                                                                                        status = Convert.ToInt32(item.STATUS);
                                                                                        stateMentId = 0;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        status = 5;
                                                                                        stateMentId = 0;
                                                                                        item.STATUS = 5;
                                                                                    }

                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 5;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 5;
                                                                                }

                                                                            }


                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.STATEMENTTYPE == "BS" && x.BANKID == BankId && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                        if (ReconcileItemList.Count > 0)
                                                                        {
                                                                            var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                            if (item.AMOUNT == POIAmount)
                                                                            {
                                                                                item.STATUS = 150;

                                                                                foreach (var RecItem in ReconcileItemList)
                                                                                {

                                                                                    status = 150;
                                                                                    stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                    RecItem.STATUS = 150;
                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                    if (RecItem.STATEMENTTYPE == "BS")
                                                                                    {
                                                                                        var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                        if (BsItem != null)
                                                                                        {
                                                                                            BsItem.STATUS = 150;
                                                                                            BsItem.MODIFIEDBY = CurrentUser;
                                                                                            BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                            BsItem.EFMATCHDETID = item.ID;
                                                                                        }
                                                                                    }
                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 5;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 5;
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 5;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 5;
                                                                            }

                                                                        }


                                                                    }
                                                                }
                                                            }

                                                        }
                                                    }


                                                }
                                                else if ((item.DOCUMENT_TYPE == "CHECK"))
                                                {
                                                    TarnsPaymentModeId = Convert.ToInt32(AcivePaymentModeIdList.FirstOrDefault(x => x.ISACTIVE == 1 && x.NAME == "Cheque").ID);
                                                    var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.BANKMASTERID == BankId && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                    if (ReconcileItem != null)
                                                    {
                                                        status = 30;
                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                        ReconcileItem.STATUS = 30;
                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                        item.STATUS = 30;
                                                    }
                                                    else
                                                    {
                                                        ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 35;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 35;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                            item.STATUS = 35;
                                                        }
                                                        else
                                                        {

                                                            var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                                                            if (ReconcileItemBSList.Count > 0)
                                                            {
                                                                var TotAmount = ReconcileItemBSList.Sum(x => x.CREDITAMOUNT);
                                                                if (item.AMOUNT == TotAmount)
                                                                {
                                                                    foreach (var RecItem in ReconcileItemBSList)
                                                                    {

                                                                        status = 40;
                                                                        stateMentId = Convert.ToInt32(RecItem.ID);
                                                                        RecItem.STATUS = 40;
                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        item.STATUS = 40;
                                                                        RecItem.EFMATCHDETID = item.ID;
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();

                                                                    if (ReconcileItemList.Count > 0)
                                                                    {
                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                        if (item.AMOUNT == POIAmount)
                                                                        {
                                                                            item.STATUS = 350;
                                                                            foreach (var RecItem in ReconcileItemList)
                                                                            {

                                                                                status = 350;
                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                RecItem.STATUS = 350;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                                {
                                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                    if (BsItem != null)
                                                                                    {
                                                                                        BsItem.STATUS = 350;
                                                                                        BsItem.MODIFIEDBY = CurrentUser;
                                                                                        BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                        BsItem.EFMATCHDETID = item.ID;
                                                                                    }
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 25;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 25;
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 25;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 25;
                                                                        }

                                                                    }


                                                                }
                                                            }
                                                            else
                                                            {
                                                                var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                if (ReconcileItemList.Count > 0)
                                                                {
                                                                    var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                    if (item.AMOUNT == POIAmount)
                                                                    {
                                                                        item.STATUS = 350;
                                                                        foreach (var RecItem in ReconcileItemList)
                                                                        {

                                                                            status = 350;
                                                                            stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                            RecItem.STATUS = 350;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                            if (RecItem.STATEMENTTYPE == "BS")
                                                                            {
                                                                                var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                if (BsItem != null)
                                                                                {
                                                                                    BsItem.STATUS = 350;
                                                                                    BsItem.MODIFIEDBY = CurrentUser;
                                                                                    BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                    BsItem.EFMATCHDETID = item.ID;
                                                                                }
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 25;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 25;
                                                                        }

                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                    {
                                                                        status = Convert.ToInt32(item.STATUS);
                                                                        stateMentId = 0;
                                                                    }
                                                                    else
                                                                    {
                                                                        status = 25;
                                                                        stateMentId = 0;
                                                                        item.STATUS = 25;
                                                                    }

                                                                }


                                                            }



                                                        }
                                                    }

                                                }
                                                else if ((item.DOCUMENT_TYPE == "WU"))
                                                {
                                                    TarnsPaymentModeId = Convert.ToInt32(AcivePaymentModeIdList.FirstOrDefault(x => x.ISACTIVE == 1 && x.NAME == "Western Union").ID);
                                                    var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                    if (ReconcileItem != null)
                                                    {
                                                        status = 50;
                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                        ReconcileItem.STATUS = 50;
                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                        item.STATUS = 50;

                                                    }
                                                    else
                                                    {
                                                        ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.CREDITAMOUNT == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 85;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 85;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                            item.STATUS = 85;
                                                        }
                                                        else
                                                        {
                                                            var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                                                            if (ReconcileItemBSList.Count > 0)
                                                            {
                                                                var TotAmount = ReconcileItemBSList.Sum(x => x.CREDITAMOUNT);
                                                                if (item.AMOUNT == TotAmount)
                                                                {
                                                                    item.STATUS = 55;
                                                                    foreach (var RecItem in ReconcileItemBSList)
                                                                    {

                                                                        status = 55;
                                                                        stateMentId = Convert.ToInt32(RecItem.ID);
                                                                        RecItem.STATUS = 55;
                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                        RecItem.EFMATCHDETID = item.ID;
                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                    if (ReconcileItemList.Count > 0)
                                                                    {
                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                        if (item.AMOUNT == POIAmount)
                                                                        {
                                                                            item.STATUS = 355;
                                                                            foreach (var RecItem in ReconcileItemList)
                                                                            {

                                                                                status = 355;
                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                RecItem.STATUS = 355;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                                {
                                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                    if (BsItem != null)
                                                                                    {
                                                                                        BsItem.STATUS = 355;
                                                                                        BsItem.MODIFIEDBY = CurrentUser;
                                                                                        BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                        BsItem.EFMATCHDETID = item.ID;
                                                                                    }
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 45;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 45;
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 45;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 45;
                                                                        }

                                                                    }


                                                                }
                                                            }
                                                            else
                                                            {
                                                                var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();

                                                                if (ReconcileItemList.Count > 0)
                                                                {
                                                                    var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                    if (item.AMOUNT == POIAmount)
                                                                    {
                                                                        item.STATUS = 355;
                                                                        foreach (var RecItem in ReconcileItemList)
                                                                        {

                                                                            status = 355;
                                                                            stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                            RecItem.STATUS = 355;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                            if (RecItem.STATEMENTTYPE == "BS")
                                                                            {
                                                                                var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                if (BsItem != null)
                                                                                {
                                                                                    BsItem.STATUS = 355;
                                                                                    BsItem.MODIFIEDBY = CurrentUser;
                                                                                    BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                    BsItem.EFMATCHDETID = item.ID;
                                                                                }
                                                                            }


                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 45;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 45;
                                                                        }

                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                    {
                                                                        status = Convert.ToInt32(item.STATUS);
                                                                        stateMentId = 0;
                                                                    }
                                                                    else
                                                                    {
                                                                        status = 45;
                                                                        stateMentId = 0;
                                                                        item.STATUS = 45;
                                                                    }

                                                                }


                                                            }
                                                        }
                                                    }


                                                }
                                                else if ((item.DOCUMENT_TYPE == "CREDIT CARD"))
                                                {
                                                    TarnsPaymentModeId = Convert.ToInt32(AcivePaymentModeIdList.FirstOrDefault(x => x.ISACTIVE == 1 && x.NAME == "Credit Card").ID);
                                                    var reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.AUTHCODE == item.VOUCHER_NO && x.BANKMASTERID == BankId && x.SITEID == SiteId && x.STATUS == 0);
                                                    if (reconcileCCItem != null)
                                                    {
                                                        status = 65;
                                                        stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                        reconcileCCItem.STATUS = 65;
                                                        reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                        reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                        reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                        item.STATUS = 65;
                                                    }
                                                    else
                                                    {
                                                        reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.SITEID == SiteId && x.STATUS == 0);
                                                        if (reconcileCCItem != null)
                                                        {
                                                            status = 70;
                                                            stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                            reconcileCCItem.STATUS = 70;
                                                            reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                            reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                            reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                            item.STATUS = 70;
                                                        }
                                                        else
                                                        {
                                                            reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.STATUS == 0);
                                                            if (reconcileCCItem != null)
                                                            {
                                                                status = 75;
                                                                stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                reconcileCCItem.STATUS = 75;
                                                                reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                item.STATUS = 75;
                                                            }
                                                            else
                                                            {
                                                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.AUTHCODE == item.VOUCHER_NO && x.SITEID == SiteId && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                if (reconcileCCItem != null)
                                                                {
                                                                    status = 165;
                                                                    stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                    reconcileCCItem.STATUS = 165;
                                                                    reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                    reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                    item.STATUS = 165;
                                                                    // CALL BANK CAHNGE
                                                                }
                                                                else
                                                                {
                                                                    reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.SITEID == SiteId && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                    if (reconcileCCItem != null)
                                                                    {
                                                                        status = 170;
                                                                        stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                        reconcileCCItem.STATUS = 170;
                                                                        reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                        reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                        item.STATUS = 170;
                                                                        // CALL BANK CAHNGE
                                                                    }
                                                                    else
                                                                    {
                                                                        reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                        if (reconcileCCItem != null)
                                                                        {
                                                                            status = 175;
                                                                            stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                            reconcileCCItem.STATUS = 175;
                                                                            reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                            reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                            curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                            item.STATUS = 175;
                                                                            // CALL BANK CAHNGE
                                                                        }
                                                                        else
                                                                        {

                                                                            var ReconcileItemCCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RfromDate && x.POSTDATE <= Rtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0).ToList();
                                                                            if (ReconcileItemCCList.Count > 0)
                                                                            {
                                                                                var TotAmount = ReconcileItemCCList.Sum(x => x.GROSSAMOUNT);
                                                                                if (item.AMOUNT == TotAmount)
                                                                                {
                                                                                    item.STATUS = 80;
                                                                                    foreach (var RecItem in ReconcileItemCCList)
                                                                                    {

                                                                                        status = 80;
                                                                                        stateMentId = Convert.ToInt32(RecItem.ID);
                                                                                        RecItem.STATUS = 80;
                                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                        RecItem.EFMATCHDETID = item.ID;
                                                                                    }
                                                                                }
                                                                                else
                                                                                {
                                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "CC" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();

                                                                                    if (ReconcileItemList.Count > 0)
                                                                                    {
                                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                        if (item.AMOUNT == POIAmount)
                                                                                        {
                                                                                            item.STATUS = 360;
                                                                                            foreach (var RecItem in ReconcileItemList)
                                                                                            {
                                                                                                status = 360;
                                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                                RecItem.STATUS = 360;
                                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                                if (RecItem.STATEMENTTYPE == "CC")
                                                                                                {
                                                                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                                    if (CCItem != null)
                                                                                                    {
                                                                                                        CCItem.STATUS = 360;
                                                                                                        CCItem.MODIFIEDBY = CurrentUser;
                                                                                                        CCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                        CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                        CCItem.EFMATCHDETID = item.ID;
                                                                                                    }
                                                                                                }
                                                                                            }

                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                                            {
                                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                                stateMentId = 0;
                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                status = 60;
                                                                                                stateMentId = 0;
                                                                                                item.STATUS = 60;
                                                                                            }

                                                                                        }

                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                                        {
                                                                                            status = Convert.ToInt32(item.STATUS);
                                                                                            stateMentId = 0;
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            status = 60;
                                                                                            stateMentId = 0;
                                                                                            item.STATUS = 60;
                                                                                        }

                                                                                    }


                                                                                }
                                                                            }
                                                                            else
                                                                            {
                                                                                var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "CC" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                                                                if (ReconcileItemList.Count > 0)
                                                                                {
                                                                                    var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                    if (item.AMOUNT == POIAmount)
                                                                                    {
                                                                                        item.STATUS = 360;

                                                                                        foreach (var RecItem in ReconcileItemList)
                                                                                        {

                                                                                            status = 360;
                                                                                            stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                            RecItem.STATUS = 360;
                                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                            if (RecItem.STATEMENTTYPE == "CC")
                                                                                            {
                                                                                                var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                                if (CCItem != null)
                                                                                                {
                                                                                                    CCItem.STATUS = 360;
                                                                                                    CCItem.MODIFIEDBY = CurrentUser;
                                                                                                    CCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                    CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                    CCItem.EFMATCHDETID = item.ID;
                                                                                                }
                                                                                            }
                                                                                        }

                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                                        {
                                                                                            status = Convert.ToInt32(item.STATUS);
                                                                                            stateMentId = 0;
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            status = 60;
                                                                                            stateMentId = 0;
                                                                                            item.STATUS = 60;
                                                                                        }

                                                                                    }

                                                                                }
                                                                                else
                                                                                {
                                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                                    {
                                                                                        status = Convert.ToInt32(item.STATUS);
                                                                                        stateMentId = 0;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        status = 60;
                                                                                        stateMentId = 0;
                                                                                        item.STATUS = 60;
                                                                                    }

                                                                                }


                                                                            }



                                                                        }

                                                                    }

                                                                }

                                                            }

                                                        }
                                                    }
                                                }

                                            }

                                            else if (item.AMOUNT < 0)
                                            {
                                                accountType = "Debit";
                                                if (item.DOCUMENT_TYPE == "BS")
                                                {
                                                    TarnsPaymentModeId = Convert.ToInt32(AcivePaymentModeIdList.FirstOrDefault(x => x.NAME == "Bank Slip").ID);

                                                    var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.BANKMASTERID == BankId && x.SITE_ID == SITEID && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                    if (ReconcileItem != null)
                                                    {
                                                        status = 10;
                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                        ReconcileItem.STATUS = 10;
                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                        item.STATUS = 10;
                                                    }
                                                    else
                                                    {
                                                        ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.BANKMASTERID == BankId && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 15;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 15;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            item.STATUS = 15;
                                                        }
                                                        else
                                                        {
                                                            ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.SITE_ID == SITEID && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                            if (ReconcileItem != null)
                                                            {
                                                                status = 410;
                                                                stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                ReconcileItem.STATUS = 410;
                                                                ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                item.STATUS = 410;
                                                            }
                                                            else
                                                            {
                                                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                                if (ReconcileItem != null)
                                                                {
                                                                    status = 415;
                                                                    stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                                    ReconcileItem.STATUS = 415;
                                                                    ReconcileItem.MODIFIEDBY = CurrentUser;
                                                                    ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                                    item.STATUS = 415;
                                                                }
                                                                else
                                                                {

                                                                    var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();

                                                                    if (ReconcileItemBSList.Count > 0)
                                                                    {
                                                                        var TotAmount = ReconcileItemBSList.Sum(x => x.DEBITAMOUNT);
                                                                        if (item.AMOUNT == (TotAmount * -1))
                                                                        {
                                                                            item.STATUS = 20;
                                                                            foreach (var RecItem in ReconcileItemBSList)
                                                                            {

                                                                                status = 20;
                                                                                stateMentId = Convert.ToInt32(RecItem.ID);
                                                                                RecItem.STATUS = 20;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                RecItem.EFMATCHDETID = item.ID;
                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                            if (ReconcileItemList.Count > 0)
                                                                            {
                                                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                if (item.AMOUNT == (POIAmount * -1))
                                                                                {
                                                                                    item.STATUS = 150;
                                                                                    foreach (var RecItem in ReconcileItemList)
                                                                                    {

                                                                                        status = 150;
                                                                                        stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                        RecItem.STATUS = 150;
                                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                        if (RecItem.STATEMENTTYPE == "BS")
                                                                                        {
                                                                                            var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                            if (BsItem != null)
                                                                                            {
                                                                                                BsItem.STATUS = 150;
                                                                                                BsItem.MODIFIEDBY = CurrentUser;
                                                                                                BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                BsItem.EFMATCHDETID = item.ID;
                                                                                            }
                                                                                        }

                                                                                    }

                                                                                }
                                                                                else
                                                                                {
                                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                                    {
                                                                                        status = Convert.ToInt32(item.STATUS);
                                                                                        stateMentId = 0;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        status = 5;
                                                                                        stateMentId = 0;
                                                                                        item.STATUS = 5;
                                                                                    }

                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 5;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 5;
                                                                                }

                                                                            }


                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                        if (ReconcileItemList.Count > 0)
                                                                        {
                                                                            var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                            if (item.AMOUNT == (POIAmount * -1))
                                                                            {

                                                                                foreach (var RecItem in ReconcileItemList)
                                                                                {

                                                                                    status = 150;
                                                                                    stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                    RecItem.STATUS = 150;
                                                                                    RecItem.MODIFIEDBY = CurrentUser;
                                                                                    RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                    item.STATUS = 150;


                                                                                    if (RecItem.STATEMENTTYPE == "BS")
                                                                                    {
                                                                                        var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                        if (BsItem != null)
                                                                                        {
                                                                                            BsItem.STATUS = 150;
                                                                                            BsItem.MODIFIEDBY = CurrentUser;
                                                                                            BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                            BsItem.EFMATCHDETID = item.ID;
                                                                                        }
                                                                                    }
                                                                                }

                                                                            }
                                                                            else
                                                                            {
                                                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                                                {
                                                                                    status = Convert.ToInt32(item.STATUS);
                                                                                    stateMentId = 0;
                                                                                }
                                                                                else
                                                                                {
                                                                                    status = 5;
                                                                                    stateMentId = 0;
                                                                                    item.STATUS = 5;
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 5;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 5;
                                                                            }

                                                                        }


                                                                    }
                                                                }

                                                            }

                                                        }
                                                    }
                                                }
                                                else if ((item.DOCUMENT_TYPE == "CHECK"))
                                                {
                                                    TarnsPaymentModeId = Convert.ToInt32(AcivePaymentModeIdList.FirstOrDefault(x => x.ISACTIVE == 1 && x.NAME == "Cheque").ID);
                                                    var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.BANKMASTERID == BankId && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                    if (ReconcileItem != null)
                                                    {
                                                        status = 30;
                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                        ReconcileItem.STATUS = 30;
                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                        item.STATUS = 30;
                                                    }
                                                    else
                                                    {
                                                        ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 35;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 35;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                            item.STATUS = 35;
                                                        }
                                                        else
                                                        {

                                                            var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                                                            if (ReconcileItemBSList.Count > 0)
                                                            {
                                                                var TotAmount = ReconcileItemBSList.Sum(x => x.DEBITAMOUNT);
                                                                if (item.AMOUNT == (TotAmount * -1))
                                                                {
                                                                    item.STATUS = 40;
                                                                    foreach (var RecItem in ReconcileItemBSList)
                                                                    {

                                                                        status = 40;
                                                                        stateMentId = Convert.ToInt32(RecItem.ID);
                                                                        RecItem.STATUS = 40;
                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        RecItem.EFMATCHDETID = item.ID;
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                    if (ReconcileItemList.Count > 0)
                                                                    {
                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                        if (item.AMOUNT == (POIAmount * -1))
                                                                        {
                                                                            item.STATUS = 350;
                                                                            foreach (var RecItem in ReconcileItemList)
                                                                            {

                                                                                status = 350;
                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                RecItem.STATUS = 350;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                                {
                                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                    if (BsItem != null)
                                                                                    {
                                                                                        BsItem.STATUS = 350;
                                                                                        BsItem.MODIFIEDBY = CurrentUser;
                                                                                        BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                        BsItem.EFMATCHDETID = item.ID;
                                                                                    }
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 25;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 25;
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 25;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 25;
                                                                        }

                                                                    }


                                                                }
                                                            }
                                                            else
                                                            {
                                                                var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                if (ReconcileItemList.Count > 0)
                                                                {
                                                                    var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                    if (item.AMOUNT == (POIAmount * -1))
                                                                    {
                                                                        item.STATUS = 350;
                                                                        foreach (var RecItem in ReconcileItemList)
                                                                        {

                                                                            status = 350;
                                                                            stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                            RecItem.STATUS = 350;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                            if (RecItem.STATEMENTTYPE == "BS")
                                                                            {
                                                                                var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                if (BsItem != null)
                                                                                {
                                                                                    BsItem.STATUS = 350;
                                                                                    BsItem.MODIFIEDBY = CurrentUser;
                                                                                    BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                    BsItem.EFMATCHDETID = item.ID;
                                                                                }
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 25;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 25;
                                                                        }

                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                    {
                                                                        status = Convert.ToInt32(item.STATUS);
                                                                        stateMentId = 0;
                                                                    }
                                                                    else
                                                                    {
                                                                        status = 25;
                                                                        stateMentId = 0;
                                                                        item.STATUS = 25;
                                                                    }

                                                                }


                                                            }



                                                        }
                                                    }

                                                }
                                                else if ((item.DOCUMENT_TYPE == "WU"))
                                                {
                                                    TarnsPaymentModeId = Convert.ToInt32(AcivePaymentModeIdList.FirstOrDefault(x => x.ISACTIVE == 1 && x.NAME == "Western Union").ID);
                                                    var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.BANKMASTERID == BankId && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                                    if (ReconcileItem != null)
                                                    {
                                                        status = 50;
                                                        stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                        ReconcileItem.STATUS = 50;
                                                        ReconcileItem.MODIFIEDBY = CurrentUser;
                                                        ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                        ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                        item.STATUS = 50;
                                                    }
                                                    else
                                                    {
                                                        ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.DOCUMENTNO == item.DOCUMENTNO && (x.DEBITAMOUNT * -1) == item.AMOUNT && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                                        if (ReconcileItem != null)
                                                        {
                                                            status = 85;
                                                            stateMentId = Convert.ToInt32(ReconcileItem.ID);
                                                            ReconcileItem.STATUS = 85;
                                                            ReconcileItem.MODIFIEDBY = CurrentUser;
                                                            ReconcileItem.MODIFIEDLOCATION = CurrentLocation;
                                                            ReconcileItem.MODIFIEDDATETIME = DateTime.Now;
                                                            curBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                                            item.STATUS = 85;
                                                        }
                                                        else
                                                        {
                                                            var ReconcileItemBSList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RDfromDate && x.TRANSACTIONDATE <= RDtodate && x.DOCUMENTNO == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                                                            if (ReconcileItemBSList.Count > 0)
                                                            {
                                                                var TotAmount = ReconcileItemBSList.Sum(x => x.DEBITAMOUNT);
                                                                if (item.AMOUNT == (TotAmount * -1))
                                                                {
                                                                    item.STATUS = 55;
                                                                    foreach (var RecItem in ReconcileItemBSList)
                                                                    {

                                                                        status = 55;
                                                                        stateMentId = Convert.ToInt32(RecItem.ID);
                                                                        RecItem.STATUS = 55;
                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        RecItem.EFMATCHDETID = item.ID;
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                    if (ReconcileItemList.Count > 0)
                                                                    {
                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                        if (item.AMOUNT == (POIAmount * -1))
                                                                        {
                                                                            item.STATUS = 355;
                                                                            foreach (var RecItem in ReconcileItemList)
                                                                            {

                                                                                status = 355;
                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                RecItem.STATUS = 355;
                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                                {
                                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                    if (BsItem != null)
                                                                                    {
                                                                                        BsItem.STATUS = 355;
                                                                                        BsItem.MODIFIEDBY = CurrentUser;
                                                                                        BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                        BsItem.EFMATCHDETID = item.ID;
                                                                                    }
                                                                                }

                                                                            }

                                                                        }
                                                                        else
                                                                        {
                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                            {
                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                stateMentId = 0;
                                                                            }
                                                                            else
                                                                            {
                                                                                status = 45;
                                                                                stateMentId = 0;
                                                                                item.STATUS = 45;
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 45;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 45;
                                                                        }

                                                                    }


                                                                }
                                                            }
                                                            else
                                                            {
                                                                var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                if (ReconcileItemList.Count > 0)
                                                                {
                                                                    var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                    if (item.AMOUNT == (POIAmount * -1))
                                                                    {
                                                                        item.STATUS = 355;
                                                                        foreach (var RecItem in ReconcileItemList)
                                                                        {

                                                                            status = 355;
                                                                            stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                            RecItem.STATUS = 355;
                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                            if (RecItem.STATEMENTTYPE == "BS")
                                                                            {
                                                                                var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                if (BsItem != null)
                                                                                {
                                                                                    BsItem.STATUS = 355;
                                                                                    BsItem.MODIFIEDBY = CurrentUser;
                                                                                    BsItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                    BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                    BsItem.EFMATCHDETID = item.ID;
                                                                                }
                                                                            }

                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                        {
                                                                            status = Convert.ToInt32(item.STATUS);
                                                                            stateMentId = 0;
                                                                        }
                                                                        else
                                                                        {
                                                                            status = 45;
                                                                            stateMentId = 0;
                                                                            item.STATUS = 45;
                                                                        }

                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                    {
                                                                        status = Convert.ToInt32(item.STATUS);
                                                                        stateMentId = 0;
                                                                    }
                                                                    else
                                                                    {
                                                                        status = 45;
                                                                        stateMentId = 0;
                                                                        item.STATUS = 45;
                                                                    }

                                                                }


                                                            }
                                                        }

                                                    }

                                                }
                                                else if ((item.DOCUMENT_TYPE == "CREDIT CARD"))
                                                {
                                                    TarnsPaymentModeId = Convert.ToInt32(AcivePaymentModeIdList.FirstOrDefault(x => x.ISACTIVE == 1 && x.NAME == "Credit Card").ID);
                                                    var reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.AUTHCODE == item.VOUCHER_NO && x.BANKMASTERID == BankId && x.SITEID == SiteId && x.STATUS == 0);
                                                    if (reconcileCCItem != null)
                                                    {
                                                        status = 65;
                                                        stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                        reconcileCCItem.STATUS = 65;
                                                        reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                        reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                        reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                        item.STATUS = 65;
                                                    }
                                                    else
                                                    {
                                                        reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.SITEID == SiteId && x.STATUS == 0);
                                                        if (reconcileCCItem != null)
                                                        {
                                                            status = 70;
                                                            stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                            reconcileCCItem.STATUS = 70;
                                                            reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                            reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                            reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                            item.STATUS = 70;
                                                        }
                                                        else
                                                        {
                                                            reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.BANKMASTERID == BankId && x.STATUS == 0);
                                                            if (reconcileCCItem != null)
                                                            {
                                                                status = 75;
                                                                stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                reconcileCCItem.STATUS = 75;
                                                                reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                item.STATUS = 75;
                                                            }
                                                            else
                                                            {
                                                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.AUTHCODE == item.VOUCHER_NO && x.SITEID == SiteId && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                if (reconcileCCItem != null)
                                                                {
                                                                    status = 165;
                                                                    stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                    reconcileCCItem.STATUS = 165;
                                                                    reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                    reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                    reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                    curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                    item.STATUS = 165;
                                                                    // CALL BANK CAHNGE

                                                                }
                                                                else
                                                                {
                                                                    reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.SITEID == SiteId && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                    if (reconcileCCItem != null)
                                                                    {
                                                                        status = 170;
                                                                        stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                        reconcileCCItem.STATUS = 170;
                                                                        reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                        reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                        reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                        item.STATUS = 170;
                                                                        // CALL BANK CAHNGE
                                                                    }
                                                                    else
                                                                    {
                                                                        reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.GROSSAMOUNT == item.AMOUNT && x.STATUS == 0);
                                                                        if (reconcileCCItem != null)
                                                                        {
                                                                            status = 175;
                                                                            stateMentId = Convert.ToInt32(reconcileCCItem.ID);
                                                                            reconcileCCItem.STATUS = 175;
                                                                            reconcileCCItem.MODIFIEDBY = CurrentUser;
                                                                            reconcileCCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                            reconcileCCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                            curBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                                            item.STATUS = 175;
                                                                            // CALL BANK CAHNGE
                                                                        }
                                                                        else
                                                                        {

                                                                            var ReconcileItemCCList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= RDfromDate && x.POSTDATE <= RDtodate && x.CARDSUFFIX == item.DOCUMENTNO && x.BANKMASTERID == BankId && x.STATUS == 0).ToList();
                                                                            if (ReconcileItemCCList.Count > 0)
                                                                            {
                                                                                var TotAmount = ReconcileItemCCList.Sum(x => x.GROSSAMOUNT);
                                                                                if (item.AMOUNT == TotAmount)
                                                                                {
                                                                                    item.STATUS = 80;
                                                                                    foreach (var RecItem in ReconcileItemCCList)
                                                                                    {

                                                                                        status = 80;
                                                                                        stateMentId = Convert.ToInt32(RecItem.ID);
                                                                                        RecItem.STATUS = 80;
                                                                                        RecItem.MODIFIEDBY = CurrentUser;
                                                                                        RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                        RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                        RecItem.EFMATCHDETID = item.ID;
                                                                                    }
                                                                                }
                                                                                else
                                                                                {
                                                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "CC" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();

                                                                                    if (ReconcileItemList.Count > 0)
                                                                                    {
                                                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                        if (item.AMOUNT == POIAmount)
                                                                                        {
                                                                                            item.STATUS = 360;
                                                                                            foreach (var RecItem in ReconcileItemList)
                                                                                            {

                                                                                                status = 360;
                                                                                                stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                                RecItem.STATUS = 360;
                                                                                                RecItem.MODIFIEDBY = CurrentUser;
                                                                                                RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                RecItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                if (RecItem.STATEMENTTYPE == "CC")
                                                                                                {
                                                                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                                    if (CCItem != null)
                                                                                                    {
                                                                                                        CCItem.STATUS = 360;
                                                                                                        CCItem.MODIFIEDBY = CurrentUser;
                                                                                                        CCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                        CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                        CCItem.EFMATCHDETID = item.ID;
                                                                                                    }
                                                                                                }

                                                                                            }

                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            if (item.STATUS == 290 || item.STATUS == 790)
                                                                                            {
                                                                                                status = Convert.ToInt32(item.STATUS);
                                                                                                stateMentId = 0;
                                                                                            }
                                                                                            else
                                                                                            {
                                                                                                status = 60;
                                                                                                stateMentId = 0;
                                                                                                item.STATUS = 60;
                                                                                            }

                                                                                        }

                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                                        {
                                                                                            status = Convert.ToInt32(item.STATUS);
                                                                                            stateMentId = 0;
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            status = 60;
                                                                                            stateMentId = 0;
                                                                                            item.STATUS = 60;
                                                                                        }

                                                                                    }


                                                                                }
                                                                            }
                                                                            else
                                                                            {
                                                                                var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO == item.DOCUMENTNO && x.BANKID == BankId && x.STATEMENTTYPE == "CC" && x.STATUS == 100 && x.DR_CR_TYPE == 2).ToList();


                                                                                if (ReconcileItemList.Count > 0)
                                                                                {
                                                                                    var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                                                    if (item.AMOUNT == POIAmount)
                                                                                    {
                                                                                        item.STATUS = 360;
                                                                                        foreach (var RecItem in ReconcileItemList)
                                                                                        {

                                                                                            status = 360;
                                                                                            stateMentId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                                            RecItem.STATUS = 360;
                                                                                            RecItem.MODIFIEDBY = CurrentUser;
                                                                                            RecItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                            RecItem.MODIFIEDDATETIME = DateTime.Now;

                                                                                            if (RecItem.STATEMENTTYPE == "CC")
                                                                                            {
                                                                                                var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                                                if (CCItem != null)
                                                                                                {
                                                                                                    CCItem.STATUS = 360;
                                                                                                    CCItem.MODIFIEDBY = CurrentUser;
                                                                                                    CCItem.MODIFIEDLOCATION = CurrentLocation;
                                                                                                    CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                                                    CCItem.EFMATCHDETID = item.ID;
                                                                                                }
                                                                                            }
                                                                                        }

                                                                                    }
                                                                                    else
                                                                                    {

                                                                                        if (item.STATUS == 290 || item.STATUS == 790)
                                                                                        {
                                                                                            status = Convert.ToInt32(item.STATUS);
                                                                                            stateMentId = 0;
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            status = 60;
                                                                                            stateMentId = 0;
                                                                                            item.STATUS = 60;
                                                                                        }

                                                                                    }

                                                                                }
                                                                                else
                                                                                {
                                                                                    if (item.STATUS == 290 || item.STATUS == 790)
                                                                                    {
                                                                                        status = Convert.ToInt32(item.STATUS);
                                                                                        stateMentId = 0;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        status = 60;
                                                                                        stateMentId = 0;
                                                                                        item.STATUS = 60;
                                                                                    }

                                                                                }


                                                                            }



                                                                        }

                                                                    }

                                                                }

                                                            }
                                                        }
                                                    }

                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (item.AMOUNT > 0)
                                            {
                                                accountType = "Credit";
                                            }
                                            else
                                            {
                                                accountType = "Debit";
                                            }
                                            if (item.DOCUMENT_TYPE == "BS")
                                            {
                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                {
                                                    status = Convert.ToInt32(item.STATUS);
                                                    stateMentId = 0;
                                                }
                                                else
                                                {
                                                    status = 5;
                                                    stateMentId = 0;
                                                    item.STATUS = 5;
                                                }
                                            }
                                            else if (item.DOCUMENT_TYPE == "CHECK")
                                            {
                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                {
                                                    status = Convert.ToInt32(item.STATUS);
                                                    stateMentId = 0;
                                                }
                                                else
                                                {
                                                    status = 25;
                                                    stateMentId = 0;
                                                    item.STATUS = 25;
                                                }
                                            }
                                            else if (item.DOCUMENT_TYPE == "CREDIT CARD")
                                            {
                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                {
                                                    status = Convert.ToInt32(item.STATUS);
                                                    stateMentId = 0;
                                                }
                                                else
                                                {
                                                    status = 60;
                                                    stateMentId = 0;
                                                    item.STATUS = 60;
                                                }
                                            }
                                            else if (item.DOCUMENT_TYPE == "WU")
                                            {
                                                if (item.STATUS == 290 || item.STATUS == 790)
                                                {
                                                    status = Convert.ToInt32(item.STATUS);
                                                    stateMentId = 0;
                                                }
                                                else
                                                {
                                                    status = 45;
                                                    stateMentId = 0;
                                                    item.STATUS = 45;
                                                }
                                            }
                                        }
                                        var tBL_RECONCILEGLDETAILExists = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);
                                        //if (tBL_RECONCILEGLDETAILExists != null)
                                        //{

                                        //}
                                        //if (status == 60 || status == 65 || status == 70 || status == 75)
                                        //{
                                        //    var tblCCUploadDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(stateMentId);
                                        //    if (tblCCUploadDetail != null)
                                        //    {
                                        //        tblCCUploadDetail.STATUS = status;
                                        //        tblCCUploadDetail.MODIFIEDBY = CurrentUser;
                                        //        tblCCUploadDetail.MODIFIEDLOCATION = CurrentLocation;
                                        //        tblCCUploadDetail.MODIFIEDDATETIME = DateTime.Now;
                                        //    }

                                        //}
                                        //else if(status == 150)
                                        //{
                                        //    var tblTransactionBooking = sBRSEntities.TBL_TRANSACTIONBOOKING.Find(stateMentId);
                                        //    if (tblTransactionBooking != null)
                                        //    {
                                        //        tblTransactionBooking.STATUS = status;
                                        //        tblTransactionBooking.MODIFIEDBY = CurrentUser;
                                        //        tblTransactionBooking.MODIFIEDLOCATION = CurrentLocation;
                                        //        tblTransactionBooking.MODIFIEDDATETIME = DateTime.Now;
                                        //    }
                                        //}
                                        //else
                                        //{
                                        //    var tblBSUploadDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(stateMentId);
                                        //    if (tblBSUploadDetail != null)
                                        //    {
                                        //        tblBSUploadDetail.STATUS = status;
                                        //        tblBSUploadDetail.MODIFIEDBY = CurrentUser;
                                        //        tblBSUploadDetail.MODIFIEDLOCATION = CurrentLocation;
                                        //        tblBSUploadDetail.MODIFIEDDATETIME = DateTime.Now;
                                        //    }
                                        //}

                                        if (tBL_RECONCILEGLDETAILExists == null)
                                        {
                                            if (status == 10 || status == 15 || status == 30 || status == 35 || status == 50 || status == 65 || status == 70 || status == 75 || status == 165 || status == 170 || status == 175 || status == 150 || status == 350 || status == 355 || status == 360 || status == 410 || status == 415 || status == 20 || status == 40 || status == 55 || status == 80 || status == 85)
                                            {
                                                //  BankBalance = BankBalance + Convert.ToDouble(item.AMOUNT);
                                                tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL { RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID, DOCUMENTNO = item.DOCUMENTNO, VOUCHERNO = item.VOUCHER_NO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId, MNUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", TRANSACTIONMATCHEDDATE = DateTime.Now, STATUS = status, SITEID = SiteId, TRANSACTIONDATE = item.TRANSACTION_DATE, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, CASHBOOKID = item.ID, ISDELETE = 0 };
                                                sBRSEntities.TBL_RECONCILEGLDETAIL.Add(tBL_RECONCILEGLDETAIL);
                                                sBRSEntities.SaveChanges();

                                                if (status == 165 || status == 170 || status == 175 || status == 35 || status == 410 || status == 415 || status == 85)
                                                {
                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, PREVBANKID = BankId, CURRENTBANKID = curBankId, AMOUNT = item.AMOUNT,STATEMENTID=stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }

                                                //                      AuditTrail.UpdateAuditTrails("Reconcile GL Detail Data Saved",
                                                //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAIL.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                                                //CurrentUser, CurrentLocation);


                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = item.DOCUMENT_TYPE, MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                            }
                                            else
                                            {
                                                //BankBalance = BankBalance + Convert.ToDouble(item.AMOUNT);
                                                tBL_RECONCILEGLDETAIL = new TBL_RECONCILEGLDETAIL { RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID, DOCUMENTNO = item.DOCUMENTNO, VOUCHERNO = item.VOUCHER_NO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId, MNUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", TRANSACTIONMATCHEDDATE = null, STATUS = status, SITEID = SiteId, TRANSACTIONDATE = item.TRANSACTION_DATE, STATEMENTID = stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, CASHBOOKID = item.ID, ISDELETE = 0 };
                                                sBRSEntities.TBL_RECONCILEGLDETAIL.Add(tBL_RECONCILEGLDETAIL);
                                                sBRSEntities.SaveChanges();

                                                //                      AuditTrail.UpdateAuditTrails("Reconcile GL Detail Data Saved",
                                                //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAIL.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                                                //CurrentUser, CurrentLocation);


                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAIL.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                            }

                                            // sBRSEntities.SaveChanges();
                                        }
                                        else
                                        {
                                            if (status == 10 || status == 15 || status == 30 || status == 35 || status == 50 || status == 65 || status == 70 || status == 75 || status == 165 || status == 170 || status == 175 || status == 150 || status == 350 || status == 355 || status == 360 || status == 410 || status == 415 || status == 20 || status == 40 || status == 55 || status == 80 || status == 85)
                                            {


                                                //var datachange = string.Empty;
                                                //datachange = datachange + "Field:RECONCILEGLSUMMARYID :Pre-Val:" + tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID + ": New-Val:" + tBL_RECONCILEGLSUMMARY.ID + ";";
                                                tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID;

                                                tBL_RECONCILEGLDETAILExists.DOCUMENTNO = item.DOCUMENTNO;
                                                tBL_RECONCILEGLDETAILExists.VOUCHERNO = item.VOUCHER_NO;
                                                tBL_RECONCILEGLDETAILExists.AMOUNT = Convert.ToDecimal(item.AMOUNT);

                                                tBL_RECONCILEGLDETAILExists.MATCHEDSTATUS = "";
                                                tBL_RECONCILEGLDETAILExists.UNDERREMITANCESTATUS = 0;

                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONBANKID = BankId;
                                                tBL_RECONCILEGLDETAILExists.REASONID = null;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONPAYMENTMODE = TarnsPaymentModeId;
                                                tBL_RECONCILEGLDETAILExists.MNUALPUNCHSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.CCOFFLINESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.ACCOUNTTYPE = accountType;
                                                tBL_RECONCILEGLDETAILExists.ISSUEDCHEQUESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.HEADOFFICEDEPOSITSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.NOTE = "";
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                //datachange = datachange + "Field:STATUS :Pre-Val:" + tBL_RECONCILEGLDETAILExists.STATUS + ": New-Val:" + status + ";";
                                                tBL_RECONCILEGLDETAILExists.STATUS = status;
                                                tBL_RECONCILEGLDETAILExists.SITEID = SiteId;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONDATE = item.TRANSACTION_DATE;
                                                tBL_RECONCILEGLDETAILExists.CREATEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.STATEMENTID = stateMentId;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDBY = CurrentUser;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDDATETIME = DateTime.Now;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.ISACTIVE = 1;

                                                if (status == 165 || status == 170 || status == 175 || status == 35 || status == 410 || status == 415 || status == 85)
                                                {
                                                    var tblReconcileBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                    if (tblReconcileBankChangeExist != null)
                                                    {
                                                        tblReconcileBankChangeExist.ISACTIVE = 0;
                                                    }

                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, PREVBANKID = BankId, CURRENTBANKID = curBankId, AMOUNT = item.AMOUNT,STATEMENTID=stateMentId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }

                                                var tbl_ReconGlHistoryExist = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID && x.ISACTIVE == 1);
                                                if (tbl_ReconGlHistoryExist != null)
                                                {
                                                    tbl_ReconGlHistoryExist.ISACTIVE = 0;
                                                }

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                //sBRSEntities.SaveChanges();
                                                //                   AuditTrail.UpdateAuditTrails("Reconcile GL Detail Data Changed",
                                                //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAILExists.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);
                                            }
                                            else if (status == 290 || status == 790)
                                            {

                                            }
                                            else
                                            {
                                                //var datachange = string.Empty;
                                                //datachange = datachange + "Field:RECONCILEGLSUMMARYID :Pre-Val:" + tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID + ": New-Val:" + tBL_RECONCILEGLSUMMARY.ID + ";";
                                                tBL_RECONCILEGLDETAILExists.RECONCILEGLSUMMARYID = tBL_RECONCILEGLSUMMARY.ID;

                                                tBL_RECONCILEGLDETAILExists.DOCUMENTNO = item.DOCUMENTNO;
                                                tBL_RECONCILEGLDETAILExists.VOUCHERNO = item.VOUCHER_NO;
                                                tBL_RECONCILEGLDETAILExists.AMOUNT = Convert.ToDecimal(item.AMOUNT);

                                                tBL_RECONCILEGLDETAILExists.MATCHEDSTATUS = "";
                                                tBL_RECONCILEGLDETAILExists.UNDERREMITANCESTATUS = 0;

                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONBANKID = BankId;
                                                tBL_RECONCILEGLDETAILExists.REASONID = null;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONPAYMENTMODE = TarnsPaymentModeId;
                                                tBL_RECONCILEGLDETAILExists.MNUALPUNCHSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.CCOFFLINESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.ACCOUNTTYPE = accountType;
                                                tBL_RECONCILEGLDETAILExists.ISSUEDCHEQUESTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.HEADOFFICEDEPOSITSTATUS = 0;
                                                tBL_RECONCILEGLDETAILExists.NOTE = "";
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONMATCHEDDATE = null;
                                                //datachange = datachange + "Field:STATUS :Pre-Val:" + tBL_RECONCILEGLDETAILExists.STATUS + ": New-Val:" + status + ";";
                                                tBL_RECONCILEGLDETAILExists.STATUS = status;
                                                tBL_RECONCILEGLDETAILExists.SITEID = SiteId;
                                                tBL_RECONCILEGLDETAILExists.TRANSACTIONDATE = item.TRANSACTION_DATE;
                                                tBL_RECONCILEGLDETAILExists.CREATEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.STATEMENTID = stateMentId;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDBY = CurrentUser;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDDATETIME = DateTime.Now;
                                                tBL_RECONCILEGLDETAILExists.MODIFIEDLOCATION = CurrentLocation;
                                                tBL_RECONCILEGLDETAILExists.ISACTIVE = 1;

                                                var tbl_ReconGlHistoryExist = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.RECONCILEGLDETAILID == tBL_RECONCILEGLDETAILExists.ID && x.ISACTIVE == 1);
                                                if (tbl_ReconGlHistoryExist != null)
                                                {
                                                    tbl_ReconGlHistoryExist.ISACTIVE = 0;
                                                }

                                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = tBL_RECONCILEGLDETAILExists.ID, DOCUMENTNO = item.DOCUMENTNO, AMOUNT = Convert.ToDecimal(item.AMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = 0, TRANSACTIONBANKID = BankId, REASONID = null, TRANSACTIONPAYMENTMODE = TarnsPaymentModeId.ToString(), MANUALPUNCHSTATUS = 0, CCOFFLINESTATUS = 0, ACCOUNTTYPE = accountType, ISSUEDCHEQUESTATUS = 0, HEADOFFICEDEPOSITSTATUS = 0, NOTE = "", STATUS = status, TRANSACTIONDATE = item.TRANSACTION_DATE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                                //sBRSEntities.SaveChanges();
                                                //                   AuditTrail.UpdateAuditTrails("Reconcile GL Detail Data Changed",
                                                //"DOCUMENTNO:" + item.DOCUMENTNO + "; RecordId:" + tBL_RECONCILEGLDETAILExists.ID + "; Table:TBL_RECONCILEGLDETAIL" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);
                                            }
                                        }

                                        // item.STATUS = status;
                                    }

                                    sBRSEntities.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            TransStatus = "NoDataInIFS";
                            return TransStatus;
                        }
                    }


                }
                sBRSEntities.SaveChanges();

                // transaction.Commit();
                UpdateTresuryAttend();
                Common.UpdatePIPStatus(0);
                return TransStatus;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "ReconciliationStartupCtrlLogic", "ProcessReconcileStartUPALL");
                TransStatus = "Error";
                Common.UpdatePIPStatus(0);
                return TransStatus;
            }
        }
        //public bool UpdateAuditTrails(string Event, string description, string currentUser, string currentLocation)
        //{

        //    if (!string.IsNullOrEmpty(Event) && !string.IsNullOrEmpty(description) &&
        //        !string.IsNullOrEmpty(currentUser) && !string.IsNullOrEmpty(currentLocation))
        //    {
        //         try
        //            {
        //                var appEventlog = new TBL_APPEVENTLOG
        //                {
        //                    CREATEDDATETIME = DateTime.Now,
        //                    CREATEDBY = currentUser,
        //                    CREATEDLOCATION = currentLocation,
        //                    DESCRIPTION = description,
        //                    EVENT = Event
        //                };

        //                sBRSEntities.TBL_APPEVENTLOG.Add(appEventlog);
        //                return true;
        //            }
        //            catch (Exception e)
        //            {
        //                Logger.LogWriter("SITS.SIN.BRS.Utility.Utility", e, "AuditTrail", "UpdateAuditTrails");
        //                return false;
        //            }
        //    }
        //    return true;

        //}

        public void UpdateTresuryAttend()
        {

            try
            {
                var FinAttendList = sBRSEntities.TBL_FINANCESITE.Where(x => x.ISACTIVE == 1).ToList();
                if (FinAttendList.Count > 0)
                {
                    int[] validStatuses = { 5, 25, 45, 60 };
                    foreach (var item in FinAttendList)
                    {
                        var siteId = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.SITECODE == item.SITECODE).ID;
                        if (siteId != 0)
                        {
                            var pendingList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT > 0 && x.SITEID == siteId && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60)).ToList();
                            foreach (var pitem in pendingList)
                            {
                                var cbItem = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(pitem.CASHBOOKID);
                                if (cbItem != null)
                                {
                                    cbItem.STATUS = 290;
                                    pitem.STATUS = 290;
                                    pitem.TRS_FRZ_ID = 1;
                                }
                            }
                        }
                    }
                    sBRSEntities.SaveChanges();

                }

               
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", e, "ReconciliationStartupCtrlLogic", "UpdateTresuryAttend");
            }

        }

        public struct ReconcileGlEntity
        {
            public string DOCUMENTNO { get; set; }
            public decimal AMOUNT { get; set; }
            public string MATCHEDSTATUS { get; set; }
            public int UNDERREMITANCESTATUS { get; set; }
            public int TRANSACTIONBANKID { get; set; }
            public int REASONID { get; set; }
            public string TRANSACTIONPAYMENTMODE { get; set; }
            public int MNUALPUNCHSTATUS { get; set; }
            public int CCOFFLINESTATUS { get; set; }
            public string ACCOUNTTYPE { get; set; }
            public int ISSUEDCHEQUESTATUS { get; set; }
            public int HEADOFFICEDEPOSITSTATUS { get; set; }
            public string NOTE { get; set; }
            public DateTime TRANSACTIONMATCHEDDATE { get; set; }
            public int STATUS { get; set; }

        }
        public struct AccountList
        {
           
            public decimal AccountID { get; set; }
            public string AccountName { get; set; }
            public string GLCode { get; set; }
            public string BankCode { get; set; }
            public decimal PaymentModeId { get; set; }
            public string PaymentModeName { get; set; }
        }
        public struct CCUploadDetailEntity
        {

        }
        public struct BSUploadDetailEntity
        {

        }
    }
}

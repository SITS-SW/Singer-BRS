using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class GenerateBatchCtrlLogic
    {
        enum Status
        {
            None,
            //***********************************************//
            //DNR
            NFRBS = 5,
            NFWU = 45,
            //CNP
            NFCHQ = 25,
            //DNR CC
            NFCC = 60,

            //**********************************************//

            //matched - auto
            //Bank slip
            MBSP1 = 10,
            MBSP2 = 15,
            MBSP3 = 410,
            MBSP4 = 415,
            //western union
            MWUP1 = 50,
            //cheque
            MCHQP1 = 30,
            MCHQP2 = 35,
            //credit card
            MCCP2 = 70,
            MCCP1 = 65,
            MCCP3 = 75,
            MCCP4 = 165,
            MCCP5 = 170,
            MCCP6 = 175,

            MOMBS = 20,
            MOMCH = 40,
            MOMWU = 55,
            MOMCC = 80,
            MWUP2 = 85,

            //transaction booking
            MTBPOI = 150,
            MTBCCPOI = 360,
            MTBWUPOI = 355,
            MTBCHPOI = 350,

            //booking unmatch
            TNXBK = 100,
            TRSMNUMCH = 305,
            TRSMNUMWU = 310,
            TRSMNUMCC = 315,
            TRSMNUMPOI = 320,

            //******************************************************//
            //matched-manual
            //tresuary
            TRSMNM = 130,
            TRSMFZ = 105,
            //finance
            FINMNM = 140,
            FINMFZ = 115,
            //bank slip
            BSMMP1 = 205,
            BSMMP2 = 210,
            BSMMP3 = 420,
            BSMMP4 = 425,
            //credit card
            CCMMP1 = 220,
            CCMMP2 = 225,
            CCMMP3 = 230,
            CCMMP4 = 235,
            CCMMP5 = 240,
            CCMMP6 = 245,
            //wu
            WUMMP1 = 260,
            WUMMP2 = 265,
            //cheque
            CHMMP1 = 270,
            CHMMP2 = 275,

            CHMMPOI = 280,
            MMBSPOI = 380,
            MMWUPOI = 385,
            MMCCPOI = 390,

            TFM = 510,

            //**************************************************//
            //unmatched-manual
            //finance
            FINMNUM = 145,

            //Under remitance
            URT = 295,
            //Tresuary attended
            MMTA = 290,

            //set-offs
            URSOFF = 400,
            CBSOFFD = 450,
            CBSOFFC = 475,
            BSSOFF = 500,

            //**********************************************************Finance***********************************************
            //manual match
            FFM = 625,
            FMMBSP1 = 640,
            FMMBSP2 = 645,
            FMMBSP3 = 650,
            FMMBSP4 = 655,
            FMMCCP1 = 660,
            FMMCCP2 = 665,
            FMMCCP3 = 670,
            FMMCCP4 = 675,
            FMMCCP5 = 680,
            FMMCCP6 = 685,
            FMMCHP1 = 690,
            FMMCHP2 = 695,
            FMMWUP1 = 700,
            FMMWUP2 = 705,
            FMMBSPOI = 710,
            FMMCCPOI = 715,
            FMMCHPOI = 720,
            FMMWUPOI = 725,

            //manual un-match
            FMUMBS = 600,
            FMUMCH = 605,
            FMUMPOI = 620,
            FMUMWU = 610,
            FMUMCC = 615,
            FFUM = 630,

            FATTEND = 790,
            FURT = 795,

            MTMM = 2000,
            EM = 2005,

            // new kasun

            TFUM = 505,
            TRSMNUMOTM = 325,
            FMUMOTM = 525


            //BMSTATUS == 1000 : Bank to Merchant Matched Auto
            //BMSTATUS == 1005 : Bank to Merchant Un Matched Auto
            //BMSTATUS == 1010 : Bank to Merchant Un Matched Manual

            //MCCSTATUS == 1020 : Merchant to CC Un matched Auto
            //MCCSTATUS == 1025 : Merchant to CC Un matched Manual
            //MCCSTATUS == 1030 : Merchant to CC Matched Manual
            //MCCSTATUS == 1015 : Merchant to CC Auto Matched

        };

        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BANKMASTER> GetActiveBankMaster()
        {
            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();
            var BatchDetailList = new List<TBL_BANKMASTER>();
            var BankList = new List<TBL_BANKMASTER>();
            try
            {

                tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();
                BankList = tBL_BANKMASTERList.OrderBy(x => x.ID).Where(x => x.ISACTIVE == 1).ToList();
                return BankList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "EnforceMatchingCtrlLogic", "GetActiveBankMaster");
                return BankList;
            }
        }
        public string GetLastCretatedDate(int modeId)
        {

            DateTime lastDate;
            string lastdateStr = "";
            try
            {
                if (modeId == 1)
                {
                    lastDate = Convert.ToDateTime(sBRSEntities.TBL_BATCHENTRYMASTER.Where(x => x.BATCHTYPE == "BC").Max(x => x.TODATE));
                    lastdateStr = lastDate.ToShortDateString();
                }
                else if (modeId == 2)
                {
                    lastDate = Convert.ToDateTime(sBRSEntities.TBL_BATCHENTRYMASTER.Where(x => x.BATCHTYPE == "VC").Max(x => x.TODATE));
                    lastdateStr = lastDate.ToShortDateString();
                }
                else if (modeId == 3)
                {
                    lastDate = Convert.ToDateTime(sBRSEntities.TBL_BATCHENTRYMASTER.Where(x => x.BATCHTYPE == "CC").Max(x => x.TODATE));
                    lastdateStr = lastDate.ToShortDateString();
                }


                return lastdateStr;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "EnforceMatchingCtrlLogic", "GetActiveBankMaster");
                return lastdateStr;
            }
        }
        public List<TransactionStatementEntity> GetPendingIFSBatch(int modeId)
        {

            DateTime lastDate;
            string lastdateStr = "";
            var TransactionStatementEntityList = new List<TransactionStatementEntity>();
            var PendingBatchDetailList = new List<TransactionStatementEntity>();
            try
            {
                if (modeId == 1)
                {
                    var BCPendingIfs = sBRSEntities.TBL_BATCHENTRYDETAIL.Where(x => x.BATCHTYPE == "BC" && x.STATUS == 3000).ToList();
                    if (BCPendingIfs.Count > 0)
                    {
                        foreach (var item in BCPendingIfs)
                        {
                            var transactionStatementEntity = new TransactionStatementEntity();
                            transactionStatementEntity.Amount = Convert.ToDecimal(item.AMOUNT);
                            transactionStatementEntity.BankName = sBRSEntities.TBL_BANKMASTER.Find(item.TRANSACTIONBANKID).NAME;
                            transactionStatementEntity.BatchNo = item.BATCHNO;
                            transactionStatementEntity.BtchMasterID = Convert.ToInt32(item.BATCHENTRYMASTERID);
                            transactionStatementEntity.CreatedDate = item.CREATEDDATETIME.ToString();
                            transactionStatementEntity.FromDate = item.TBL_BATCHENTRYMASTER.FROMDATE.ToString();
                            transactionStatementEntity.ToDate = item.TBL_BATCHENTRYMASTER.TODATE.ToString();
                            transactionStatementEntity.IsSelected = false;
                            transactionStatementEntity.ID = Convert.ToInt32(item.ID);
                            transactionStatementEntity.BankId =Convert.ToInt32(item.TRANSACTIONBANKID);
                            transactionStatementEntity.Success = true;
                            TransactionStatementEntityList.Add(transactionStatementEntity);
                        }
                    }

                }
                else if (modeId == 2)
                {
                    var VCPendingIFS = sBRSEntities.TBL_BATCHENTRYDETAIL.Where(x => x.BATCHTYPE == "VC" && x.STATUS == 3000).ToList();
                    if (VCPendingIFS.Count > 0)
                    {
                        foreach (var item in VCPendingIFS)
                        {
                            var transactionStatementEntity = new TransactionStatementEntity();
                            transactionStatementEntity.Amount = Convert.ToDecimal(item.AMOUNT);
                            transactionStatementEntity.BankName = sBRSEntities.TBL_BANKMASTER.Find(item.TRANSACTIONBANKID).NAME;
                            transactionStatementEntity.BatchNo = item.BATCHNO;
                            transactionStatementEntity.BtchMasterID = Convert.ToInt32(item.BATCHENTRYMASTERID);
                            transactionStatementEntity.CreatedDate = item.CREATEDDATETIME.ToString();
                            transactionStatementEntity.FromDate = item.TBL_BATCHENTRYMASTER.FROMDATE.ToString();
                            transactionStatementEntity.ToDate = item.TBL_BATCHENTRYMASTER.TODATE.ToString();
                            transactionStatementEntity.IsSelected = false;
                            transactionStatementEntity.ID = Convert.ToInt32(item.ID);
                            transactionStatementEntity.BankId = Convert.ToInt32(item.TRANSACTIONBANKID);
                            transactionStatementEntity.Success = true;
                            TransactionStatementEntityList.Add(transactionStatementEntity);
                        }
                    }
                }
                else if (modeId == 3)
                {
                    var CCPendingIfs = sBRSEntities.TBL_BATCHENTRYDETAIL.Where(x => x.BATCHTYPE == "CC" && x.STATUS == 3000).ToList();
                    if (CCPendingIfs.Count > 0)
                    {
                        foreach (var item in CCPendingIfs)
                        {
                            var transactionStatementEntity = new TransactionStatementEntity();
                            transactionStatementEntity.Amount = Convert.ToDecimal(item.AMOUNT);
                            transactionStatementEntity.BankName = sBRSEntities.TBL_BANKMASTER.Find(item.TRANSACTIONBANKID).NAME;
                            transactionStatementEntity.BatchNo = item.BATCHNO;
                            transactionStatementEntity.BtchMasterID = Convert.ToInt32(item.BATCHENTRYMASTERID);
                            transactionStatementEntity.CreatedDate = item.CREATEDDATETIME.ToString();
                            transactionStatementEntity.FromDate = item.TBL_BATCHENTRYMASTER.FROMDATE.ToString();
                            transactionStatementEntity.ToDate = item.TBL_BATCHENTRYMASTER.TODATE.ToString();
                            transactionStatementEntity.IsSelected = false;
                            transactionStatementEntity.ID = Convert.ToInt32(item.ID);
                            transactionStatementEntity.BankId = Convert.ToInt32(item.TRANSACTIONBANKID);
                            transactionStatementEntity.Success = true;
                            TransactionStatementEntityList.Add(transactionStatementEntity);
                        }
                    }
                }

                PendingBatchDetailList = TransactionStatementEntityList.OrderBy(x => x.ID).ToList();
                return PendingBatchDetailList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "EnforceMatchingCtrlLogic", "GetActiveBankMaster");
                return PendingBatchDetailList;
            }
        }
        public List<TransactionStatementEntity> GetIFSSentBatch(int modeId)
        {

            DateTime lastDate;
            string lastdateStr = "";
            var IFSTransactionStatementEntityList = new List<TransactionStatementEntity>();
            var IFSPendingBatchDetailList = new List<TransactionStatementEntity>();
            try
            {
                if (modeId == 1)
                {
                    var BCPendingIfs = sBRSEntities.TBL_BATCHENTRYDETAIL.Where(x => x.BATCHTYPE == "BC" && x.STATUS == 3005).ToList();
                    if (BCPendingIfs.Count > 0)
                    {
                        foreach (var item in BCPendingIfs)
                        {
                            var transactionStatementEntity = new TransactionStatementEntity();
                            transactionStatementEntity.Amount = Convert.ToDecimal(item.AMOUNT);
                            transactionStatementEntity.BankName = sBRSEntities.TBL_BANKMASTER.Find(item.TRANSACTIONBANKID).NAME;
                            transactionStatementEntity.BatchNo = item.BATCHNO;
                            transactionStatementEntity.CreatedDate = item.CREATEDDATETIME.ToString();
                            transactionStatementEntity.FromDate = item.TBL_BATCHENTRYMASTER.FROMDATE.ToString();
                            transactionStatementEntity.ToDate = item.TBL_BATCHENTRYMASTER.TODATE.ToString();
                            transactionStatementEntity.IsSelected = false;
                            IFSTransactionStatementEntityList.Add(transactionStatementEntity);
                        }
                    }

                }
                else if (modeId == 2)
                {
                    var VCPendingIFS = sBRSEntities.TBL_BATCHENTRYDETAIL.Where(x => x.BATCHTYPE == "VC" && x.STATUS == 3005).ToList();
                    if (VCPendingIFS.Count > 0)
                    {
                        foreach (var item in VCPendingIFS)
                        {
                            var transactionStatementEntity = new TransactionStatementEntity();
                            transactionStatementEntity.Amount = Convert.ToDecimal(item.AMOUNT);
                            transactionStatementEntity.BankName = sBRSEntities.TBL_BANKMASTER.Find(item.TRANSACTIONBANKID).NAME;
                            transactionStatementEntity.BatchNo = item.BATCHNO;
                            transactionStatementEntity.CreatedDate = item.CREATEDDATETIME.ToString();
                            transactionStatementEntity.FromDate = item.TBL_BATCHENTRYMASTER.FROMDATE.ToString();
                            transactionStatementEntity.ToDate = item.TBL_BATCHENTRYMASTER.TODATE.ToString();
                            transactionStatementEntity.IsSelected = false;
                            IFSTransactionStatementEntityList.Add(transactionStatementEntity);
                        }
                    }
                }
                else if (modeId == 3)
                {
                    var CCPendingIfs = sBRSEntities.TBL_BATCHENTRYDETAIL.Where(x => x.BATCHTYPE == "CC" && x.STATUS == 3005).ToList();
                    if (CCPendingIfs.Count > 0)
                    {
                        foreach (var item in CCPendingIfs)
                        {
                            var transactionStatementEntity = new TransactionStatementEntity();
                            transactionStatementEntity.Amount = Convert.ToDecimal(item.AMOUNT);
                            transactionStatementEntity.BankName = sBRSEntities.TBL_BANKMASTER.Find(item.TRANSACTIONBANKID).NAME;
                            transactionStatementEntity.BatchNo = item.BATCHNO;
                            transactionStatementEntity.CreatedDate = item.CREATEDDATETIME.ToString();
                            transactionStatementEntity.FromDate = item.TBL_BATCHENTRYMASTER.FROMDATE.ToString();
                            transactionStatementEntity.ToDate = item.TBL_BATCHENTRYMASTER.TODATE.ToString();
                            transactionStatementEntity.IsSelected = false;
                            transactionStatementEntity.ID = Convert.ToInt32(item.ID);
                            IFSTransactionStatementEntityList.Add(transactionStatementEntity);
                        }
                    }
                }

                IFSPendingBatchDetailList = IFSTransactionStatementEntityList.OrderBy(x => x.ID).ToList();
                return IFSPendingBatchDetailList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "EnforceMatchingCtrlLogic", "GetActiveBankMaster");
                return IFSPendingBatchDetailList;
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "EnforceMatchingCtrlLogic", "GetActivePaymentTypeList");
                return tBL_PAYMENTMODEList;
            }
        }

        public List<ExportEntity> SentToIFS(List<TransactionStatementEntity> FilteredPendinList, string userId, string department, string employeeType)
        {
            List<ExportEntity> ExportEntityList = new List<ExportEntity>();
            try
            {

                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (FilteredPendinList.Count > 0)
                        {

                            foreach (var item in FilteredPendinList)
                            {
                                ExportEntity exportEntity = new ExportEntity();
                                var BatchEntryMaster = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.BATCHNO == item.BatchNo);
                                if (BatchEntryMaster != null)
                                {
                                    BatchEntryMaster.STATUS = 3005;
                                    BatchEntryMaster.MODIFIEDBY = userId;
                                    BatchEntryMaster.MODIFIEDLOCATION = department;
                                    BatchEntryMaster.MODIFIEDDATETIME = DateTime.Now;

                                }
                                var batchEntryDetail = sBRSEntities.TBL_BATCHENTRYDETAIL.Find(item.ID);
                                if (batchEntryDetail != null)
                                {
                                    batchEntryDetail.STATUS = 3005;
                                    batchEntryDetail.MODIFIEDBY = userId;
                                    batchEntryDetail.MODIFIEDLOCATION = department;
                                    batchEntryDetail.MODIFIEDDATETIME = DateTime.Now;
                                }
                                exportEntity.BatchNo = item.BatchNo;
                                exportEntity.BankName = item.BankName;
                                exportEntity.Amount = item.Amount;
                              
                               
                                ExportEntityList.Add(exportEntity);
                            }

                        }
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return ExportEntityList;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "GenerateBatchCtrlLogic", "SentToIFS-Transaction");
                        transaction.Rollback();
                        return ExportEntityList;
                    }

                }
            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "GenerateBatchCtrlLogic", "SentToIFS");
                return ExportEntityList;
            }

        }

        public List<ExportEntity> GenrateExcel(List<TransactionStatementEntity> FilteredPendinList)
        {
            List<ExportEntity> ExportEntityList = new List<ExportEntity>();
          
                    try
                    {
                        if (FilteredPendinList.Count > 0)
                        {

                            foreach (var item in FilteredPendinList)
                            {
                                ExportEntity exportEntity = new ExportEntity();
                               
                                exportEntity.BatchNo = item.BatchNo;
                                exportEntity.BankName = item.BankName;
                                exportEntity.Amount = item.Amount;


                                ExportEntityList.Add(exportEntity);
                            }

                        }
                        
                        return ExportEntityList;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "GenerateBatchCtrlLogic", "SentToIFS-Transaction");
                        return ExportEntityList;
                    }

              

        }

        

        public string ProcessBatch(int BankId, int ModeId, string StartDate, string EndDate, string note, string currentUser, string currentLocation, string employeeType)
        {
            string TransStatus = "";
            var BatchEntryDetailEntityList = new List<BatchEntryDetailEntity>();
            try
            {

                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        DateTime stDate;
                        DateTime endDate;
                        var bankChangeList = new List<TBL_RECONCILEGLBANKCHANGE>();
                        var ValueChangeList = new List<TBL_RECONCILEGLVALUECHANGE>();
                        IEnumerable<object> CCComissionList = null;
                        IQueryable<object> ResultBc = null;
                       // IQueryable<object> bankChangeListBS = null;
                       // IQueryable<object> bankChangeListCC = null;
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);

                        var from = stDate;
                        var to = endDate.AddDays(1);
                        var BatchNo = "";
                        if (ModeId == 1)
                        {
                            bankChangeList = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.CREATEDDATETIME < to && x.CREATEDDATETIME > from)).ToList();

                        var    bankChangeListBS = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.RECONCILEGLDETAILID, y => y.ID, (x, y) =>
   new
   {
       x.ID,
       x.AMOUNT,
       x.ISACTIVE,
       x.CREATEDDATETIME,
       x.PREVBANKID,
       x.CURRENTBANKID,
       y.TRANSACTIONBANKID,
       y.TRANSACTIONPAYMENTMODE,
       y.TRANSACTIONDATE,
       y.STATEMENTID,
       x.BATCHID,
       x.BATCHREFID,
       x.STATUS
   }
   )
   .Join(sBRSEntities.TBL_BSUPLOADDETAIL, x => x.STATEMENTID, y => y.ID, (x, y) =>
   new
   {
       x.ID,
       x.AMOUNT,
       x.ISACTIVE,
       x.CREATEDDATETIME,
       x.PREVBANKID,
       x.CURRENTBANKID,
       y.BMSTATUS,
       MCCSTATUS=y.BMSTATUS,
       x.TRANSACTIONPAYMENTMODE,
       x.BATCHID,
       x.STATUS
   })
   .Where(x => x.ISACTIVE == 1 && x.TRANSACTIONPAYMENTMODE != 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.CREATEDDATETIME < to && x.CREATEDDATETIME > from)).ToList();

                          var  bankChangeListCC = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.RECONCILEGLDETAILID, y => y.ID, (x, y) =>
                 new
                 {
                     x.ID,
                     x.AMOUNT,
                     x.ISACTIVE,
                     x.PREVBANKID,
                     x.CURRENTBANKID,
                     y.TRANSACTIONBANKID,
                     x.CREATEDDATETIME,
                     y.TRANSACTIONPAYMENTMODE,
                     y.TRANSACTIONDATE,
                     y.STATEMENTID,
                     x.BATCHID,
                     x.BATCHREFID,
                     x.STATUS
                 }
                 )
                 .Join(sBRSEntities.TBL_MSUPLOADDETAIL, x => x.STATEMENTID, y => y.ID, (x, y) =>
                 new
                 {
                     x.ID,
                     x.AMOUNT,
                     x.ISACTIVE,
                     x.PREVBANKID,
                     x.CURRENTBANKID,
                     x.TRANSACTIONBANKID,
                     y.BANKMASTERID,
                     x.CREATEDDATETIME,
                     x.TRANSACTIONPAYMENTMODE,
                     x.TRANSACTIONDATE,
                     BS_TRAN_DATE = y.TRANSACTIONDATE,
                     y.CCUPLOADDTLID,
                     y.STATUS,
                     x.BATCHID,
                     x.BATCHREFID,
                     VCSatatus = x.STATUS
                 })
                 .Where(x => x.ISACTIVE == 1 && x.TRANSACTIONPAYMENTMODE == 1 && (x.CREATEDDATETIME < to && x.CREATEDDATETIME > from) && (x.BATCHID == null || x.BATCHID == 0))
                 .Join(sBRSEntities.TBL_CCSUPLOADDETAIL, x => x.CCUPLOADDTLID, y => y.ID, (x, y) =>
                 new
                 {
                     x.ID,
                     x.AMOUNT,
                     x.ISACTIVE,
                     x.CREATEDDATETIME,
                     x.PREVBANKID,
                     x.CURRENTBANKID,
                     y.BMSTATUS,
                     y.MCCSTATUS,
                     x.TRANSACTIONPAYMENTMODE,
                     x.BATCHID,
                     x.STATUS
                 })
                 .Where(x => (x.BMSTATUS == 1000 || x.BMSTATUS == 1035) && (x.MCCSTATUS == 1015 || x.MCCSTATUS == 1030) &&
                     (x.STATUS == (decimal)Status.MBSP1 || x.STATUS == (decimal)Status.MOMCC ||
                     x.STATUS == (decimal)Status.MBSP2 || x.STATUS == (decimal)Status.MWUP1 || x.STATUS == (decimal)Status.MCHQP1 ||
                     x.STATUS == (decimal)Status.MCHQP2 || x.STATUS == (decimal)Status.MCCP2 || x.STATUS == (decimal)Status.MCCP1 ||
                     x.STATUS == (decimal)Status.MCCP3 || x.STATUS == (decimal)Status.TRSMNM || x.STATUS == (decimal)Status.FINMNM ||
                     x.STATUS == (decimal)Status.MCCP4 || x.STATUS == (decimal)Status.MCCP5 || x.STATUS == (decimal)Status.MCCP6 ||
                     x.STATUS == (decimal)Status.MTBPOI || x.STATUS == (decimal)Status.BSMMP1 || x.STATUS == (decimal)Status.BSMMP2 ||
                     x.STATUS == (decimal)Status.CCMMP1 || x.STATUS == (decimal)Status.CCMMP2 || x.STATUS == (decimal)Status.CCMMP3 ||
                     x.STATUS == (decimal)Status.CCMMP4 || x.STATUS == (decimal)Status.CCMMP5 || x.STATUS == (decimal)Status.CCMMP6 ||
                     x.STATUS == (decimal)Status.WUMMP1 || x.STATUS == (decimal)Status.CHMMP1 || x.STATUS == (decimal)Status.CHMMP2 ||
                     x.STATUS == (decimal)Status.CHMMPOI || x.STATUS == (decimal)Status.TRSMFZ || x.STATUS == (decimal)Status.FINMFZ ||
                     x.STATUS == (decimal)Status.MMBSPOI || x.STATUS == (decimal)Status.MMWUPOI || x.STATUS == (decimal)Status.MMCCPOI ||
                     x.STATUS == (decimal)Status.BSMMP3 || x.STATUS == (decimal)Status.BSMMP4 || x.STATUS == (decimal)Status.MBSP3 ||
                     x.STATUS == (decimal)Status.MBSP4 || x.STATUS == (decimal)Status.MWUP2 || x.STATUS == (decimal)Status.WUMMP2 ||
                     x.STATUS == (decimal)Status.TFM || x.STATUS == (decimal)Status.MTBCCPOI ||
                     //Finance Manual Match
                     x.STATUS == (decimal)Status.FFM || x.STATUS == (decimal)Status.FMMBSP1 || x.STATUS == (decimal)Status.FMMBSP2 ||
                     x.STATUS == (decimal)Status.FMMBSP3 || x.STATUS == (decimal)Status.FMMBSP4 || x.STATUS == (decimal)Status.FMMCCP1 ||
                     x.STATUS == (decimal)Status.FMMCCP2 || x.STATUS == (decimal)Status.FMMCCP3 || x.STATUS == (decimal)Status.FMMCCP4 ||
                     x.STATUS == (decimal)Status.FMMCCP5 || x.STATUS == (decimal)Status.FMMCCP6 || x.STATUS == (decimal)Status.FMMCHP1 ||
                     x.STATUS == (decimal)Status.FMMCHP2 || x.STATUS == (decimal)Status.FMMWUP1 || x.STATUS == (decimal)Status.FMMWUP2 ||
                     x.STATUS == (decimal)Status.FMMBSPOI || x.STATUS == (decimal)Status.FMMCCPOI || x.STATUS == (decimal)Status.FMMCHPOI ||
                     x.STATUS == (decimal)Status.FMMWUPOI
                     ))
                 .ToList();

                            //if (bankChangeListBS.Count()>0)
                            //{
                            //    ResultBc = bankChangeListBS;
                            //    var bcCount = ResultBc.Count();
                            //}

                            //if (bankChangeListCC.Count() >0)
                            //{
                            //    ResultBc.Concat(bankChangeListCC);
                            //    var bcCount = ResultBc.Count();
                            //}
                           

                            if (bankChangeListBS.Count() > 0 || bankChangeListCC.Count() > 0)
                            {
                                var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();
                                var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "BCC").FirstOrDefault();
                                BatchNo = $"BCN{DateTime.Now:yyyyMM}{tBL_SERIALSEQUENCE.SEQUENCE}";

                                tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "BC", TRANSACTIONBANKID = 0, BATCHNO = BatchNo, AMOUNT = 0, STATUS = 3000, NOTE = note, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = stDate, TODATE = endDate };

                                sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                                tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                sBRSEntities.SaveChanges();

                                if (bankChangeListBS.Count > 0)
                                {
                                    foreach (var item in bankChangeListBS)
                                    {
                                        var RecBankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Find(item.ID);
                                        RecBankChange.BATCHID = tBL_BATCHENTRYMASTER.ID;
                                        RecBankChange.STATUS = 3000;
                                        //item.BATCHID = ;
                                        //item.STATUS = 3000;
                                        if (BatchEntryDetailEntityList.Count > 0)
                                        {
                                            var currentBankEntiy = BatchEntryDetailEntityList.Where(x => x.BankId == item.CURRENTBANKID).FirstOrDefault();
                                            var prevBankEntiy = BatchEntryDetailEntityList.Where(x => x.BankId == item.PREVBANKID).FirstOrDefault();

                                            if (currentBankEntiy.BankId == 0)
                                            {
                                                BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                                CurBankEntity.BankId = Convert.ToInt32(item.CURRENTBANKID);
                                                CurBankEntity.Amount = CurBankEntity.Amount + Convert.ToDecimal(item.AMOUNT);

                                                BatchEntryDetailEntityList.Add(CurBankEntity);
                                            }
                                            else
                                            {
                                                currentBankEntiy.Amount = currentBankEntiy.Amount + Convert.ToDecimal(item.AMOUNT);
                                                BatchEntryDetailEntityList.RemoveAll(w => w.BankId == item.CURRENTBANKID);
                                                BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                                CurBankEntity.BankId = Convert.ToInt32(item.CURRENTBANKID);
                                                CurBankEntity.Amount = currentBankEntiy.Amount;
                                                BatchEntryDetailEntityList.Add(CurBankEntity);
                                            }
                                            if (prevBankEntiy.BankId == 0)
                                            {

                                                BatchEntryDetailEntity PrevBankEntity = new BatchEntryDetailEntity();
                                                PrevBankEntity.BankId = Convert.ToInt32(item.PREVBANKID);
                                                PrevBankEntity.Amount = PrevBankEntity.Amount - Convert.ToDecimal(item.AMOUNT);
                                                BatchEntryDetailEntityList.Add(PrevBankEntity);
                                            }
                                            else
                                            {
                                                prevBankEntiy.Amount = prevBankEntiy.Amount - Convert.ToDecimal(item.AMOUNT);
                                                BatchEntryDetailEntityList.RemoveAll(w => w.BankId == item.PREVBANKID);
                                                BatchEntryDetailEntity PrevBankEntity = new BatchEntryDetailEntity();
                                                PrevBankEntity.BankId = Convert.ToInt32(item.PREVBANKID);
                                                PrevBankEntity.Amount = prevBankEntiy.Amount;
                                                BatchEntryDetailEntityList.Add(PrevBankEntity);
                                            }

                                        }
                                        else
                                        {
                                            BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                            CurBankEntity.BankId = Convert.ToInt32(item.CURRENTBANKID);
                                            CurBankEntity.Amount = CurBankEntity.Amount + Convert.ToDecimal(item.AMOUNT);
                                            BatchEntryDetailEntityList.Add(CurBankEntity);

                                            BatchEntryDetailEntity PrevBankEntity = new BatchEntryDetailEntity();
                                            PrevBankEntity.BankId = Convert.ToInt32(item.PREVBANKID);
                                            PrevBankEntity.Amount = PrevBankEntity.Amount - Convert.ToDecimal(item.AMOUNT);
                                            BatchEntryDetailEntityList.Add(PrevBankEntity);


                                        }
                                    }
                                }

                                if (bankChangeListCC.Count > 0)
                                {
                                    foreach (var item in bankChangeListCC)
                                    {
                                        var RecBankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Find(item.ID);
                                        RecBankChange.BATCHID = tBL_BATCHENTRYMASTER.ID;
                                        RecBankChange.STATUS = 3000;
                                        //item.BATCHID = ;
                                        //item.STATUS = 3000;
                                        if (BatchEntryDetailEntityList.Count > 0)
                                        {
                                            var currentBankEntiy = BatchEntryDetailEntityList.Where(x => x.BankId == item.CURRENTBANKID).FirstOrDefault();
                                            var prevBankEntiy = BatchEntryDetailEntityList.Where(x => x.BankId == item.PREVBANKID).FirstOrDefault();

                                            if (currentBankEntiy.BankId == 0)
                                            {
                                                BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                                CurBankEntity.BankId = Convert.ToInt32(item.CURRENTBANKID);
                                                CurBankEntity.Amount = CurBankEntity.Amount + Convert.ToDecimal(item.AMOUNT);

                                                BatchEntryDetailEntityList.Add(CurBankEntity);
                                            }
                                            else
                                            {
                                                currentBankEntiy.Amount = currentBankEntiy.Amount + Convert.ToDecimal(item.AMOUNT);
                                                BatchEntryDetailEntityList.RemoveAll(w => w.BankId == item.CURRENTBANKID);
                                                BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                                CurBankEntity.BankId = Convert.ToInt32(item.CURRENTBANKID);
                                                CurBankEntity.Amount = currentBankEntiy.Amount;
                                                BatchEntryDetailEntityList.Add(CurBankEntity);
                                            }
                                            if (prevBankEntiy.BankId == 0)
                                            {

                                                BatchEntryDetailEntity PrevBankEntity = new BatchEntryDetailEntity();
                                                PrevBankEntity.BankId = Convert.ToInt32(item.PREVBANKID);
                                                PrevBankEntity.Amount = PrevBankEntity.Amount - Convert.ToDecimal(item.AMOUNT);
                                                BatchEntryDetailEntityList.Add(PrevBankEntity);
                                            }
                                            else
                                            {
                                                prevBankEntiy.Amount = prevBankEntiy.Amount - Convert.ToDecimal(item.AMOUNT);
                                                BatchEntryDetailEntityList.RemoveAll(w => w.BankId == item.PREVBANKID);
                                                BatchEntryDetailEntity PrevBankEntity = new BatchEntryDetailEntity();
                                                PrevBankEntity.BankId = Convert.ToInt32(item.PREVBANKID);
                                                PrevBankEntity.Amount = prevBankEntiy.Amount;
                                                BatchEntryDetailEntityList.Add(PrevBankEntity);
                                            }

                                        }
                                        else
                                        {
                                            BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                            CurBankEntity.BankId = Convert.ToInt32(item.CURRENTBANKID);
                                            CurBankEntity.Amount = CurBankEntity.Amount + Convert.ToDecimal(item.AMOUNT);
                                            BatchEntryDetailEntityList.Add(CurBankEntity);

                                            BatchEntryDetailEntity PrevBankEntity = new BatchEntryDetailEntity();
                                            PrevBankEntity.BankId = Convert.ToInt32(item.PREVBANKID);
                                            PrevBankEntity.Amount = PrevBankEntity.Amount - Convert.ToDecimal(item.AMOUNT);
                                            BatchEntryDetailEntityList.Add(PrevBankEntity);


                                        }
                                    }
                                }

                             

                                if (BatchEntryDetailEntityList.Count > 0)
                                {
                                    foreach (var item in BatchEntryDetailEntityList)
                                    {
                                        var tBL_BATCHENTRYDETAIL = new TBL_BATCHENTRYDETAIL { BATCHTYPE = "BC", BATCHENTRYMASTERID = tBL_BATCHENTRYMASTER.ID, TRANSACTIONBANKID = item.BankId, BATCHNO = BatchNo, AMOUNT = item.Amount, STATUS = 3000, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                        sBRSEntities.TBL_BATCHENTRYDETAIL.Add(tBL_BATCHENTRYDETAIL);
                                    }
                                }
                            }
                            else
                            {
                                TransStatus = "No Data Found";
                                return TransStatus;
                            }
                        }
                        else if (ModeId == 2)
                        {
                            ValueChangeList = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.CREATEDDATETIME < to && x.CREATEDDATETIME > from)).ToList();

                            var ValueChangeListBS = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.RECONCILEGLDETAILID, y => y.ID, (x, y) =>
new
{
   x.ID,
   x.AMOUNT,
   x.ISACTIVE,
   x.CREATEDDATETIME,
   y.TRANSACTIONBANKID,
   y.TRANSACTIONPAYMENTMODE,
   y.TRANSACTIONDATE,
   y.STATEMENTID,
   x.BATCHID,
   x.BATCHREFID,
   x.STATUS,
   VCSTMTID=x.STATEMENTID
}
  )
  .Join(sBRSEntities.TBL_BSUPLOADDETAIL, x => x.VCSTMTID, y => y.ID, (x, y) =>
  new
  {
      x.ID,
      x.AMOUNT,
      x.ISACTIVE,
      x.CREATEDDATETIME,
      x.TRANSACTIONBANKID,
      y.BMSTATUS,
      MCCSTATUS = y.BMSTATUS,
      x.TRANSACTIONPAYMENTMODE,
      x.BATCHID,
      x.STATUS,
      x.VCSTMTID,
      y.BANKMASTERID
  })
  .Where(x => x.ISACTIVE == 1 && x.TRANSACTIONPAYMENTMODE != 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.CREATEDDATETIME < to && x.CREATEDDATETIME > from)).ToList();

                            var ValueChangeListCC = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.RECONCILEGLDETAILID, y => y.ID, (x, y) =>
                  new
                  {
                      x.ID,
                      x.AMOUNT,
                      x.ISACTIVE,
                      y.TRANSACTIONBANKID,
                      x.CREATEDDATETIME,
                      y.TRANSACTIONPAYMENTMODE,
                      y.TRANSACTIONDATE,
                      y.STATEMENTID,
                      x.BATCHID,
                      x.BATCHREFID,
                      x.STATUS,
                      VCSTMTID = x.STATEMENTID
                  }
                   )
                   .Join(sBRSEntities.TBL_MSUPLOADDETAIL, x => x.VCSTMTID, y => y.ID, (x, y) =>
                   new
                   {
                       x.ID,
                       x.AMOUNT,
                       x.ISACTIVE,
                       x.TRANSACTIONBANKID,
                       y.BANKMASTERID,
                       x.CREATEDDATETIME,
                       x.TRANSACTIONPAYMENTMODE,
                       x.TRANSACTIONDATE,
                       BS_TRAN_DATE = y.TRANSACTIONDATE,
                       y.CCUPLOADDTLID,
                       y.STATUS,
                       x.BATCHID,
                       x.BATCHREFID,
                       VCSatatus = x.STATUS,
                       x.VCSTMTID
                       
                   })
                   .Where(x => x.ISACTIVE == 1 && x.TRANSACTIONPAYMENTMODE == 1 && (x.CREATEDDATETIME < to && x.CREATEDDATETIME > from) && (x.BATCHID == null || x.BATCHID == 0))
                   .Join(sBRSEntities.TBL_CCSUPLOADDETAIL, x => x.CCUPLOADDTLID, y => y.ID, (x, y) =>
                   new
                   {
                       x.ID,
                       x.AMOUNT,
                       x.ISACTIVE,
                       x.CREATEDDATETIME,
                       x.TRANSACTIONBANKID,
                       y.BMSTATUS,
                       y.MCCSTATUS,
                       x.TRANSACTIONPAYMENTMODE,
                       x.BATCHID,
                       x.STATUS,
                       x.BANKMASTERID
                   })
                   .Where(x => (x.BMSTATUS == 1000 || x.BMSTATUS == 1035) && (x.MCCSTATUS == 1015 || x.MCCSTATUS == 1030) &&
                       (x.STATUS == (decimal)Status.MBSP1 || x.STATUS == (decimal)Status.MOMCC ||
                       x.STATUS == (decimal)Status.MBSP2 || x.STATUS == (decimal)Status.MWUP1 || x.STATUS == (decimal)Status.MCHQP1 ||
                       x.STATUS == (decimal)Status.MCHQP2 || x.STATUS == (decimal)Status.MCCP2 || x.STATUS == (decimal)Status.MCCP1 ||
                       x.STATUS == (decimal)Status.MCCP3 || x.STATUS == (decimal)Status.TRSMNM || x.STATUS == (decimal)Status.FINMNM ||
                       x.STATUS == (decimal)Status.MCCP4 || x.STATUS == (decimal)Status.MCCP5 || x.STATUS == (decimal)Status.MCCP6 ||
                       x.STATUS == (decimal)Status.MTBPOI || x.STATUS == (decimal)Status.BSMMP1 || x.STATUS == (decimal)Status.BSMMP2 ||
                       x.STATUS == (decimal)Status.CCMMP1 || x.STATUS == (decimal)Status.CCMMP2 || x.STATUS == (decimal)Status.CCMMP3 ||
                       x.STATUS == (decimal)Status.CCMMP4 || x.STATUS == (decimal)Status.CCMMP5 || x.STATUS == (decimal)Status.CCMMP6 ||
                       x.STATUS == (decimal)Status.WUMMP1 || x.STATUS == (decimal)Status.CHMMP1 || x.STATUS == (decimal)Status.CHMMP2 ||
                       x.STATUS == (decimal)Status.CHMMPOI || x.STATUS == (decimal)Status.TRSMFZ || x.STATUS == (decimal)Status.FINMFZ ||
                       x.STATUS == (decimal)Status.MMBSPOI || x.STATUS == (decimal)Status.MMWUPOI || x.STATUS == (decimal)Status.MMCCPOI ||
                       x.STATUS == (decimal)Status.BSMMP3 || x.STATUS == (decimal)Status.BSMMP4 || x.STATUS == (decimal)Status.MBSP3 ||
                       x.STATUS == (decimal)Status.MBSP4 || x.STATUS == (decimal)Status.MWUP2 || x.STATUS == (decimal)Status.WUMMP2 ||
                       x.STATUS == (decimal)Status.TFM || x.STATUS == (decimal)Status.MTBCCPOI ||
                       //Finance Manual Match
                       x.STATUS == (decimal)Status.FFM || x.STATUS == (decimal)Status.FMMBSP1 || x.STATUS == (decimal)Status.FMMBSP2 ||
                       x.STATUS == (decimal)Status.FMMBSP3 || x.STATUS == (decimal)Status.FMMBSP4 || x.STATUS == (decimal)Status.FMMCCP1 ||
                       x.STATUS == (decimal)Status.FMMCCP2 || x.STATUS == (decimal)Status.FMMCCP3 || x.STATUS == (decimal)Status.FMMCCP4 ||
                       x.STATUS == (decimal)Status.FMMCCP5 || x.STATUS == (decimal)Status.FMMCCP6 || x.STATUS == (decimal)Status.FMMCHP1 ||
                       x.STATUS == (decimal)Status.FMMCHP2 || x.STATUS == (decimal)Status.FMMWUP1 || x.STATUS == (decimal)Status.FMMWUP2 ||
                       x.STATUS == (decimal)Status.FMMBSPOI || x.STATUS == (decimal)Status.FMMCCPOI || x.STATUS == (decimal)Status.FMMCHPOI ||
                       x.STATUS == (decimal)Status.FMMWUPOI
                       ))
                   .ToList();



                            if (ValueChangeListCC.Count > 0 || ValueChangeListBS.Count > 0)
                            {
                                var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();
                                var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "VCC").FirstOrDefault();
                              //  BatchNo = "VC" + DateTime.Now.Year + DateTime.Now.Month + tBL_SERIALSEQUENCE.SEQUENCE;
                                BatchNo = $"VCN{DateTime.Now:yyyyMM}{tBL_SERIALSEQUENCE.SEQUENCE}";
                                tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "VC", TRANSACTIONBANKID = 0, BATCHNO = BatchNo, AMOUNT = 0, STATUS = 3000, NOTE = note, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = stDate, TODATE = endDate };

                                sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                                tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                sBRSEntities.SaveChanges();
                                if (ValueChangeListBS.Count > 0)
                                {
                                    foreach (var item in ValueChangeListBS)
                                    {
                                        var RecValueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Find(item.ID);
                                        RecValueChange.BATCHID = tBL_BATCHENTRYMASTER.ID;
                                        RecValueChange.STATUS = 3000;
                                        //item.BATCHID = tBL_BATCHENTRYMASTER.ID;
                                        //item.STATUS = 3000;
                                        if (BatchEntryDetailEntityList.Count > 0)
                                        {
                                            var bankEntiy = BatchEntryDetailEntityList.Where(x => x.BankId == item.BANKMASTERID).FirstOrDefault();


                                            if (bankEntiy.BankId == 0)
                                            {
                                                BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                                CurBankEntity.BankId = Convert.ToInt32(item.BANKMASTERID);
                                                CurBankEntity.Amount = CurBankEntity.Amount + Convert.ToDecimal(item.AMOUNT);
                                                BatchEntryDetailEntityList.Add(CurBankEntity);
                                            }
                                            else
                                            {
                                                bankEntiy.Amount = bankEntiy.Amount + Convert.ToDecimal(item.AMOUNT);
                                                BatchEntryDetailEntityList.RemoveAll(w => w.BankId == item.BANKMASTERID);
                                                BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                                CurBankEntity.BankId = Convert.ToInt32(item.BANKMASTERID);
                                                CurBankEntity.Amount = bankEntiy.Amount;
                                                BatchEntryDetailEntityList.Add(CurBankEntity);
                                            }

                                        }
                                        else
                                        {
                                            BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                            CurBankEntity.BankId = Convert.ToInt32(item.BANKMASTERID);
                                            CurBankEntity.Amount = CurBankEntity.Amount + Convert.ToDecimal(item.AMOUNT);
                                            BatchEntryDetailEntityList.Add(CurBankEntity);
                                        }
                                    }
                                }

                                if (ValueChangeListCC.Count > 0)
                                {
                                    foreach (var item in ValueChangeListCC)
                                    {

                                        var RecValueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Find(item.ID);
                                        RecValueChange.BATCHID = tBL_BATCHENTRYMASTER.ID;
                                        RecValueChange.STATUS = 3000;
                                        //item.BATCHID = tBL_BATCHENTRYMASTER.ID;
                                        //item.STATUS = 3000;
                                        if (BatchEntryDetailEntityList.Count > 0)
                                        {
                                            var bankEntiy = BatchEntryDetailEntityList.Where(x => x.BankId == item.BANKMASTERID).FirstOrDefault();


                                            if (bankEntiy.BankId == 0)
                                            {
                                                BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                                CurBankEntity.BankId = Convert.ToInt32(item.BANKMASTERID);
                                                CurBankEntity.Amount = CurBankEntity.Amount + Convert.ToDecimal(item.AMOUNT);
                                                BatchEntryDetailEntityList.Add(CurBankEntity);
                                            }
                                            else
                                            {
                                                bankEntiy.Amount = bankEntiy.Amount + Convert.ToDecimal(item.AMOUNT);
                                                BatchEntryDetailEntityList.RemoveAll(w => w.BankId == item.BANKMASTERID);
                                                BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                                CurBankEntity.BankId = Convert.ToInt32(item.BANKMASTERID);
                                                CurBankEntity.Amount = bankEntiy.Amount;
                                                BatchEntryDetailEntityList.Add(CurBankEntity);
                                            }

                                        }
                                        else
                                        {
                                            BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                            CurBankEntity.BankId = Convert.ToInt32(item.BANKMASTERID);
                                            CurBankEntity.Amount = CurBankEntity.Amount + Convert.ToDecimal(item.AMOUNT);
                                            BatchEntryDetailEntityList.Add(CurBankEntity);
                                        }
                                    }
                                }

                                if (BatchEntryDetailEntityList.Count > 0)
                                {
                                    foreach (var item in BatchEntryDetailEntityList)
                                    {
                                        var tBL_BATCHENTRYDETAIL = new TBL_BATCHENTRYDETAIL { BATCHTYPE = "VC", BATCHENTRYMASTERID = tBL_BATCHENTRYMASTER.ID, TRANSACTIONBANKID = item.BankId, BATCHNO = BatchNo, AMOUNT = item.Amount, STATUS = 3000, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };

                                        sBRSEntities.TBL_BATCHENTRYDETAIL.Add(tBL_BATCHENTRYDETAIL);
                                    }
                                }
                            }
                            else
                            {
                                TransStatus = "No Data Found";
                                return TransStatus;
                            }
                        }
                        else if (ModeId == 3)
                        {
                            CCComissionList = sBRSEntities.TBL_MSUPLOADDETAIL.Join(sBRSEntities.TBL_CCSUPLOADDETAIL, x => x.CCUPLOADDTLID, y => y.ID, (x, y) =>
                   new
                   {
                       y.ID,
                       y.BMSTATUS,
                       y.MCCSTATUS,
                       x.COMMISIONAMOUNT,
                       x.ISACTIVE,
                       y.POSTDATE,
                       y.BATCHID,
                       y.BANKMASTERID,
                       mcStatus = x.MCCSTATUS,
                       x.STATUS

                   }).Where(x => x.ISACTIVE == 1 && x.POSTDATE <= endDate && x.POSTDATE >= stDate && (x.mcStatus == 1015 || x.mcStatus == 1030) && (x.BMSTATUS == 1000 || x.BMSTATUS == 1035) && (x.BATCHID == null || x.BATCHID == 0) && (x.MCCSTATUS == 1015 || x.MCCSTATUS == 1030)).AsEnumerable();



                            if (CCComissionList.Count() > 0)
                            {
                                var count = CCComissionList.Count();
                                var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();
                                var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "CCC").FirstOrDefault();
                              //  BatchNo = "CC" + DateTime.Now.Year + DateTime.Now.Month + tBL_SERIALSEQUENCE.SEQUENCE;
                                BatchNo = $"CCN{DateTime.Now:yyyyMM}{tBL_SERIALSEQUENCE.SEQUENCE}";
                                tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "CC", TRANSACTIONBANKID = 0, BATCHNO = BatchNo, AMOUNT = 0, STATUS = 3000, NOTE = note, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = stDate, TODATE = endDate };

                                sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                                tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                sBRSEntities.SaveChanges();
                                foreach (var item in CCComissionList.ToList())
                                {
                                    var bank = item.GetType().GetProperty("BANKMASTERID");
                                    var ccAmount = item.GetType().GetProperty("COMMISIONAMOUNT");
                                    var bankId = (Decimal)(bank.GetValue(item, null));
                                    var ComAmount = (Decimal)(ccAmount.GetValue(item, null));

                                    var itemId = item.GetType().GetProperty("ID");
                                    var itemid = (Decimal)(itemId.GetValue(item, null));

                                    var msItem = sBRSEntities.TBL_CCSUPLOADDETAIL.Find(itemid);
                                    if (msItem != null)
                                    {
                                        msItem.BATCHID = tBL_BATCHENTRYMASTER.ID;
                                    }


                                    if (BatchEntryDetailEntityList.Count > 0)
                                    {

                                        var bankEntiy = BatchEntryDetailEntityList.Where(x => x.BankId == bankId).FirstOrDefault();

                                        if (bankEntiy.BankId == 0)
                                        {
                                            BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                            CurBankEntity.BankId = Convert.ToInt32(bankId);
                                            CurBankEntity.Amount = CurBankEntity.Amount + Convert.ToDecimal(ComAmount);

                                            BatchEntryDetailEntityList.Add(CurBankEntity);
                                        }
                                        else
                                        {
                                            bankEntiy.Amount = bankEntiy.Amount + Convert.ToDecimal(ComAmount);
                                            BatchEntryDetailEntityList.RemoveAll(w => w.BankId == bankId);
                                            BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                            CurBankEntity.BankId = Convert.ToInt32(bankId);
                                            CurBankEntity.Amount = bankEntiy.Amount;
                                            BatchEntryDetailEntityList.Add(CurBankEntity);
                                        }

                                    }
                                    else
                                    {
                                        BatchEntryDetailEntity CurBankEntity = new BatchEntryDetailEntity();
                                        CurBankEntity.BankId = Convert.ToInt32(bankId);
                                        CurBankEntity.Amount = CurBankEntity.Amount + Convert.ToDecimal(ComAmount);
                                        BatchEntryDetailEntityList.Add(CurBankEntity);
                                    }
                                }
                                if (BatchEntryDetailEntityList.Count > 0)
                                {
                                    foreach (var item in BatchEntryDetailEntityList)
                                    {
                                        var tBL_BATCHENTRYDETAIL = new TBL_BATCHENTRYDETAIL { BATCHTYPE = "CC", BATCHENTRYMASTERID = tBL_BATCHENTRYMASTER.ID, TRANSACTIONBANKID = item.BankId, BATCHNO = BatchNo, AMOUNT = item.Amount * -1, STATUS = 3000, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                        sBRSEntities.TBL_BATCHENTRYDETAIL.Add(tBL_BATCHENTRYDETAIL);
                                    }
                                }
                            }
                            else
                            {
                                TransStatus = "No Data Found";
                                return TransStatus;
                            }
                        }
                        TransStatus = BatchNo;
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return TransStatus;
                    }
                    catch (Exception ex)
                    {
                        TransStatus = "Error";
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "GenerateBatchCtrlLogic", "ProcessBatch-Transaction");
                        transaction.Rollback();
                        return TransStatus;
                    }

                }
            }
            catch (Exception ex)
            {
                TransStatus = "Error";
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controller", ex, "GenerateBatchCtrlLogic", "ProcessBatch");
                return TransStatus;
            }
        }

      



        public struct BatchEntryDetailEntity
        {
            public int BankId { get; set; }
            public decimal Amount { get; set; }
        }

        public struct TransactionStatementEntity
        {
            public int ID { get; set; }
            public int BtchMasterID { get; set; }
            public bool IsSelected { get; set; }
            public string CreatedDate { get; set; }
            public string FromDate { get; set; }
            public string ToDate { get; set; }
            public string BatchNo { get; set; }
            public string BankName { get; set; }
            public decimal Amount { get; set; }
            public int BankId { get; set; }
            public bool Success { get; set; }
        }

        public struct ExportEntity
        {
            public string BatchNo { get; set; }
            public string BankName { get; set; }
            public decimal Amount { get; set; }
        }
    }
}

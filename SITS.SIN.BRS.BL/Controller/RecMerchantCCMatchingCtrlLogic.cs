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
    public class RecMerchantCCMatchingCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BANKMASTER> GetBankMasterList()
        {
            var tbl_BANKMASTERList = new List<TBL_BANKMASTER>();

            try
            {
                tbl_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();

                return tbl_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecMerchantCCMatchingCtrlLogic", "GetBankMasterList");
                return tbl_BANKMASTERList;
            }
        }

        public List<MerchantCCTnxMatchUnmatch> GetRecMatchUnmatchTransactions(int bankID, DateTime? reconcileFromDate, DateTime? reconcileToDate, int MatchStatus, string currentUser)
        {
            List<MerchantCCTnxMatchUnmatch> listRecMatchUnmatch = new List<MerchantCCTnxMatchUnmatch>();
            List<MerchantCCTnxMatchUnmatch> listTnxMatchUnMatch = new List<MerchantCCTnxMatchUnmatch>();
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    if (MatchStatus == 1)
                    {

                        var tempRecMatchUnmatch = sBRSEntities.TBL_MERCHANTCCSTATEMENT
                        .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.POSTDATE >= reconcileFromDate && z.POSTDATE <= reconcileToDate) && (z.STATUS == 1015 || z.STATUS == 1030) && z.BANKMASTERID == bankID && (z.RESERVEDBY == currentUser || z.RESERVEDBY == null)).OrderBy(z => z.POSTDATE).ToList();
                        listTnxMatchUnMatch = GetOrderedList(tempRecMatchUnmatch);
                        listRecMatchUnmatch.AddRange(listTnxMatchUnMatch.Select(item => new MerchantCCTnxMatchUnmatch
                        {
                            TblMerchantCCStatement = item.TblMerchantCCStatement,
                            TblMerchantStatement = item.TblMerchantStatement,
                            IsSelected = false,
                        }));
                    }
                    else if (MatchStatus == 2)
                    {
                        var tempRecMatchUnmatch = sBRSEntities.TBL_MERCHANTCCSTATEMENT
                         .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.POSTDATE >= reconcileFromDate && z.POSTDATE <= reconcileToDate) && (z.STATUS == 1020 || z.STATUS == 1025) && z.BANKMASTERID == bankID && (z.RESERVEDBY == currentUser || z.RESERVEDBY == null)).OrderBy(z => z.POSTDATE).ToList();
                        listTnxMatchUnMatch = GetOrderedList(tempRecMatchUnmatch);
                        listRecMatchUnmatch.AddRange(listTnxMatchUnMatch.Select(item => new MerchantCCTnxMatchUnmatch
                        {
                            TblMerchantCCStatement = item.TblMerchantCCStatement,
                            TblMerchantStatement = item.TblMerchantStatement,
                            IsSelected = false,
                        }));
                    }
                    else if (MatchStatus == 3)
                    {
                        var tempRecMatchUnmatch = sBRSEntities.TBL_MERCHANTCCSTATEMENT
                         .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.POSTDATE >= reconcileFromDate && z.POSTDATE <= reconcileToDate) && (z.STATUS == 1020 || z.STATUS == 1015 || z.STATUS == 1025 || z.STATUS == 1030) && z.BANKMASTERID == bankID && (z.RESERVEDBY == currentUser || z.RESERVEDBY == null)).OrderBy(z => z.POSTDATE).ToList();
                        listTnxMatchUnMatch = GetOrderedList(tempRecMatchUnmatch);
                        listRecMatchUnmatch.AddRange(listTnxMatchUnMatch.Select(item => new MerchantCCTnxMatchUnmatch
                        {
                            TblMerchantCCStatement = item.TblMerchantCCStatement,
                            TblMerchantStatement = item.TblMerchantStatement,
                            IsSelected = false,
                        }));
                    }
                    if (listRecMatchUnmatch.Any())
                    {
                        foreach (var itemReserved in listRecMatchUnmatch)
                        {
                            var MCC = sBRSEntities.TBL_MERCHANTCCSTATEMENT.Find(itemReserved.TblMerchantCCStatement.MCCId);
                            MCC.RESERVEDBY = currentUser;
                            MCC.RESSTATUS = 1;
                        }
                    }
                    sBRSEntities.SaveChanges();
                    transaction.Commit();

                }
                catch (Exception ex)
                {
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecMerchantCCMatchingCtrlLogic", "GetRecMatchUnmatchTransactions");
                    transaction.Rollback();
                    return listRecMatchUnmatch;
                }
            }
            return listRecMatchUnmatch;
        }

        public bool ClearReservation(string currentUser)
        {
            try
            {
                var AllReserveList = sBRSEntities.TBL_MERCHANTCCSTATEMENT.Where(x => x.ISACTIVE == 1 && x.RESERVEDBY == currentUser && x.RESSTATUS == 1).ToList();

                if (AllReserveList != null)
                {
                    if (AllReserveList.Count > 0)
                    {
                        foreach (var Ritem in AllReserveList)
                        {
                            Ritem.RESSTATUS = 0;
                            Ritem.RESERVEDBY = null;
                        }
                    }
                }
                sBRSEntities.SaveChanges();

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecMerchantCCMatchingCtrlLogic", "ClearReservation");
                return false;
            }
            return true;
        }
        public bool IsOngoingMerchantMatching(int bankID)
        {
            var success = false;

            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    var tbl_serialSeq = sBRSEntities.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.PREFIX == "MMC" && x.SEQUENCE == bankID);
                    if (tbl_serialSeq != null)
                    {
                        if (tbl_serialSeq.CURMONTH == 1)
                        {
                            success = false;
                        }
                        else
                        {
                            tbl_serialSeq.CURMONTH = 1;
                            success = true;
                        }
                    }
                    else
                    {
                        var tBL_SERIALSEQUENCE = new TBL_SERIALSEQUENCE
                        {
                            TYPE = "MerchantMatching",
                            PREFIX = "MMC",
                            SEQUENCE = bankID,
                            CURMONTH = 1
                        };
                        sBRSEntities.TBL_SERIALSEQUENCE.Add(tBL_SERIALSEQUENCE);
                        success = true;
                    }
                    sBRSEntities.SaveChanges();
                    transaction.Commit();
                    
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    success = false;
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecMerchantCCMatchingCtrlLogic", "IsOngoingMerchantMatching");
                }

            }

            return success;
        }
        public bool ManualUpdateTransactions(int bankID,List<MerchantCCTnxMatchUnmatch> listTnxUnmatch, string currentUser, string currentLocation)
        {
            var success = false;
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    //--Manual UnMatch------------------------------------------
                    var listManualUnmatch = listTnxUnmatch.Where(x => x.TblMerchantCCStatement.MatchStatus == 1025 && x.TblMerchantCCStatement.ManualUnMatchStatus == 1).ToList();
                    foreach (var item in listManualUnmatch)
                    {
                        var CCStatementUPloadDtl = sBRSEntities.TBL_CCSUPLOADDETAIL.Find(item.TblMerchantCCStatement.CCId);
                        if (CCStatementUPloadDtl != null)
                        {
                            if ((CCStatementUPloadDtl.MCCSTATUS == 1015 || CCStatementUPloadDtl.MCCSTATUS == 1030) && (CCStatementUPloadDtl.BMSTATUS == 1000 || CCStatementUPloadDtl.BMSTATUS == 1035))
                            {
                                var bsId = 0;
                                var msId = 0;
                                var Bsdetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.CCUPLOADDETAILID == CCStatementUPloadDtl.ID && (x.BMSTATUS == 1000 || x.BMSTATUS == 1035));
                                if (Bsdetail != null)
                                {

                                    bsId = Convert.ToInt32(Bsdetail.ID);

                                }

                                var msDetail = sBRSEntities.TBL_MSUPLOADDETAIL
 .Where(x => x.ISACTIVE == 1
             && x.CCUPLOADDTLID == CCStatementUPloadDtl.ID
             && (x.MCCSTATUS == 1015 || x.MCCSTATUS == 1030))
 .OrderByDescending(x => x.TRANSACTIONDATE)
 .FirstOrDefault();

                                if (msDetail != null)
                                {
                                    msId = Convert.ToInt32(msDetail.ID);
                                }


                                var tBL_MSUPLOADDETAILList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.CCUPLOADDTLID == CCStatementUPloadDtl.ID).ToList();

                                if (tBL_MSUPLOADDETAILList.Count > 0)
                                {
                                    foreach (var MsItem in tBL_MSUPLOADDETAILList)
                                    {
                                        var tblRecItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.TRANSACTIONPAYMENTMODE == 1 && x.STATEMENTID == MsItem.ID && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 85 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705));
                                        if (tblRecItem != null)
                                        {
                                            var BankChangeBatch = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == tblRecItem.ID && x.BATCHID != null && x.BATCHID != 0 && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                            if (BankChangeBatch != null && (CCStatementUPloadDtl.BMSTATUS == 1000 || CCStatementUPloadDtl.BMSTATUS == 1035))
                                            {

                                                decimal cahangeAmount = 0;

                                                cahangeAmount = Convert.ToDecimal(BankChangeBatch.AMOUNT) * -1;

                                                var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = BankChangeBatch.RECONCILEGLDETAILID, PREVBANKID = BankChangeBatch.PREVBANKID, CURRENTBANKID = BankChangeBatch.CURRENTBANKID, AMOUNT = cahangeAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, BATCHREFID = BankChangeBatch.BATCHID, STATEMENTID = MsItem.ID, BSMSID = bsId, CCID = CCStatementUPloadDtl.ID };
                                                sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);

                                            }

                                            var ValueChangeBatch = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == tblRecItem.ID && x.BATCHID != null && x.BATCHID != 0 && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                            if (ValueChangeBatch != null)
                                            {

                                                decimal cahangeAmount = 0;

                                                cahangeAmount = Convert.ToDecimal(ValueChangeBatch.AMOUNT) * -1;


                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ValueChangeBatch.RECONCILEGLDETAILID, AMOUNT = cahangeAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, BATCHREFID = ValueChangeBatch.BATCHID, STATEMENTID = MsItem.ID, BSMSID = bsId, CCID = CCStatementUPloadDtl.ID };
                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                            }
                                        }
                                    }
                                }
                                if (CCStatementUPloadDtl.BATCHID != null && CCStatementUPloadDtl.BATCHID != 0)
                                {
                                    //var ccrBatch = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.BATCHTYPE == "CC" && x.NOTE == "CCR" && x.REFERENCEID == CCStatementUPloadDtl.ID && x.REFBATCHID == CCStatementUPloadDtl.BATCHID);
                                    //if (ccrBatch == null)
                                    //{
                                    var comAmount = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.CCUPLOADDTLID == CCStatementUPloadDtl.ID && (x.MCCSTATUS == 1015 || x.MCCSTATUS == 1030)).Sum(x => x.COMMISIONAMOUNT);
                                    var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();
                                    var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "CCR").FirstOrDefault();
                                    var BatchNo = "CR" + DateTime.Now.Year + DateTime.Now.Month + tBL_SERIALSEQUENCE.SEQUENCE;

                                    tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "CC", TRANSACTIONBANKID = CCStatementUPloadDtl.BANKMASTERID, BATCHNO = BatchNo, AMOUNT = comAmount, STATUS = 3000, NOTE = "CCR", CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = DateTime.Now, TODATE = DateTime.Now, REFERENCEID = CCStatementUPloadDtl.ID, REFBATCHID = CCStatementUPloadDtl.BATCHID };

                                    sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                                    tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                    sBRSEntities.SaveChanges();

                                    var tBL_BATCHENTRYDETAIL = new TBL_BATCHENTRYDETAIL { BATCHTYPE = "CC", BATCHENTRYMASTERID = tBL_BATCHENTRYMASTER.ID, TRANSACTIONBANKID = CCStatementUPloadDtl.BANKMASTERID, BATCHNO = BatchNo, AMOUNT = comAmount, STATUS = 3000, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                    sBRSEntities.TBL_BATCHENTRYDETAIL.Add(tBL_BATCHENTRYDETAIL);
                                    // }
                                }

                            }


                            if (item.TblMerchantCCStatement.MatchStatus == 1025)
                            {
                                CCStatementUPloadDtl.MCCSTATUS = 1025;
                                CCStatementUPloadDtl.MODIFIEDBY = currentUser;
                                CCStatementUPloadDtl.MODIFIEDDATETIME = DateTime.Now;
                                CCStatementUPloadDtl.MODIFIEDLOCATION = currentLocation;
                                sBRSEntities.SaveChanges();
                            }
                        }
                        var MerchantStatementUPloadDtl = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.CCUPLOADDTLID == item.TblMerchantCCStatement.CCId).ToList();
                        if (MerchantStatementUPloadDtl != null)
                        {
                            foreach (var itemMerchant in MerchantStatementUPloadDtl)
                            {
                                if (item.TblMerchantCCStatement.MatchStatus == 1025)
                                {
                                    itemMerchant.MCCSTATUS = 1025;
                                    itemMerchant.MODIFIEDBY = currentUser;
                                    itemMerchant.MODIFIEDDATETIME = DateTime.Now;
                                    itemMerchant.MODIFIEDLOCATION = currentLocation;
                                    sBRSEntities.SaveChanges();
                                }
                            }

                        }

                        var CreditCardMerchantList = sBRSEntities.TBL_MERCHANTCCSTATEMENT.Find(item.TblMerchantCCStatement.MCCId);
                        if (CreditCardMerchantList != null)
                        {
                            if (item.TblMerchantCCStatement.MatchStatus == 1025)
                            {
                                CreditCardMerchantList.STATUS = 1025;
                                CreditCardMerchantList.MODIFIEDBY = currentUser;
                                CreditCardMerchantList.MODIFIEDDATETIME = DateTime.Now;
                                CreditCardMerchantList.MODIFIEDLOCATION = currentLocation;
                                sBRSEntities.SaveChanges();
                            }
                        }
                    }
                    //------------------Manual Match-----------------------
                    var listManualMatch = listTnxUnmatch.Where(x => x.TblMerchantCCStatement.MatchStatus == 1030 && x.TblMerchantCCStatement.ManualUnMatchStatus == 2).ToList();
                    foreach (var item in listManualMatch)
                    {
                        var CCStatementUPloadDtl = sBRSEntities.TBL_CCSUPLOADDETAIL.Find(item.TblMerchantCCStatement.CCId);
                        if (CCStatementUPloadDtl != null)
                        {
                            if (item.TblMerchantCCStatement.MatchStatus == 1030)
                            {

                                var BatchRev = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.NOTE == "CCR" && x.REFERENCEID == CCStatementUPloadDtl.ID);

                                var BatchRevMatch = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.NOTE == "CCM" && x.REFERENCEID == CCStatementUPloadDtl.ID);


                                var BSdetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.CCUPLOADDETAILID == CCStatementUPloadDtl.ID && (x.BMSTATUS == 1000 || x.BMSTATUS == 1035));
                                //if (BatchRev != null && BSdetail != null && BatchRevMatch == null) previous

                                if (BatchRev != null && BSdetail != null)
                                {
                                    var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();
                                    var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "CCM").FirstOrDefault();
                                    var BatchNo = "CM" + DateTime.Now.Year + DateTime.Now.Month + tBL_SERIALSEQUENCE.SEQUENCE;

                                    tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "CC", TRANSACTIONBANKID = CCStatementUPloadDtl.BANKMASTERID, BATCHNO = BatchNo, AMOUNT = BatchRev.AMOUNT * -1, STATUS = 3000, NOTE = "CCM", CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = DateTime.Now, TODATE = DateTime.Now, REFERENCEID = CCStatementUPloadDtl.ID, REFBATCHID = BatchRev.REFBATCHID };

                                    sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                                    tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                    sBRSEntities.SaveChanges();

                                    var tBL_BATCHENTRYDETAIL = new TBL_BATCHENTRYDETAIL { BATCHTYPE = "CC", BATCHENTRYMASTERID = tBL_BATCHENTRYMASTER.ID, TRANSACTIONBANKID = CCStatementUPloadDtl.BANKMASTERID, BATCHNO = BatchNo, AMOUNT = BatchRev.AMOUNT * -1, STATUS = 3000, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                    sBRSEntities.TBL_BATCHENTRYDETAIL.Add(tBL_BATCHENTRYDETAIL);
                                }
                                CCStatementUPloadDtl.MCCSTATUS = 1030;
                                CCStatementUPloadDtl.MODIFIEDBY = currentUser;
                                CCStatementUPloadDtl.MODIFIEDDATETIME = DateTime.Now;
                                CCStatementUPloadDtl.MODIFIEDLOCATION = currentLocation;

                            }

                            foreach (var msItem in item.TblMerchantStatement)
                            {
                                var MerchantStatementUPloadDtl = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == msItem.MId);
                                if (MerchantStatementUPloadDtl != null)
                                {
                                    if (CCStatementUPloadDtl.BMSTATUS == 1000 || CCStatementUPloadDtl.BMSTATUS == 1035)
                                    {
                                        var recDetai = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.STATEMENTID == MerchantStatementUPloadDtl.ID && x.TRANSACTIONPAYMENTMODE == 1 && (x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 510 || x.STATUS == 625));
                                        if (recDetai != null)
                                        {
                                            var bankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.RECONCILEGLDETAILID == recDetai.ID && (x.BATCHID != 0 && x.BATCHID != null) && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                            if (bankChange != null)
                                            {
                                                var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = bankChange.RECONCILEGLDETAILID, PREVBANKID = bankChange.PREVBANKID, CURRENTBANKID = bankChange.CURRENTBANKID, AMOUNT = bankChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MerchantStatementUPloadDtl.ID, BATCHREFID = bankChange.BATCHID };
                                                sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                            }

                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == recDetai.ID && (x.BATCHID != 0 && x.BATCHID != null) && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                            if (valueChange != null)
                                            {
                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = recDetai.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MerchantStatementUPloadDtl.ID, BATCHREFID = valueChange.BATCHID };
                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                            }
                                        }
                                        MerchantStatementUPloadDtl.MCCSTATUS = 1030;
                                        MerchantStatementUPloadDtl.MODIFIEDBY = currentUser;
                                        MerchantStatementUPloadDtl.MODIFIEDDATETIME = DateTime.Now;
                                        MerchantStatementUPloadDtl.MODIFIEDLOCATION = currentLocation;
                                        MerchantStatementUPloadDtl.CCUPLOADDTLID = CCStatementUPloadDtl.ID;
                                    }
                                    else
                                    {
                                        MerchantStatementUPloadDtl.MCCSTATUS = 1030;
                                        MerchantStatementUPloadDtl.MODIFIEDBY = currentUser;
                                        MerchantStatementUPloadDtl.MODIFIEDDATETIME = DateTime.Now;
                                        MerchantStatementUPloadDtl.MODIFIEDLOCATION = currentLocation;
                                        MerchantStatementUPloadDtl.CCUPLOADDTLID = CCStatementUPloadDtl.ID;
                                    }

                                }
                            }


                            var CreditCardMerchantList = sBRSEntities.TBL_MERCHANTCCSTATEMENT.Find(item.TblMerchantCCStatement.MCCId);
                            if (CreditCardMerchantList != null)
                            {
                                if (item.TblMerchantCCStatement.MatchStatus == 1030)
                                {
                                    CreditCardMerchantList.STATUS = 1030;
                                    CreditCardMerchantList.MODIFIEDBY = currentUser;
                                    CreditCardMerchantList.MODIFIEDDATETIME = DateTime.Now;
                                    CreditCardMerchantList.MODIFIEDLOCATION = currentLocation;

                                }
                            }
                        }





                    }
                    var tbl_seriaeq = sBRSEntities.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.PREFIX == "MMC" && x.SEQUENCE == bankID);
                    if (tbl_seriaeq != null)
                    {
                        tbl_seriaeq.CURMONTH = 0;
                    }
                    sBRSEntities.SaveChanges();
                    transaction.Commit();
                    success = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    var tbl_seriaeq = sBRSEntities.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.PREFIX == "MMC" && x.SEQUENCE == bankID);
                    if (tbl_seriaeq != null)
                    {
                        tbl_seriaeq.CURMONTH = 0;
                    }
                    sBRSEntities.SaveChanges();
                    success = false;
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchStatementCtrlLogic", "ManualUpdateTransactions");
                }
            }
            return success;
        }
        public List<MerchantCCTnxMatchUnmatch> GetOrderedList(List<TBL_MERCHANTCCSTATEMENT> listMerchanCC)
        {
            List<MerchantCCTnxMatchUnmatch> listRecMCCMatchUnmatch = new List<MerchantCCTnxMatchUnmatch>();
            List<TBL_MSUPLOADDETAIL> listMSUpload = new List<TBL_MSUPLOADDETAIL>();

            try
            {
                foreach (var itemMCC in listMerchanCC)
                {
                    MerchantCCTnxMatchUnmatch tempTnxMatchUnmatch = new MerchantCCTnxMatchUnmatch();
                    tblMerchantCCStatement tempMerchantCCStatement = new tblMerchantCCStatement();
                    listMSUpload = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.CCUPLOADDTLID == itemMCC.CCUPLOADDETAILID && x.MCCSTATUS != 1025).ToList();
                    if (listMSUpload.Count > 0)
                    {
                        List<tblMerchantStatement> listMerchantStmt = new List<tblMerchantStatement>();
                        foreach (var itemMS in listMSUpload)
                        {
                            tblMerchantStatement tempMerchantStmt = new tblMerchantStatement();
                            tempMerchantStmt.MId = Convert.ToInt32(itemMS.ID);
                            tempMerchantStmt.MCC_ID = Convert.ToInt32(itemMCC.ID);
                            tempMerchantStmt.MerchantTnxDate = Convert.ToDateTime(itemMS.POSTDATE.ToString());
                            tempMerchantStmt.MerchantID = itemMS.MERCHANTID.ToString();
                            if (!string.IsNullOrEmpty(itemMS.REMARKS))
                                tempMerchantStmt.Note = itemMS.REMARKS.ToString();
                            else
                                tempMerchantStmt.Note = string.Empty;
                            tempMerchantStmt.MerchantAmount = Convert.ToDecimal(itemMS.NETAMOUNT.ToString());
                            tempMerchantStmt.MCCMatchStatus = Convert.ToInt32(itemMS.MCCSTATUS);
                            tempMerchantStmt.IsSuggestSelected = false;
                            listMerchantStmt.Add(tempMerchantStmt);
                        }
                        tempTnxMatchUnmatch.TblMerchantStatement = listMerchantStmt;
                        tempTnxMatchUnmatch.TblMerchantUmatchedStatement = null;
                        listMerchantStmt = null;
                        tempMerchantCCStatement.MCCId = Convert.ToInt32(itemMCC.ID);
                        tempMerchantCCStatement.CCId = Convert.ToInt32(itemMCC.CCUPLOADDETAILID.ToString());
                        tempMerchantCCStatement.CCTnxDate = Convert.ToDateTime(itemMCC.POSTDATE.ToString());
                        if (!string.IsNullOrEmpty(itemMCC.REMARK1))
                            tempMerchantCCStatement.CC_Remarks = itemMCC.REMARK1.ToString();
                        else
                            tempMerchantCCStatement.CC_Remarks = string.Empty;

                        tempMerchantCCStatement.CCAmount = Convert.ToDecimal(itemMCC.AMOUNT.ToString());
                        tempMerchantCCStatement.CCMerchantID = itemMCC.MERCHANTID;
                        tempMerchantCCStatement.DisplayStatus = 1;
                        tempMerchantCCStatement.CCTnxDateStr = tempMerchantCCStatement.CCTnxDate.ToShortDateString();
                        tempMerchantCCStatement.CCAmountStr = tempMerchantCCStatement.CCAmount.ToString();
                        tempMerchantCCStatement.MatchStatus = Convert.ToInt32(itemMCC.STATUS);
                        tempMerchantCCStatement.BankMasterID = Convert.ToInt32(itemMCC.BANKMASTERID);
                        tempMerchantCCStatement.ManualUnMatchStatus = 0;
                        tempTnxMatchUnmatch.TblMerchantCCStatement = tempMerchantCCStatement;
                        listRecMCCMatchUnmatch.Add(tempTnxMatchUnmatch);
                    }
                    else
                    {
                        tempTnxMatchUnmatch.TblMerchantStatement = null;
                        tempMerchantCCStatement.MCCId = Convert.ToInt32(itemMCC.ID);
                        tempMerchantCCStatement.CCId = Convert.ToInt32(itemMCC.CCUPLOADDETAILID.ToString());
                        tempMerchantCCStatement.CCTnxDate = Convert.ToDateTime(itemMCC.POSTDATE.ToString());
                        if (!string.IsNullOrEmpty(itemMCC.REMARK1))
                            tempMerchantCCStatement.CC_Remarks = itemMCC.REMARK1.ToString();
                        else
                            tempMerchantCCStatement.CC_Remarks = string.Empty;

                        tempMerchantCCStatement.CCAmount = Convert.ToDecimal(itemMCC.AMOUNT.ToString());
                        tempMerchantCCStatement.CCMerchantID = itemMCC.MERCHANTID;
                        tempMerchantCCStatement.DisplayStatus = 1;
                        tempMerchantCCStatement.CCTnxDateStr = tempMerchantCCStatement.CCTnxDate.ToShortDateString();
                        tempMerchantCCStatement.CCAmountStr = tempMerchantCCStatement.CCAmount.ToString();
                        tempMerchantCCStatement.MatchStatus = Convert.ToInt32(itemMCC.STATUS);
                        tempMerchantCCStatement.BankMasterID = Convert.ToInt32(itemMCC.BANKMASTERID);
                        tempMerchantCCStatement.ManualUnMatchStatus = 0;
                        tempTnxMatchUnmatch.TblMerchantCCStatement = tempMerchantCCStatement;
                        listRecMCCMatchUnmatch.Add(tempTnxMatchUnmatch);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecMerchantCCMatchingCtrlLogic", "GetOrderedList");
                return listRecMCCMatchUnmatch;
            }
            return listRecMCCMatchUnmatch;
        }

        public List<SugesstedMerchantCCTnxList> GetSuggestedTransList(string documentNo, int bankID, int index, int MCCID)
        {
            List<SugesstedMerchantCCTnxList> listSugessted_MatchUnmatch = new List<SugesstedMerchantCCTnxList>();
            var MCCUploadList = new List<TBL_MSUPLOADDETAIL>();
            try
            {
                MCCUploadList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.MERCHANTID == documentNo && (x.MCCSTATUS == 0 || x.MCCSTATUS == 1020 || x.MCCSTATUS == 1025) && x.BANKMASTERID == bankID).ToList();
                if (MCCUploadList.Count > 0)
                {
                    foreach (var item in MCCUploadList)
                    {
                        SugesstedMerchantCCTnxList tempMerchantStmt = new SugesstedMerchantCCTnxList();
                        tempMerchantStmt.MId = Convert.ToInt32(item.ID);
                        tempMerchantStmt.MCC_ID = Convert.ToInt32(MCCID);
                        tempMerchantStmt.MerchantTnxDate = Convert.ToDateTime(item.POSTDATE.ToString());
                        tempMerchantStmt.MerchantID = item.MERCHANTID.ToString();
                        if (!string.IsNullOrEmpty(item.REMARKS))
                            tempMerchantStmt.Note = item.REMARKS.ToString();
                        else
                            tempMerchantStmt.Note = string.Empty;
                        tempMerchantStmt.MerchantAmount = Convert.ToDecimal(item.NETAMOUNT.ToString());
                        tempMerchantStmt.MCCMatchStatus = Convert.ToInt32(item.MCCSTATUS);
                        tempMerchantStmt.IsSuggestSelected = false;
                        listSugessted_MatchUnmatch.Add(tempMerchantStmt);
                    }
                }
                return listSugessted_MatchUnmatch;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchStatementCtrlLogic", "GetSuggestedTransList");
                return listSugessted_MatchUnmatch;
            }
        }
        public struct MerchantCCTnxMatchUnmatch
        {
            public tblMerchantCCStatement TblMerchantCCStatement { get; set; }
            public List<tblMerchantStatement> TblMerchantStatement { get; set; }
            public List<tblMerchantUmatchedStatement> TblMerchantUmatchedStatement { get; set; }
            public bool IsSelected { get; set; }
        }

        public struct SugesstedMerchantCCTnxList
        {
            public int MId { get; set; }
            public int MCC_ID { get; set; }
            public string MerchantID { get; set; }
            public string Note { get; set; }
            public decimal MerchantAmount { get; set; }
            public DateTime MerchantTnxDate { get; set; }
            public int MCCMatchStatus { get; set; }
            public bool IsSuggestSelected { get; set; }
        }

        public struct tblMerchantStatement
        {
            public int MId { get; set; }
            public int MCC_ID { get; set; }
            public string MerchantID { get; set; }
            public string Note { get; set; }
            public decimal MerchantAmount { get; set; }
            public DateTime MerchantTnxDate { get; set; }
            public int MCCMatchStatus { get; set; }
            public bool IsSuggestSelected { get; set; }
        }

        public struct tblMerchantUmatchedStatement
        {
            public int MId { get; set; }
            public int MCC_ID { get; set; }
            public string MerchantID { get; set; }
            public string Note { get; set; }
            public decimal MerchantAmount { get; set; }
            public DateTime MerchantTnxDate { get; set; }
            public int MCCMatchStatus { get; set; }
            public bool IsSuggestSelected { get; set; }
        }
        public struct tblMerchantCCStatement
        {
            public int MCCId { get; set; }
            public int CCId { get; set; }
            public string CCMerchantID { get; set; }
            public string CC_Remarks { get; set; }
            public decimal CCAmount { get; set; }
            public DateTime CCTnxDate { get; set; }
            public string CCTnxDateStr { get; set; }
            public string CCAmountStr { get; set; }
            public int MatchStatus { get; set; }
            public string MatchStatusDesc { get; set; }
            public int DisplayStatus { get; set; }
            public int BankMasterID { get; set; }
            public int ManualUnMatchStatus { get; set; }
        }
        public struct SuggestedTransEntity
        {
            public string DOCUMENTNO { get; set; }
            public decimal AMOUNT { get; set; }
            public string DocumentType { get; set; }
            public string BankName { get; set; }
            public string Branch { get; set; }
            public TBL_BANKMASTER SelectedBank { get; set; }
            public DateTime TransactionDate { get; set; }
            public int rawIndex { get; set; }
            public int StatementiD { get; set; }
        }
    }
}

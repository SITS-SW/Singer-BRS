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
    public class RecBankMerchantMatchingCtrlLogic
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchantMatchingCtrlLogic", "GetBankMasterList");
                return tbl_BANKMASTERList;
            }
        }

        public List<BankMerchantTnxMatchUnmatch> GetRecMatchUnmatchTransactions(int bankID, DateTime? reconcileFromDate, DateTime? reconcileToDate, int MatchStatus)
        {
            List<BankMerchantTnxMatchUnmatch> listRecMatchUnmatch = new List<BankMerchantTnxMatchUnmatch>();
            try
            {
                if (MatchStatus == 1)
                {
                    var tempRecMatchUnmatch = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.
                    Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.MSPOSTDATE >= reconcileFromDate && x.MSPOSTDATE <= reconcileToDate) && (x.STATUS == 1000 || x.STATUS == 1035) && x.TRANSACTIONBANKID == bankID).OrderBy(x => x.MSPOSTDATE).ToList();
                    listRecMatchUnmatch.AddRange(tempRecMatchUnmatch.Select(item => new BankMerchantTnxMatchUnmatch
                    {
                        TblBankMerchantStatement = item,
                        IsSelected = false,
                    }));
                }
                else if (MatchStatus == 2)
                {
                    var tempRecMatchUnmatch = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.
                    Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.MSPOSTDATE >= reconcileFromDate && x.MSPOSTDATE <= reconcileToDate) && (x.STATUS == 1005 || x.STATUS == 1010) && x.TRANSACTIONBANKID == bankID).OrderBy(x => x.MSPOSTDATE).ToList();
                    listRecMatchUnmatch.AddRange(tempRecMatchUnmatch.Select(item => new BankMerchantTnxMatchUnmatch
                    {
                        TblBankMerchantStatement = item,
                        IsSelected = false,
                    }));
                }
                else if (MatchStatus == 3)
                {
                    var tempRecMatchUnmatch = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.
                    Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.MSPOSTDATE >= reconcileFromDate && x.MSPOSTDATE <= reconcileToDate) && (x.STATUS == 1000 || x.STATUS == 1005 || x.STATUS == 1010 || x.STATUS == 1035) && x.TRANSACTIONBANKID == bankID).OrderBy(x => x.MSPOSTDATE).ToList();
                    listRecMatchUnmatch.AddRange(tempRecMatchUnmatch.Select(item => new BankMerchantTnxMatchUnmatch
                    {
                        TblBankMerchantStatement = item,
                        IsSelected = false,
                    }));
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchantMatchingCtrlLogic", "GetRecMatchUnmatchTransactions");
                return listRecMatchUnmatch;
            }
            return listRecMatchUnmatch;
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
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchantMatchingCtrlLogic", "IsOngoingMerchantMatching");
                }

            }

            return success;
        }
        public bool ManualUpdateTransactions(int bankID,List<BankMerchantTnxMatchUnmatch> listTnxUnmatch, string currentUser, string currentLocation)
        {
            var success = false;
            var tBL_BankMerchantStmtHistory = new TBL_BANKMERCHANTSTMT_HISTORY();
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    //  var listManualUnmatch = listTnxUnmatch.Where(x => x.TblBankMerchantStatement.STATUS == 1010).ToList();

                    foreach (var item in listTnxUnmatch)
                    {
                        if (item.TblBankMerchantStatement.STATUS == 1040)
                        {



                            var MerchantStatementUPloadDtl = sBRSEntities.TBL_CCSUPLOADDETAIL.Find(item.TblBankMerchantStatement.MARCHANTSTATEMENTID);
                            if (MerchantStatementUPloadDtl != null)
                            {

                                if ((MerchantStatementUPloadDtl.BMSTATUS == 1000 || MerchantStatementUPloadDtl.BMSTATUS == 1035) && (MerchantStatementUPloadDtl.MCCSTATUS == 1015 || MerchantStatementUPloadDtl.MCCSTATUS == 1030))
                                {
                                    var bsId = 0;
                                    var msId = 0;
                                    var Bsdetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.CCUPLOADDETAILID == MerchantStatementUPloadDtl.ID && (x.BMSTATUS == 1000 || x.BMSTATUS == 1035));
                                    if (Bsdetail != null)
                                    {

                                        bsId = Convert.ToInt32(Bsdetail.ID);

                                    }

                                    var msDetail = sBRSEntities.TBL_MSUPLOADDETAIL
     .Where(x => x.ISACTIVE == 1
                 && x.CCUPLOADDTLID == MerchantStatementUPloadDtl.ID
                 && (x.MCCSTATUS == 1015 || x.MCCSTATUS == 1030))
     .OrderByDescending(x => x.TRANSACTIONDATE)
     .FirstOrDefault();

                                    if (msDetail != null)
                                    {
                                        msId = Convert.ToInt32(msDetail.ID);
                                    }




                                    var tBL_MSUPLOADDETAILList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.CCUPLOADDTLID == MerchantStatementUPloadDtl.ID).ToList();

                                    if (tBL_MSUPLOADDETAILList.Count > 0)
                                    {
                                        foreach (var MsItem in tBL_MSUPLOADDETAILList)
                                        {
                                            var tblRecItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.TRANSACTIONPAYMENTMODE == 1 && x.STATEMENTID == MsItem.ID && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 85 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 510));
                                            if (tblRecItem != null)
                                            {
                                                var BankChangeBatch = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == tblRecItem.ID && x.BATCHID != null && x.BATCHID != 0 && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                if (BankChangeBatch != null)
                                                {

                                                    decimal cahangeAmount = 0;
                                                    cahangeAmount = Convert.ToDecimal(BankChangeBatch.AMOUNT) * -1;

                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = BankChangeBatch.RECONCILEGLDETAILID, PREVBANKID = BankChangeBatch.PREVBANKID, CURRENTBANKID = BankChangeBatch.CURRENTBANKID, AMOUNT = cahangeAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, BATCHREFID = BankChangeBatch.BATCHID, STATEMENTID = MsItem.ID, BSMSID = bsId, CCID = MerchantStatementUPloadDtl.ID };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);

                                                }

                                                var ValueChangeBatch = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == tblRecItem.ID && x.BATCHID != null && x.BATCHID != 0 && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                if (ValueChangeBatch != null)
                                                {

                                                    decimal cahangeAmount = 0;

                                                    cahangeAmount = Convert.ToDecimal(ValueChangeBatch.AMOUNT) * -1;

                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ValueChangeBatch.RECONCILEGLDETAILID, AMOUNT = cahangeAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, BATCHREFID = ValueChangeBatch.BATCHID, STATEMENTID = MsItem.ID, BSMSID = bsId, CCID = MerchantStatementUPloadDtl.ID };
                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);


                                                }
                                            }
                                        }
                                    }
                                    if (MerchantStatementUPloadDtl.BATCHID != 0 && MerchantStatementUPloadDtl.BATCHID != null)
                                    {
                                        var comAmount = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.CCUPLOADDTLID == MerchantStatementUPloadDtl.ID && (x.MCCSTATUS == 1015 || x.MCCSTATUS == 1030)).Sum(x => x.COMMISIONAMOUNT);
                                        var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();

                                        //var ccrBatch = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.BATCHTYPE == "CC" && x.NOTE == "CCR" && x.REFERENCEID == MerchantStatementUPloadDtl.ID && x.REFBATCHID == MerchantStatementUPloadDtl.BATCHID);
                                        //if (ccrBatch == null)
                                        //{
                                        var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "CCR").FirstOrDefault();
                                        var BatchNo = "CR" + DateTime.Now.Year + DateTime.Now.Month + tBL_SERIALSEQUENCE.SEQUENCE;

                                        tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "CC", TRANSACTIONBANKID = MerchantStatementUPloadDtl.BANKMASTERID, BATCHNO = BatchNo, AMOUNT = comAmount, STATUS = 3000, NOTE = "CCR", CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = DateTime.Now, TODATE = DateTime.Now, REFERENCEID = MerchantStatementUPloadDtl.ID, REFBATCHID = MerchantStatementUPloadDtl.BATCHID, CCID = MerchantStatementUPloadDtl.ID, BSID = bsId, MSID = msId };
                                        sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                                        tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                        sBRSEntities.SaveChanges();

                                        var tBL_BATCHENTRYDETAIL = new TBL_BATCHENTRYDETAIL { BATCHTYPE = "CC", BATCHENTRYMASTERID = tBL_BATCHENTRYMASTER.ID, TRANSACTIONBANKID = MerchantStatementUPloadDtl.BANKMASTERID, BATCHNO = BatchNo, AMOUNT = comAmount, STATUS = 3000, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                        sBRSEntities.TBL_BATCHENTRYDETAIL.Add(tBL_BATCHENTRYDETAIL);
                                        // }

                                    }


                                }

                                MerchantStatementUPloadDtl.BMSTATUS = 1010;
                                sBRSEntities.SaveChanges();


                            }

                            var BankStatementUPloadDtl = sBRSEntities.TBL_BSUPLOADDETAIL.Find(item.TblBankMerchantStatement.BANKSTATEMENTID);
                            if (BankStatementUPloadDtl != null)
                            {

                                BankStatementUPloadDtl.BMSTATUS = 1010;
                                sBRSEntities.SaveChanges();

                            }

                            var BankMerchantList = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.Find(item.TblBankMerchantStatement.ID);
                            if (BankMerchantList != null)
                            {
                                BankMerchantList.STATUS = 1010;
                                //BankMerchantList.MSPOSTDATE = null;
                                //BankMerchantList.MERCHANTID = null;
                                //BankMerchantList.MSNOTE = null;
                                //BankMerchantList.MSAMOUNT = 0;
                                BankMerchantList.BSTRANSACTIONDDATE = null;
                                BankMerchantList.DOCUMENTNO = null;
                                BankMerchantList.BSREMARK = null;
                                BankMerchantList.BSAMOUNT = 0;
                                BankMerchantList.BANKSTATEMENTID = 0;
                                sBRSEntities.SaveChanges();

                                var recBankMerchHistory = sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Where(x => x.BANKMERCHSTMTID == item.TblBankMerchantStatement.ID && x.ISACTIVE == 1).ToList();
                                foreach (var rec in recBankMerchHistory)
                                {
                                    rec.ISACTIVE = 0;
                                    rec.CREATEDBY = currentUser;
                                    rec.CREATEDLOCATION = currentLocation;
                                    rec.CREATEDDATETIME = DateTime.Now;
                                }
                                sBRSEntities.SaveChanges();

                                tBL_BankMerchantStmtHistory = new TBL_BANKMERCHANTSTMT_HISTORY
                                {
                                    BANKMERCHSTMTID = BankMerchantList.ID,
                                    BANKSTATEMENTID = 0,
                                    MARCHANTSTATEMENTID = BankMerchantList.MARCHANTSTATEMENTID,
                                    DOCUMENTNO = null,
                                    BSTRANSACTIONDDATE = null,
                                    BSREMARK = null,
                                    BSAMOUNT = 0,
                                    STATUS = BankMerchantList.STATUS,
                                    ISACTIVE = 1,
                                    MSPOSTDATE = BankMerchantList.MSPOSTDATE,
                                    MERCHANTID = BankMerchantList.MERCHANTID,
                                    MSNOTE = BankMerchantList.MSNOTE,
                                    MSAMOUNT = BankMerchantList.BSAMOUNT,
                                    DRCRTYPE = BankMerchantList.DRCRTYPE,
                                    CREATEDBY = currentUser,
                                    CREATEDDATETIME = DateTime.Now,
                                    CREATEDLOCATION = currentLocation,
                                    TRANSACTIONBANKID = BankMerchantList.TRANSACTIONBANKID

                                };
                                sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Add(tBL_BankMerchantStmtHistory);
                                sBRSEntities.SaveChanges();

                            }
                        }
                        else if (item.TblBankMerchantStatement.STATUS == 1050)
                        {


                            var MerchantStatementUPloadDtl = sBRSEntities.TBL_CCSUPLOADDETAIL.Find(item.TblBankMerchantStatement.MARCHANTSTATEMENTID);
                            if (MerchantStatementUPloadDtl != null)
                            {
                                if (MerchantStatementUPloadDtl.MCCSTATUS == 1015 || MerchantStatementUPloadDtl.MCCSTATUS == 1030)
                                {


                                    var BatchRev = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.NOTE == "CCR" && x.REFERENCEID == MerchantStatementUPloadDtl.ID);

                                    var BatchRevMatch = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.NOTE == "CCM" && x.REFERENCEID == MerchantStatementUPloadDtl.ID);


                                    var totalAmount = Convert.ToDecimal(sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.CCUPLOADDTLID == MerchantStatementUPloadDtl.ID && (x.MCCSTATUS == 1015 || x.MCCSTATUS == 1030)).Select(x => x.NETAMOUNT).Sum().ToString());
                                    var CCamount = MerchantStatementUPloadDtl.CREDITAMOUNT;
                                    if (MerchantStatementUPloadDtl.DR_CR_TYPE == 1)
                                    {
                                        CCamount = MerchantStatementUPloadDtl.CREDITAMOUNT;
                                    }
                                    else if (MerchantStatementUPloadDtl.DR_CR_TYPE == 2)
                                    {
                                        CCamount = MerchantStatementUPloadDtl.DEBITAMOUNT * -1;
                                    }

                                    //if (BatchRev != null && totalAmount == CCamount && BatchRevMatch == null)
                                    if (BatchRev != null)
                                    {
                                        var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();
                                        var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "CCM").FirstOrDefault();
                                        var BatchNo = "CM" + DateTime.Now.Year + DateTime.Now.Month + tBL_SERIALSEQUENCE.SEQUENCE;

                                        tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "CC", TRANSACTIONBANKID = MerchantStatementUPloadDtl.BANKMASTERID, BATCHNO = BatchNo, AMOUNT = BatchRev.AMOUNT * -1, STATUS = 3000, NOTE = "CCM", CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = DateTime.Now, TODATE = DateTime.Now, REFERENCEID = MerchantStatementUPloadDtl.ID, REFBATCHID = BatchRev.REFBATCHID };

                                        sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                                        tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                        sBRSEntities.SaveChanges();

                                        var tBL_BATCHENTRYDETAIL = new TBL_BATCHENTRYDETAIL { BATCHTYPE = "CC", BATCHENTRYMASTERID = tBL_BATCHENTRYMASTER.ID, TRANSACTIONBANKID = MerchantStatementUPloadDtl.BANKMASTERID, BATCHNO = BatchNo, AMOUNT = BatchRev.AMOUNT * -1, STATUS = 3000, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                        sBRSEntities.TBL_BATCHENTRYDETAIL.Add(tBL_BATCHENTRYDETAIL);
                                    }

                                    

                                    var listMs = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.CCUPLOADDTLID == MerchantStatementUPloadDtl.ID && (x.MCCSTATUS == 1015 || x.MCCSTATUS == 1030) && (x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 510 || x.STATUS == 625)).ToList();
                                    foreach (var itemMS in listMs)
                                    {
                                         
                                        var recDetai = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.STATEMENTID == itemMS.ID && x.TRANSACTIONPAYMENTMODE == 1 && (x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 510 || x.STATUS == 625));
                                        if (recDetai != null)
                                        {
                                            var bankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.RECONCILEGLDETAILID == recDetai.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                            if (bankChange != null)
                                            {
                                                var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = bankChange.RECONCILEGLDETAILID, PREVBANKID = bankChange.PREVBANKID, CURRENTBANKID = bankChange.CURRENTBANKID, AMOUNT = bankChange.AMOUNT , CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = itemMS.ID, BATCHREFID = bankChange.BATCHID };
                                                sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                            }

                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == recDetai.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                            if (valueChange != null)
                                            {
                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = recDetai.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = itemMS.ID, BATCHREFID = valueChange.BATCHID };
                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                            }
                                        }
                                    }
                                    sBRSEntities.SaveChanges();
                                }

                            }
                            MerchantStatementUPloadDtl.BMSTATUS = 1035;
                            var BankStatementUPloadDtl = sBRSEntities.TBL_BSUPLOADDETAIL.Find(item.TblBankMerchantStatement.BANKSTATEMENTID);
                            if (BankStatementUPloadDtl != null)
                            {

                                BankStatementUPloadDtl.BMSTATUS = 1035;
                                BankStatementUPloadDtl.CCUPLOADDETAILID = MerchantStatementUPloadDtl.ID;
                                sBRSEntities.SaveChanges();

                            }

                            var BankMerchantList = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.Find(item.TblBankMerchantStatement.ID);
                            if (BankMerchantList != null)
                            {
                                BankMerchantList.STATUS = 1035;
                                //BankMerchantList.MSPOSTDATE = null;
                                //BankMerchantList.MERCHANTID = null;
                                //BankMerchantList.MSNOTE = null;
                                //BankMerchantList.MSAMOUNT = 0;
                                BankMerchantList.BSTRANSACTIONDDATE = BankStatementUPloadDtl.TRANSACTIONDATE;
                                BankMerchantList.DOCUMENTNO = BankStatementUPloadDtl.DOCUMENTNO;
                                BankMerchantList.BSREMARK = BankStatementUPloadDtl.REMARKS01;
                                if (BankMerchantList.DRCRTYPE == 1)
                                {
                                    BankMerchantList.BSAMOUNT = BankStatementUPloadDtl.CREDITAMOUNT;
                                }
                                else if (BankMerchantList.DRCRTYPE == 2)
                                {
                                    BankMerchantList.BSAMOUNT = BankStatementUPloadDtl.DEBITAMOUNT;
                                }

                                BankMerchantList.BANKSTATEMENTID = BankStatementUPloadDtl.ID;
                                sBRSEntities.SaveChanges();

                                var recBankMerchHistory = sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Where(x => x.BANKMERCHSTMTID == item.TblBankMerchantStatement.ID && x.ISACTIVE == 1).ToList();
                                foreach (var rec in recBankMerchHistory)
                                {
                                    rec.ISACTIVE = 0;
                                    rec.CREATEDBY = currentUser;
                                    rec.CREATEDLOCATION = currentLocation;
                                    rec.CREATEDDATETIME = DateTime.Now;
                                }
                                sBRSEntities.SaveChanges();

                                tBL_BankMerchantStmtHistory = new TBL_BANKMERCHANTSTMT_HISTORY
                                {
                                    BANKMERCHSTMTID = BankMerchantList.ID,
                                    BANKSTATEMENTID = 0,
                                    MARCHANTSTATEMENTID = item.TblBankMerchantStatement.MARCHANTSTATEMENTID,
                                    DOCUMENTNO = BankMerchantList.DOCUMENTNO,
                                    BSTRANSACTIONDDATE = BankMerchantList.BSTRANSACTIONDDATE,
                                    BSREMARK = BankMerchantList.BSREMARK,
                                    BSAMOUNT = BankMerchantList.BSAMOUNT,
                                    STATUS = BankMerchantList.STATUS,
                                    ISACTIVE = 1,
                                    MSPOSTDATE = BankMerchantList.MSPOSTDATE,
                                    MERCHANTID = BankMerchantList.MERCHANTID,
                                    MSNOTE = BankMerchantList.MSNOTE,
                                    MSAMOUNT = BankMerchantList.BSAMOUNT,
                                    DRCRTYPE = BankMerchantList.DRCRTYPE,
                                    CREATEDBY = currentUser,
                                    CREATEDDATETIME = DateTime.Now,
                                    CREATEDLOCATION = currentLocation,
                                    TRANSACTIONBANKID = BankMerchantList.TRANSACTIONBANKID

                                };
                                sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Add(tBL_BankMerchantStmtHistory);
                                sBRSEntities.SaveChanges();

                            }
                        }
                    }


                    //foreach (var item in listManualUnmatch)
                    //{

                    //    var MerchantStatementUPloadDtl = sBRSEntities.TBL_CCSUPLOADDETAIL.Find(item.TblBankMerchantStatement.MARCHANTSTATEMENTID);
                    //    if (MerchantStatementUPloadDtl != null)
                    //    {
                    //        if (item.TblBankMerchantStatement.STATUS == 1010)
                    //        {
                    //            MerchantStatementUPloadDtl.BMSTATUS = 1010;
                    //            sBRSEntities.SaveChanges();
                    //        }
                    //    }

                    //    var BankStatementUPloadDtl = sBRSEntities.TBL_BSUPLOADDETAIL.Find(item.TblBankMerchantStatement.BANKSTATEMENTID);
                    //    if (BankStatementUPloadDtl != null)
                    //    {
                    //        if (item.TblBankMerchantStatement.STATUS == 1010)
                    //        {
                    //            BankStatementUPloadDtl.BMSTATUS = 1010;
                    //            sBRSEntities.SaveChanges();
                    //        }
                    //    }

                    //    var BankMerchantList = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.Find(item.TblBankMerchantStatement.ID);
                    //    if (BankMerchantList != null)
                    //    {
                    //        if (item.TblBankMerchantStatement.STATUS == 1010)
                    //        {
                    //            BankMerchantList.STATUS = 1010;
                    //            //BankMerchantList.MSPOSTDATE = null;
                    //            //BankMerchantList.MERCHANTID = null;
                    //            //BankMerchantList.MSNOTE = null;
                    //            //BankMerchantList.MSAMOUNT = 0;
                    //            BankMerchantList.BSTRANSACTIONDDATE = null;
                    //            BankMerchantList.DOCUMENTNO = null;
                    //            BankMerchantList.BSREMARK = null;
                    //            BankMerchantList.BSAMOUNT = 0;
                    //            BankMerchantList.BANKSTATEMENTID = 0;
                    //            sBRSEntities.SaveChanges();

                    //            var recBankMerchHistory = sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Where(x => x.BANKMERCHSTMTID == item.TblBankMerchantStatement.ID && x.ISACTIVE == 1).ToList();
                    //            foreach (var rec in recBankMerchHistory)
                    //            {
                    //                rec.ISACTIVE = 0;
                    //                rec.CREATEDBY = currentUser;
                    //                rec.CREATEDLOCATION = currentLocation;
                    //                rec.CREATEDDATETIME = DateTime.Now;
                    //            }
                    //            sBRSEntities.SaveChanges();

                    //            tBL_BankMerchantStmtHistory = new TBL_BANKMERCHANTSTMT_HISTORY
                    //            {
                    //                BANKMERCHSTMTID = item.TblBankMerchantStatement.ID,
                    //                BANKSTATEMENTID = 0,
                    //                MARCHANTSTATEMENTID = item.TblBankMerchantStatement.MARCHANTSTATEMENTID,
                    //                DOCUMENTNO = null,
                    //                BSTRANSACTIONDDATE = null,
                    //                BSREMARK = null,
                    //                BSAMOUNT = 0,
                    //                STATUS = item.TblBankMerchantStatement.STATUS,
                    //                ISACTIVE = 1,
                    //                MSPOSTDATE = item.TblBankMerchantStatement.MSPOSTDATE,
                    //                MERCHANTID = item.TblBankMerchantStatement.MERCHANTID,
                    //                MSNOTE = item.TblBankMerchantStatement.MSNOTE,
                    //                MSAMOUNT = item.TblBankMerchantStatement.BSAMOUNT,
                    //                DRCRTYPE = item.TblBankMerchantStatement.DRCRTYPE,
                    //                CREATEDBY = currentUser,
                    //                CREATEDDATETIME = DateTime.Now,
                    //                CREATEDLOCATION = currentLocation,
                    //                TRANSACTIONBANKID = item.TblBankMerchantStatement.TRANSACTIONBANKID

                    //            };
                    //            sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Add(tBL_BankMerchantStmtHistory);
                    //            sBRSEntities.SaveChanges();
                    //        }
                    //    }
                    //}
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
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchantMatchingCtrlLogic", "ManualUpdateTransactions");
                }
            }
            return success;
        }

        public List<SuggestedTransEntity> GetSuggestedTransList(int drCrType, string documentNo, int index, int BankID, decimal Amount)
        {

            var SuggestedTransEntityList = new List<SuggestedTransEntity>();
            var bsUploadList = new List<TBL_BSUPLOADDETAIL>();
            try
            {
                if (drCrType == 1)
                {
                    bsUploadList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankID && x.CREDITAMOUNT == Amount && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                    if (bsUploadList.Count > 0)
                    {
                        foreach (var item in bsUploadList)
                        {
                            var suggestedTransEntity = new SuggestedTransEntity();
                            suggestedTransEntity.AMOUNT = Convert.ToDecimal(item.CREDITAMOUNT);
                            suggestedTransEntity.DOCUMENTNO = item.DOCUMENTNO;
                            suggestedTransEntity.TransactionDate = Convert.ToDateTime(item.TRANSACTIONDATE);
                            suggestedTransEntity.SelectedBank = item.TBL_BANKMASTER;
                            suggestedTransEntity.BankName = item.TBL_BANKMASTER.NAME + "-" + item.TBL_BANKMASTER.GLCODE;
                            suggestedTransEntity.Branch = item.BRANCH;
                            suggestedTransEntity.rawIndex = index;
                            suggestedTransEntity.StatementiD = Convert.ToInt32(item.ID);
                            SuggestedTransEntityList.Add(suggestedTransEntity);
                        }
                    }
                }
                else if (drCrType == 2)
                {
                    bsUploadList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankID && x.DEBITAMOUNT == Amount && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010 && x.STATUS != 500) && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                    if (bsUploadList.Count > 0)
                    {
                        foreach (var item in bsUploadList)
                        {
                            var suggestedTransEntity = new SuggestedTransEntity();
                            suggestedTransEntity.AMOUNT = Convert.ToDecimal(item.DEBITAMOUNT);
                            suggestedTransEntity.DOCUMENTNO = item.DOCUMENTNO;
                            suggestedTransEntity.TransactionDate = Convert.ToDateTime(item.TRANSACTIONDATE);
                            suggestedTransEntity.SelectedBank = item.TBL_BANKMASTER;
                            suggestedTransEntity.BankName = item.TBL_BANKMASTER.NAME + "-" + item.TBL_BANKMASTER.GLCODE;
                            suggestedTransEntity.Branch = item.BRANCH;
                            suggestedTransEntity.rawIndex = index;
                            suggestedTransEntity.StatementiD = Convert.ToInt32(item.ID);
                            SuggestedTransEntityList.Add(suggestedTransEntity);
                        }
                    }

                }
                return SuggestedTransEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchantMatchingCtrlLogic", "GetSuggestedTransList");
                return SuggestedTransEntityList;
            }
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
        public struct BankMerchantTnxMatchUnmatch
        {
            public TBL_BANKMERCHANTSTATEMENT TblBankMerchantStatement { get; set; }
            public bool IsSelected { get; set; }
        }
    }
}

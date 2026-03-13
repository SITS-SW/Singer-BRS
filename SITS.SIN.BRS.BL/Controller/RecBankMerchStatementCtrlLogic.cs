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
    public class RecBankMerchStatementCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public List<TransactionMatchUnmatch> GetRecMatchUnmatchTransactions(int bankID, DateTime? reconcileFromDate, DateTime? reconcileToDate)
        {
            List<TransactionMatchUnmatch> listRecMatchUnmatch = new List<TransactionMatchUnmatch>();
            try
            {
                var tempRecMatchUnmatch = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.
                Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BSTRANSACTIONDDATE >= reconcileFromDate && x.BSTRANSACTIONDDATE <= reconcileToDate && x.STATUS != 1010).OrderBy(x => x.BSTRANSACTIONDDATE).ToList();
                listRecMatchUnmatch.AddRange(tempRecMatchUnmatch.Select(item => new TransactionMatchUnmatch
                {
                    TblBankMerchantStatement = item,
                    IsSelected = false,
                }));
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchStatementCtrlLogic", "GetRecMatchUnmatchTransactions");
                return listRecMatchUnmatch;
            }
            return listRecMatchUnmatch;
        }
        public bool ManualUpdateTransactions(List<TransactionMatchUnmatch> listTnxUnmatch, string currentUser, string currentLocation)
        {
            var success = false;
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    var listManualUnmatch = listTnxUnmatch.Where(x => x.TblBankMerchantStatement.STATUS == 1010).ToList();
                    foreach (var item in listManualUnmatch)
                    {
                        var BankStatementUPloadDtl = sBRSEntities.TBL_BSUPLOADDETAIL.Find(item.TblBankMerchantStatement.BANKSTATEMENTID);
                        if (BankStatementUPloadDtl != null)
                        {
                            if (item.TblBankMerchantStatement.STATUS == 1010)
                            {
                                BankStatementUPloadDtl.BMSTATUS = 1010;
                                sBRSEntities.SaveChanges();
                            }
                        }
                        var MerchantStatementUPloadDtl = sBRSEntities.TBL_CCSUPLOADDETAIL.Find(item.TblBankMerchantStatement.MARCHANTSTATEMENTID);
                        if (MerchantStatementUPloadDtl != null)
                        {
                            if (item.TblBankMerchantStatement.STATUS == 1010)
                            {
                                MerchantStatementUPloadDtl.BMSTATUS = 1010;
                                sBRSEntities.SaveChanges();
                            }
                        }

                        var BankMerchantList = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.Find(item.TblBankMerchantStatement.ID);
                        if (BankMerchantList != null)
                        {
                            if (item.TblBankMerchantStatement.STATUS == 1010)
                            {
                                BankMerchantList.STATUS = 1010;
                                sBRSEntities.SaveChanges();
                            }
                        }

                    }
                    transaction.Commit();
                    success = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    success = false;
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchStatementCtrlLogic", "ManualUpdateTransactions");
                }
            }
            return success;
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
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchStatementCtrlLogic", "IsOngoingMerchantMatching");
                }
                
            }
           
            return success;
        }
        public bool UpdateBankMerchantStatementMaching(int bankID, DateTime? reconcileFromDate, DateTime? reconcileToDate, string currentUser, string currentLocation)
        {
            var success = false;
            List<TBL_BSUPLOADDETAIL> listBSUpload = new List<TBL_BSUPLOADDETAIL>();
            List<TBL_CCSUPLOADDETAIL> listCCUpload = new List<TBL_CCSUPLOADDETAIL>();
            var tBL_BankMerchantStatement = new TBL_BANKMERCHANTSTATEMENT();
            var tBL_BankMerchantStmtHistory = new TBL_BANKMERCHANTSTMT_HISTORY();
            var tBL_BS_Upload = new TBL_BSUPLOADDETAIL();
            decimal DrCrAmount = 0;
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    listCCUpload = sBRSEntities.TBL_CCSUPLOADDETAIL.
                    Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE >= reconcileFromDate && x.POSTDATE <= reconcileToDate && x.BANKMASTERID == bankID && (x.BMSTATUS == null  || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).OrderBy(x => x.POSTDATE).ToList();
                    if (listCCUpload.Any())
                    {
                        foreach (var itemCC in listCCUpload)
                        {
                            var RfromDate = itemCC.POSTDATE.Value.AddDays(-30);
                            var Rtodate = itemCC.POSTDATE.Value.AddDays(30);
                            var itemBs = new TBL_BSUPLOADDETAIL();
                            if (itemCC.DR_CR_TYPE == 1)
                            {
                                DrCrAmount = Convert.ToDecimal(itemCC.CREDITAMOUNT);
                                itemBs = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE== 1 && x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == itemCC.MERCHANTID  && x.CREDITAMOUNT == DrCrAmount && x.BANKMASTERID == bankID &&
                                (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                            }
                            else if (itemCC.DR_CR_TYPE == 2)
                            {
                                DrCrAmount = Convert.ToDecimal(itemCC.DEBITAMOUNT);
                                itemBs = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE==1 &&  x.ISDELETE == 0 && x.TRANSACTIONDATE >= RfromDate && x.TRANSACTIONDATE <= Rtodate && x.DOCUMENTNO == itemCC.MERCHANTID && x.DEBITAMOUNT == DrCrAmount && x.BANKMASTERID == bankID
                                && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                            }
                            else
                            {
                                DrCrAmount = 0;
                                itemBs = null;
                            }
                            if (itemBs != null)
                            {

                                var BatchRev = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.NOTE == "CCR" && x.REFERENCEID == itemCC.ID);
                                var BatchRevMatch = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.NOTE == "CCM" && x.REFERENCEID == itemCC.ID);

                             //   var totalAmount = Convert.ToDecimal(sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.CCUPLOADDTLID == itemCC.ID && (x.MCCSTATUS == 1015 || x.MCCSTATUS == 1030)).Select(x => x.NETAMOUNT).Sum().ToString());
                                var CCamount = itemCC.CREDITAMOUNT;
                                if (itemCC.DR_CR_TYPE == 1)
                                {
                                    CCamount = itemCC.CREDITAMOUNT;
                                }
                                else if (itemCC.DR_CR_TYPE == 2)
                                {
                                    CCamount = itemCC.DEBITAMOUNT * -1;
                                }

                               // if (BatchRev != null && totalAmount == CCamount && BatchRevMatch == null)
                                if (BatchRev !=null && (itemCC.MCCSTATUS == 1015 || itemCC.MCCSTATUS == 1030))
                                {
                                    var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();
                                    var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "CCM").FirstOrDefault();
                                    var BatchNo = "CM" + DateTime.Now.Year + DateTime.Now.Month + tBL_SERIALSEQUENCE.SEQUENCE;

                                    tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "CC", TRANSACTIONBANKID = itemCC.BANKMASTERID, BATCHNO = BatchNo, AMOUNT = BatchRev.AMOUNT*-1, STATUS = 3000, NOTE = "CCM", CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = DateTime.Now, TODATE = DateTime.Now, REFERENCEID = itemCC.ID, REFBATCHID = BatchRev.REFBATCHID };

                                    sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                                    tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                    sBRSEntities.SaveChanges();

                                    var tBL_BATCHENTRYDETAIL = new TBL_BATCHENTRYDETAIL { BATCHTYPE = "CC", BATCHENTRYMASTERID = tBL_BATCHENTRYMASTER.ID, TRANSACTIONBANKID = itemCC.BANKMASTERID, BATCHNO = BatchNo, AMOUNT = BatchRev.AMOUNT * -1, STATUS = 3000, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                    sBRSEntities.TBL_BATCHENTRYDETAIL.Add(tBL_BATCHENTRYDETAIL);
                                }

                                var listMs = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.CCUPLOADDTLID == itemCC.ID && (x.MCCSTATUS == 1015 || x.MCCSTATUS == 1030) && (x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 510 || x.STATUS == 625)).ToList();
                                foreach (var itemMS in listMs)
                                {

                                    var recDetai = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.STATEMENTID == itemMS.ID && x.TRANSACTIONPAYMENTMODE == 1 && (x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 510 || x.STATUS == 625));
                                    if (recDetai != null)
                                    {
                                        var bankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.RECONCILEGLDETAILID == recDetai.ID && (x.BATCHREFID != 0 && x.BATCHREFID != null)).ToList();
                                        if (bankChange.Count == 1)
                                        {
                                            var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = bankChange[0].RECONCILEGLDETAILID, PREVBANKID = bankChange[0].PREVBANKID, CURRENTBANKID = bankChange[0].CURRENTBANKID, AMOUNT = bankChange[0].AMOUNT * -1, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = itemMS.ID,BATCHREFID=bankChange[0].BATCHREFID };
                                            sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                        }

                                        var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == recDetai.ID && (x.BATCHREFID != 0 && x.BATCHREFID != null)).ToList();
                                        if (valueChange.Count == 1)
                                        {
                                            var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = recDetai.ID, AMOUNT = valueChange[0].AMOUNT * -1, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = itemMS.ID,BATCHREFID=valueChange[0].BATCHREFID };
                                            sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                        }
                                    }
                                }
                                itemBs.BMSTATUS = 1000;
                                itemBs.MODIFIEDBY = currentUser;
                                itemBs.MODIFIEDDATETIME = DateTime.Now;
                                itemBs.MODIFIEDLOCATION = currentLocation;
                                itemBs.CCUPLOADDETAILID = itemCC.ID;


                                itemCC.BMSTATUS = 1000;
                                itemCC.MODIFIEDBY = currentUser;
                                itemCC.MODIFIEDDATETIME = DateTime.Now;
                                itemCC.MODIFIEDLOCATION = currentLocation;

                                var bs_List = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.FirstOrDefault(x => x.MARCHANTSTATEMENTID == itemCC.ID);
                                if (bs_List == null)
                                {
                                    tBL_BankMerchantStatement = new TBL_BANKMERCHANTSTATEMENT
                                    {
                                        BANKSTATEMENTID = itemBs.ID,
                                        MARCHANTSTATEMENTID = itemCC.ID,
                                        DOCUMENTNO = itemBs.DOCUMENTNO,
                                        BSTRANSACTIONDDATE = itemBs.TRANSACTIONDATE,
                                        BSREMARK = itemBs.REMARKS01,
                                        BSAMOUNT = DrCrAmount,
                                        STATUS = 1000,
                                        ISACTIVE = 1,
                                        ISDELETE= 0,
                                        MSPOSTDATE = itemCC.POSTDATE,
                                        MERCHANTID = itemCC.MERCHANTID,
                                        MSNOTE = itemCC.REMARK1,
                                        MSAMOUNT = DrCrAmount,
                                        DRCRTYPE = itemCC.DR_CR_TYPE,
                                        CREATEDBY = currentUser,
                                        CREATEDDATETIME = DateTime.Now,
                                        CREATEDLOCATION = currentLocation,
                                        MODIFIEDBY = currentUser,
                                        MODIFIEDDATETIME = DateTime.Now,
                                        MODIFIEDLOCATION = currentLocation,
                                        TRANSACTIONBANKID = itemCC.BANKMASTERID,
                                        TRANSACTIONMATCHEDDATE = DateTime.Now

                                    };
                                    sBRSEntities.TBL_BANKMERCHANTSTATEMENT.Add(tBL_BankMerchantStatement);
                                    sBRSEntities.SaveChanges();

                                    var recBankMerchHistory = sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Where(x => x.BANKMERCHSTMTID == tBL_BankMerchantStatement.ID && x.ISACTIVE == 1).ToList();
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
                                        BANKMERCHSTMTID = tBL_BankMerchantStatement.ID,
                                        BANKSTATEMENTID = itemBs.ID,
                                        MARCHANTSTATEMENTID = itemCC.ID,
                                        DOCUMENTNO = itemBs.DOCUMENTNO,
                                        BSTRANSACTIONDDATE = itemBs.TRANSACTIONDATE,
                                        BSREMARK = itemBs.REMARKS01,
                                        BSAMOUNT = DrCrAmount,
                                        STATUS = 1000,
                                        ISACTIVE = 1,
                                        MSPOSTDATE = itemCC.POSTDATE,
                                        MERCHANTID = itemCC.MERCHANTID,
                                        MSNOTE = itemCC.REMARK1,
                                        MSAMOUNT = DrCrAmount,
                                        DRCRTYPE = itemCC.DR_CR_TYPE,
                                        CREATEDBY = currentUser,
                                        CREATEDDATETIME = DateTime.Now,
                                        CREATEDLOCATION = currentLocation,
                                        TRANSACTIONBANKID = itemCC.BANKMASTERID

                                    };
                                    sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Add(tBL_BankMerchantStmtHistory);
                                    sBRSEntities.SaveChanges();
                                }
                                else
                                {

                                    bs_List.BSTRANSACTIONDDATE = itemBs.TRANSACTIONDATE;
                                    bs_List.BANKSTATEMENTID = itemBs.ID;
                                    bs_List.MARCHANTSTATEMENTID = itemCC.ID;
                                    bs_List.BSREMARK = itemBs.REMARKS01;
                                    bs_List.BSAMOUNT = DrCrAmount;
                                    bs_List.DOCUMENTNO = itemBs.DOCUMENTNO;
                                    bs_List.STATUS = 1000;
                                    bs_List.ISACTIVE = 1;
                                    bs_List.MSPOSTDATE = itemCC.POSTDATE;
                                    bs_List.MERCHANTID = itemCC.MERCHANTID;
                                    bs_List.MSNOTE = itemCC.REMARK1;
                                    bs_List.MSAMOUNT = DrCrAmount;
                                    bs_List.MODIFIEDBY = currentUser;
                                    bs_List.MODIFIEDDATETIME = DateTime.Now;
                                    bs_List.MODIFIEDLOCATION = currentLocation;
                                    bs_List.TRANSACTIONBANKID = itemCC.BANKMASTERID;
                                    bs_List.TRANSACTIONMATCHEDDATE = DateTime.Now;

                                    var recBankMerchHistory = sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Where(x => x.BANKMERCHSTMTID == bs_List.ID && x.ISACTIVE == 1).ToList();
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
                                        BANKMERCHSTMTID = bs_List.ID,
                                        BANKSTATEMENTID = itemBs.ID,
                                        MARCHANTSTATEMENTID = itemCC.ID,
                                        DOCUMENTNO = itemBs.DOCUMENTNO,
                                        BSTRANSACTIONDDATE = itemBs.TRANSACTIONDATE,
                                        BSREMARK = itemBs.REMARKS01,
                                        BSAMOUNT = DrCrAmount,
                                        STATUS = 1000,
                                        ISACTIVE = 1,
                                        MSPOSTDATE = itemCC.POSTDATE,
                                        MERCHANTID = itemCC.MERCHANTID,
                                        MSNOTE = itemCC.REMARK1,
                                        MSAMOUNT = DrCrAmount,
                                        DRCRTYPE = itemCC.DR_CR_TYPE,
                                        CREATEDBY = currentUser,
                                        CREATEDDATETIME = DateTime.Now,
                                        CREATEDLOCATION = currentLocation,
                                        TRANSACTIONBANKID = itemCC.BANKMASTERID

                                    };
                                    sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Add(tBL_BankMerchantStmtHistory);
                                    sBRSEntities.SaveChanges();

                                }

                            }
                            else
                            {
                                if (itemCC.BMSTATUS == null || itemCC.BMSTATUS == 0 || itemCC.BMSTATUS == 1005 || itemCC.BMSTATUS == 1010)
                                {
                                    itemCC.BMSTATUS = 1005;
                                    itemCC.MODIFIEDBY = currentUser;
                                    itemCC.MODIFIEDDATETIME = DateTime.Now;
                                    itemCC.MODIFIEDLOCATION = currentLocation;

                                    var bs_List = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.FirstOrDefault(x => x.MARCHANTSTATEMENTID == itemCC.ID);
                                    if (bs_List == null)
                                    {
                                        tBL_BankMerchantStatement = new TBL_BANKMERCHANTSTATEMENT
                                        {
                                            BANKSTATEMENTID = 0,
                                            MARCHANTSTATEMENTID = itemCC.ID,
                                            DOCUMENTNO =null,
                                            BSTRANSACTIONDDATE = null,
                                            BSREMARK = null,
                                            BSAMOUNT = 0,
                                            STATUS = 1005,
                                            ISACTIVE = 1,
                                            ISDELETE = 0,
                                            MSPOSTDATE = itemCC.POSTDATE,
                                            MERCHANTID = itemCC.MERCHANTID,
                                            MSNOTE = itemCC.REMARK1,
                                            MSAMOUNT = DrCrAmount,
                                            DRCRTYPE = itemCC.DR_CR_TYPE,
                                            CREATEDBY = currentUser,
                                            CREATEDDATETIME = DateTime.Now,
                                            CREATEDLOCATION = currentLocation,
                                            MODIFIEDBY = currentUser,
                                            MODIFIEDDATETIME = DateTime.Now,
                                            MODIFIEDLOCATION = currentLocation,
                                            TRANSACTIONBANKID = itemCC.BANKMASTERID


                                        };
                                        sBRSEntities.TBL_BANKMERCHANTSTATEMENT.Add(tBL_BankMerchantStatement);
                                        sBRSEntities.SaveChanges();


                                        var recBankMerchHistory = sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Where(x => x.BANKMERCHSTMTID == tBL_BankMerchantStatement.ID && x.ISACTIVE == 1).ToList();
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
                                            BANKMERCHSTMTID = tBL_BankMerchantStatement.ID,
                                            BANKSTATEMENTID = null,
                                            MARCHANTSTATEMENTID = itemCC.ID,
                                            DOCUMENTNO = null,
                                            BSTRANSACTIONDDATE = null,
                                            BSREMARK = null,
                                            BSAMOUNT = 0,
                                            STATUS = 1005,
                                            ISACTIVE = 1,
                                            MSPOSTDATE = itemCC.POSTDATE,
                                            MERCHANTID = itemCC.MERCHANTID,
                                            MSNOTE = itemCC.REMARK1,
                                            MSAMOUNT = DrCrAmount,
                                            DRCRTYPE = itemCC.DR_CR_TYPE,
                                            CREATEDBY = currentUser,
                                            CREATEDDATETIME = DateTime.Now,
                                            CREATEDLOCATION = currentLocation,
                                            TRANSACTIONBANKID = itemCC.BANKMASTERID

                                        };
                                        sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Add(tBL_BankMerchantStmtHistory);
                                        sBRSEntities.SaveChanges();

                                    }
                                    else
                                    {
                                        bs_List.BSTRANSACTIONDDATE = null;
                                        bs_List.BANKSTATEMENTID = null;
                                        bs_List.BSREMARK = null;
                                        bs_List.BSAMOUNT = 0;
                                        bs_List.STATUS = 1005;
                                        bs_List.ISACTIVE = 1;
                                        bs_List.MSPOSTDATE = itemCC.POSTDATE;
                                        bs_List.MERCHANTID = itemCC.MERCHANTID;
                                        bs_List.MSNOTE = itemCC.REMARK1;
                                        bs_List.MSAMOUNT = DrCrAmount;
                                        bs_List.MODIFIEDBY = currentUser;
                                        bs_List.MODIFIEDDATETIME = DateTime.Now;
                                        bs_List.MODIFIEDLOCATION = currentLocation;
                                        bs_List.TRANSACTIONBANKID = itemCC.BANKMASTERID;
                                        //sBRSEntities.SaveChanges();


                                        var recBankMerchHistory = sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Where(x => x.BANKMERCHSTMTID == bs_List.ID && x.ISACTIVE == 1).ToList();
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
                                            BANKMERCHSTMTID = bs_List.ID,
                                            BANKSTATEMENTID = null,
                                            MARCHANTSTATEMENTID = 0,
                                            DOCUMENTNO = null,
                                            BSTRANSACTIONDDATE = null,
                                            BSREMARK = null,
                                            BSAMOUNT = 0,
                                            STATUS = 1005,
                                            ISACTIVE = 1,
                                            MSPOSTDATE = null,
                                            MERCHANTID = null,
                                            MSNOTE = null,
                                            MSAMOUNT = DrCrAmount,
                                            DRCRTYPE = itemCC.DR_CR_TYPE,
                                            CREATEDBY = currentUser,
                                            CREATEDDATETIME = DateTime.Now,
                                            CREATEDLOCATION = currentLocation,
                                            TRANSACTIONBANKID = itemCC.BANKMASTERID

                                        };
                                        sBRSEntities.TBL_BANKMERCHANTSTMT_HISTORY.Add(tBL_BankMerchantStmtHistory);
                                        sBRSEntities.SaveChanges();
                                    }
                                }
                            }

                            sBRSEntities.SaveChanges();
                        }

                        
                        success = true;
                    }
                    else
                    {
                        success = false;
                    }
                    var tbl_seriaeq = sBRSEntities.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.PREFIX == "MMC" && x.SEQUENCE == bankID);
                    if (tbl_seriaeq != null)
                    {
                        tbl_seriaeq.CURMONTH = 0;
                    }
                    sBRSEntities.SaveChanges();
                    transaction.Commit();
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
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchStatementCtrlLogic", "UpdateBankMerchantStatementMaching");
                }
            }
            return success;
        }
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchStatementCtrlLogic", "GetBankMasterList");
                return tbl_BANKMASTERList;
            }
        }
    }
    public struct TransactionMatchUnmatch
    {
        public TBL_BANKMERCHANTSTATEMENT TblBankMerchantStatement { get; set; }
        public bool IsSelected { get; set; }
    }

}

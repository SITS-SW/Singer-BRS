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

    public class RecMerchantCreditCardStatementCtrlLogic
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecMerchantCreditCardStatementCtrl", "GetBankMasterList");
                return tbl_BANKMASTERList;
            }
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
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecMerchantCreditCardStatementCtrl", "IsOngoingMerchantMatching");
                }

            }

            return success;
        }
        public bool UpdateMerchantCCTransactions(int bankID, DateTime? reconcileDate, DateTime? reconcileToDate, string currentUser, string currentLocation)
        {
            List<TBL_MSUPLOADDETAIL> listMSUploadBreakDown = new List<TBL_MSUPLOADDETAIL>();
            List<TBL_CCSUPLOADDETAIL> listCCUploadDetails = new List<TBL_CCSUPLOADDETAIL>();
            List<TransactionMatchUnmatchMerchantCC> listAll = new List<TransactionMatchUnmatchMerchantCC>();
            var tBL_MerchantCCStatement = new TBL_MERCHANTCCSTATEMENT();
            decimal totalAmount = 0,ccAmount = 0;
            int matchStatus = 0;
            bool success = false;
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    listCCUploadDetails = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.MCCSTATUS == 0|| x.MCCSTATUS == 1020 || x.MCCSTATUS == 1025) && x.POSTDATE >= reconcileDate && x.POSTDATE <= reconcileToDate && x.BANKMASTERID == bankID).OrderBy(x => x.POSTDATE).ToList();

                    if (listCCUploadDetails.Any())
                    {
                        foreach (var itemCC in listCCUploadDetails)
                        {
                            TransactionMatchUnmatchMerchantCC tempTnxMatchUnmatch = new TransactionMatchUnmatchMerchantCC();

                            var maxTnxDate = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.POSTDATE < itemCC.POSTDATE && (x.MCCSTATUS == 0 || x.MCCSTATUS == 1025) && x.MERCHANTID == itemCC.MERCHANTID)
                            .OrderByDescending(s => s.POSTDATE).FirstOrDefault();

                            if (maxTnxDate != null)
                            {
                                listMSUploadBreakDown = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.MCCSTATUS == 0 || x.MCCSTATUS == 1025) && x.POSTDATE >= maxTnxDate.POSTDATE && x.POSTDATE <= maxTnxDate.POSTDATE
                                && x.BANKMASTERID == bankID && x.MERCHANTID == itemCC.MERCHANTID).ToList();
                                if (listMSUploadBreakDown.Any())
                                {
                                    totalAmount = Convert.ToDecimal(listMSUploadBreakDown.Where(x => x.MERCHANTID == itemCC.MERCHANTID).Select(x => x.NETAMOUNT).Sum().ToString());

                                    if (itemCC.DR_CR_TYPE == 1)
                                    {
                                        if (totalAmount == itemCC.CREDITAMOUNT)
                                        {
                                            matchStatus = 1;
                                            ccAmount = Convert.ToDecimal(itemCC.CREDITAMOUNT);
                                        }
                                        else
                                        {
                                            matchStatus = 2;
                                            ccAmount = Convert.ToDecimal(itemCC.CREDITAMOUNT);
                                        }
                                    }
                                    if (itemCC.DR_CR_TYPE == 2)
                                    {
                                        if (totalAmount == (itemCC.DEBITAMOUNT * -1))
                                        {
                                            matchStatus = 1;
                                            ccAmount = Convert.ToDecimal(itemCC.DEBITAMOUNT);
                                        }
                                        else
                                        {
                                            matchStatus = 2;
                                            ccAmount = Convert.ToDecimal(itemCC.DEBITAMOUNT);
                                        }
                                    }

                                    if (matchStatus == 1)
                                    {


                                        var BatchRev = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.NOTE == "CCR" && x.REFERENCEID == itemCC.ID);

                                        var BatchRevMatch = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.NOTE == "CCM" && x.REFERENCEID == itemCC.ID);


                                        var BSdetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE==1 && x.CCUPLOADDETAILID == itemCC.ID && (x.BMSTATUS == 1000 || x.BMSTATUS == 1035));
                                        //  if (BatchRev != null && BSdetail != null && BatchRevMatch == null) previous

                                        if (BatchRev != null && BSdetail != null)
                                        {
                                            var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();
                                            var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "CCM").FirstOrDefault();
                                            var BatchNo = "CM" + DateTime.Now.Year + DateTime.Now.Month + tBL_SERIALSEQUENCE.SEQUENCE;

                                            tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "CC", TRANSACTIONBANKID = itemCC.BANKMASTERID, BATCHNO = BatchNo, AMOUNT = BatchRev.AMOUNT * -1, STATUS = 3000, NOTE = "CCM", CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = DateTime.Now, TODATE = DateTime.Now, REFERENCEID = itemCC.ID, REFBATCHID = BatchRev.REFBATCHID };

                                            sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                                            tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                            sBRSEntities.SaveChanges();

                                            var tBL_BATCHENTRYDETAIL = new TBL_BATCHENTRYDETAIL { BATCHTYPE = "CC", BATCHENTRYMASTERID = tBL_BATCHENTRYMASTER.ID, TRANSACTIONBANKID = itemCC.BANKMASTERID, BATCHNO = BatchNo, AMOUNT = BatchRev.AMOUNT * -1, STATUS = 3000, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                            sBRSEntities.TBL_BATCHENTRYDETAIL.Add(tBL_BATCHENTRYDETAIL);
                                        }
                                        itemCC.MCCSTATUS = 1015;
                                        itemCC.MODIFIEDBY = currentUser;
                                        itemCC.MODIFIEDDATETIME = DateTime.Now;
                                        itemCC.MODIFIEDLOCATION = currentLocation;


                                        var Mcc_List = sBRSEntities.TBL_MERCHANTCCSTATEMENT.FirstOrDefault(x => x.CCUPLOADDETAILID == itemCC.ID);
                                        if (Mcc_List == null)
                                        {
                                            tBL_MerchantCCStatement = new TBL_MERCHANTCCSTATEMENT
                                            {
                                                CCUPLOADDETAILID = itemCC.ID,
                                                BANKMASTERID = itemCC.BANKMASTERID,
                                                POSTDATE = itemCC.POSTDATE,
                                                MERCHANTID = itemCC.MERCHANTID,
                                                AMOUNT = totalAmount,
                                                DR_CR_TYPE = itemCC.DR_CR_TYPE,
                                                TRANSACTIONMATCHEDDATE = DateTime.Now,
                                                STATUS = 1015,
                                                ISACTIVE = 1,
                                                ISDELETE = 0,
                                                REMARK1 = itemCC.REMARK1,
                                                CREATEDBY = currentUser,
                                                CREATEDDATETIME = DateTime.Now,
                                                CREATEDLOCATION = currentLocation,
                                                MODIFIEDBY = currentUser,
                                                MODIFIEDDATETIME = DateTime.Now,
                                                MODIFIEDLOCATION = currentLocation

                                            };
                                            sBRSEntities.TBL_MERCHANTCCSTATEMENT.Add(tBL_MerchantCCStatement);
                                            sBRSEntities.SaveChanges();
                                        }
                                        else
                                        {
                                            Mcc_List.BANKMASTERID = itemCC.BANKMASTERID;
                                            Mcc_List.POSTDATE = itemCC.POSTDATE;
                                            Mcc_List.MERCHANTID = itemCC.MERCHANTID;
                                            Mcc_List.AMOUNT = totalAmount;
                                            Mcc_List.DR_CR_TYPE = itemCC.DR_CR_TYPE;
                                            Mcc_List.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                            Mcc_List.STATUS = 1015;
                                            Mcc_List.ISACTIVE = 1;
                                            Mcc_List.REMARK1 = itemCC.REMARK1;
                                            Mcc_List.MODIFIEDBY = currentUser;
                                            Mcc_List.MODIFIEDDATETIME = DateTime.Now;
                                            Mcc_List.MODIFIEDLOCATION = currentLocation;
                                        }
                                        sBRSEntities.SaveChanges();

                                        foreach (var itemMS in listMSUploadBreakDown.Where(x => x.MERCHANTID == itemCC.MERCHANTID))
                                        {

                                            var recDetai = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.STATEMENTID == itemMS.ID && x.TRANSACTIONPAYMENTMODE == 1 && (x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 510 || x.STATUS == 625));
                                            if (recDetai != null && (itemCC.BMSTATUS == 1000 || itemCC.BMSTATUS== 1035))
                                            {
                                                var bankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.RECONCILEGLDETAILID == recDetai.ID && (x.BATCHID != 0 && x.BATCHID != null) && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                if (bankChange != null)
                                                {
                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = bankChange.RECONCILEGLDETAILID, PREVBANKID = bankChange.PREVBANKID, CURRENTBANKID = bankChange.CURRENTBANKID, AMOUNT = bankChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = itemMS.ID ,BATCHREFID=bankChange.BATCHID};
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }

                                                var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == recDetai.ID && (x.BATCHID != 0 && x.BATCHID != null) && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                if (valueChange != null)
                                                {
                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = recDetai.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = itemMS.ID,BATCHREFID = valueChange.BATCHID };
                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                }
                                            }
                                            itemMS.MCCSTATUS = 1015;
                                            itemMS.CCUPLOADDTLID = itemCC.ID;
                                            itemMS.MODIFIEDBY = currentUser;
                                            itemMS.MODIFIEDDATETIME = DateTime.Now;
                                            itemMS.MODIFIEDLOCATION = currentLocation;
                                        }
                                        sBRSEntities.SaveChanges();

                                    }
                                    else
                                    {
                                        if (itemCC.DR_CR_TYPE == 1)
                                        {

                                        }
                                        else
                                        {
                                            ccAmount = ccAmount * -1;
                                        }


                                        if (itemCC.MCCSTATUS == 0 || itemCC.MCCSTATUS == 1020 || itemCC.MCCSTATUS == 1025)
                                        {
                                            itemCC.MCCSTATUS = 1020;
                                            itemCC.MODIFIEDBY = currentUser;
                                            itemCC.MODIFIEDDATETIME = DateTime.Now;
                                            itemCC.MODIFIEDLOCATION = currentLocation;
                                        }
                                        sBRSEntities.SaveChanges();

                                        var Mcc_List = sBRSEntities.TBL_MERCHANTCCSTATEMENT.FirstOrDefault(x => x.CCUPLOADDETAILID == itemCC.ID);
                                        if (Mcc_List == null)
                                        {
                                            
                                            tBL_MerchantCCStatement = new TBL_MERCHANTCCSTATEMENT
                                            {
                                                CCUPLOADDETAILID = itemCC.ID,
                                                BANKMASTERID = itemCC.BANKMASTERID,
                                                POSTDATE = itemCC.POSTDATE,
                                                MERCHANTID = itemCC.MERCHANTID,
                                                
                                                AMOUNT = ccAmount,
                                                DR_CR_TYPE = itemCC.DR_CR_TYPE,
                                                TRANSACTIONMATCHEDDATE = DateTime.Now,
                                                STATUS = 1020,
                                                ISACTIVE = 1,
                                                ISDELETE = 0,
                                                REMARK1 = itemCC.REMARK1,
                                                CREATEDBY = currentUser,
                                                CREATEDDATETIME = DateTime.Now,
                                                CREATEDLOCATION = currentLocation,
                                                MODIFIEDBY = currentUser,
                                                MODIFIEDDATETIME = DateTime.Now,
                                                MODIFIEDLOCATION = currentLocation

                                            };
                                            sBRSEntities.TBL_MERCHANTCCSTATEMENT.Add(tBL_MerchantCCStatement);
                                            sBRSEntities.SaveChanges();
                                        }
                                        else
                                        {
                                          
                                            Mcc_List.STATUS = 1020;
                                            Mcc_List.ISACTIVE = 1;
                                            Mcc_List.MODIFIEDBY = currentUser;
                                            Mcc_List.MODIFIEDDATETIME = DateTime.Now;
                                            Mcc_List.MODIFIEDLOCATION = currentLocation;
                                        }
                                        sBRSEntities.SaveChanges();
                                    }
                                }
                            }
                            else
                            {
                               

                                if (itemCC.MCCSTATUS == 0 || itemCC.MCCSTATUS == 1020 || itemCC.MCCSTATUS == 1025)
                                {
                                    itemCC.MCCSTATUS = 1020;
                                    itemCC.MODIFIEDBY = currentUser;
                                    itemCC.MODIFIEDDATETIME = DateTime.Now;
                                    itemCC.MODIFIEDLOCATION = currentLocation;
                                }
                                sBRSEntities.SaveChanges();
                                if (itemCC.DR_CR_TYPE == 1)
                                {
                                    ccAmount = Convert.ToDecimal(itemCC.CREDITAMOUNT);
                                }
                                else
                                {
                                    ccAmount = Convert.ToDecimal(itemCC.DEBITAMOUNT);
                                    ccAmount = ccAmount * -1;
                                }
                                var Mcc_List = sBRSEntities.TBL_MERCHANTCCSTATEMENT.FirstOrDefault(x => x.CCUPLOADDETAILID == itemCC.ID);
                                if (Mcc_List == null)
                                {

                                    tBL_MerchantCCStatement = new TBL_MERCHANTCCSTATEMENT
                                    {
                                        CCUPLOADDETAILID = itemCC.ID,
                                        BANKMASTERID = itemCC.BANKMASTERID,
                                        POSTDATE = itemCC.POSTDATE,
                                        MERCHANTID = itemCC.MERCHANTID,
                                        AMOUNT = ccAmount,
                                        DR_CR_TYPE = itemCC.DR_CR_TYPE,
                                        TRANSACTIONMATCHEDDATE = DateTime.Now,
                                        STATUS = 1020,
                                        ISACTIVE = 1,
                                        ISDELETE = 0,
                                        REMARK1 = itemCC.REMARK1,
                                        CREATEDBY = currentUser,
                                        CREATEDDATETIME = DateTime.Now,
                                        CREATEDLOCATION = currentLocation,
                                        MODIFIEDBY = currentUser,
                                        MODIFIEDDATETIME = DateTime.Now,
                                        MODIFIEDLOCATION = currentLocation

                                    };
                                    sBRSEntities.TBL_MERCHANTCCSTATEMENT.Add(tBL_MerchantCCStatement);
                                    sBRSEntities.SaveChanges();
                                }
                                else
                                {
                                   
                                  
                                    Mcc_List.STATUS = 1020;
                                    Mcc_List.MODIFIEDBY = currentUser;
                                    Mcc_List.MODIFIEDDATETIME = DateTime.Now;
                                    Mcc_List.MODIFIEDLOCATION = currentLocation;
                                }
                                sBRSEntities.SaveChanges();
                            }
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
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecBankMerchStatementCtrlLogic", "GetRecMatchUnmatchTransactions");
                }
            }
            return success;
        }
    }

    public struct TransactionMatchUnmatchMerchantCC
    {
        public int MId { get; set; }
        public int CCId { get; set; }
        public string MerchantIDMS { get; set; }
        public string MerchantIDCC { get; set; }
        public string Note { get; set; }
        public decimal CCAmount { get; set; }
        public decimal MSAmount { get; set; }
        public string MSAmountStr { get; set; }
        public int MatchStatus { get; set; }
        public DateTime MerchantTnxDate { get; set; }
        public string MerchantTnxDateStr { get; set; }
        public string MatchStatusDesc { get; set; }
        public DateTime CCTnxDate { get; set; }
        public string CC_Remarks { get; set; }
        public string CCAmountStr { get; set; }
        public string CCTnxDateStr { get; set; }


    }
}

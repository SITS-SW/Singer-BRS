using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SITS.SIN.BRS.DA;
using SITS.EKR.Logic.Utility;
namespace SITS.SIN.BRS.BL.Controller
{

    public class TransactionBookingCtrlLogic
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionBookingCtrlLogic", "GetBankMasterList");
                return tbl_BANKMASTERList;
            }
        }

        public List<TBL_TRANSACTIONBOOKING> SerachExistingBooking(string documentNo, string UserId)
        {
            var TBL_TRANSACTIONBOOKINGList = new List<TBL_TRANSACTIONBOOKING>();

            try
            {
                TBL_TRANSACTIONBOOKINGList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.STATUS==100 && x.POINO == documentNo).ToList();

                return TBL_TRANSACTIONBOOKINGList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionBookingCtrlLogic", "SerachExistingBooking");
                return TBL_TRANSACTIONBOOKINGList;
            }
        }

        public bool CheckIsUnbookable(string userId)
        {


            try
            {
                var tblApprover = sBRSEntities.TBL_APPROVER.FirstOrDefault(x => x.ISACTIVE == 1 && x.APPROVERID.ToLower() == userId.ToLower() && x.APPROVERTYPE == "UNBOOK" && x.APPROVERLEVEL == "TB");
                if (tblApprover != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionBookingCtrlLogic", "CheckIsUnbookable");
                return false;
            }
        }

        //public List<TBL_RECONCILEGLDETAIL> GetUnmatchTnxForTnxBooking()
        //{
        //    var listReconcileGLDtls = new List<TBL_RECONCILEGLDETAIL>();

        //    try
        //    {
        //        listReconcileGLDtls = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.STATUS == 5).ToList();

        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionBookingCtrlLogic", "GetBankMasterList");
        //    }
        //    return listReconcileGLDtls;
        //}


        //public List<TransactionBookingEntity> GetUnmatchTnxForTnxBooking()

        //{
        //    var listReconcileGLDtls = new List<TransactionBookingEntity>();

        //    try
        //    {
        //        var listRecDtls = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && (x.STATUS == 0)).ToList();
        //        listReconcileGLDtls.AddRange(listRecDtls.Select(item => new TransactionBookingEntity
        //        {
        //            TblBsUploadDetail = item,
        //            POINumber = string.Empty,
        //            Comment = string.Empty,
        //            IsSelected = false,
        //        }));
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionBookingCtrlLogic", "GetUnmatchTnxForTnxBookingSample");
        //    }
        //    return listReconcileGLDtls;
        //}

        public List<TransactionBookingEntity> GetUnmatchTnxForByBankID(int bankID, string DocumentNo, string fromDate, string toDate, decimal fromAmount, decimal toAmount, string Authcode)
        {
            var listReconcileGLDtls = new List<TransactionBookingEntity>();
            var listRecBSUploadDtls = new List<TBL_BSUPLOADDETAIL>();
            var listRecCCUploadDtls = new List<TBL_MSUPLOADDETAIL>();
            TransactionBookingEntity tempListBS = new TransactionBookingEntity();
            TransactionBookingEntity tempListCC = new TransactionBookingEntity();
            try
            {
                if (bankID != 0)
                {
                    DateTime from_Date = DateTime.Now, to_Date = DateTime.Now;
                    if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                    {
                        DateTime fromTnxDate, toTnxDate;
                        if (DateTime.TryParse(fromDate, out fromTnxDate))
                            from_Date = fromTnxDate;
                        if (DateTime.TryParse(toDate, out toTnxDate))
                            to_Date = toTnxDate;

                        if (to_Date >= from_Date)
                        {
                            if (!string.IsNullOrEmpty(DocumentNo))
                            {
                                listRecBSUploadDtls = sBRSEntities.TBL_BSUPLOADDETAIL.
                                Where(x => ( x.ISACTIVE ==1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 290 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 295 || x.STATUS == 505 || x.STATUS == 525 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620) && x.BANKMASTERID == bankID)
                                && (x.DOCUMENTNO.ToLower().Contains(DocumentNo.ToLower())
                                && (x.TRANSACTIONDATE >= from_Date && x.TRANSACTIONDATE <= to_Date)
                                && ((x.CREDITAMOUNT >= fromAmount && x.CREDITAMOUNT <= toAmount)
                                || (x.DEBITAMOUNT >= fromAmount && x.DEBITAMOUNT <= toAmount)))).ToList();


                                listRecCCUploadDtls = sBRSEntities.TBL_MSUPLOADDETAIL.
                                Where(x => (x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 290 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 295 || x.STATUS == 505 || x.STATUS == 630 || x.STATUS == 525 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620)
                                && x.BANKMASTERID == bankID) && (x.CARDSUFFIX.ToLower().Contains(DocumentNo.ToLower())
                                && (x.POSTDATE >= from_Date && x.POSTDATE <= to_Date)
                                && (x.GROSSAMOUNT >= fromAmount && x.GROSSAMOUNT <= toAmount))).ToList();

                            }
                            else
                            {
                                listRecBSUploadDtls = sBRSEntities.TBL_BSUPLOADDETAIL.
                               Where(x => (x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 290 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 630 || x.STATUS == 525 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620) && x.BANKMASTERID == bankID)
                               && (x.TRANSACTIONDATE >= from_Date && x.TRANSACTIONDATE <= to_Date)
                               && ((x.CREDITAMOUNT >= fromAmount && x.CREDITAMOUNT <= toAmount)
                               || (x.DEBITAMOUNT >= fromAmount && x.DEBITAMOUNT <= toAmount))).ToList();


                                listRecCCUploadDtls = sBRSEntities.TBL_MSUPLOADDETAIL.
                                Where(x => (x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 290 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 630 || x.STATUS == 525 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620) && x.BANKMASTERID == bankID)
                                && (x.POSTDATE >= from_Date && x.POSTDATE <= to_Date)
                                && (x.GROSSAMOUNT >= fromAmount && x.GROSSAMOUNT <= toAmount)).ToList();
                            }
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(DocumentNo))
                        {
                            listRecBSUploadDtls = sBRSEntities.TBL_BSUPLOADDETAIL.
                        Where(x => (x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 290 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 630 || x.STATUS == 525 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620) && x.BANKMASTERID == bankID) && ((x.CREDITAMOUNT >= fromAmount && x.CREDITAMOUNT <= toAmount)
                        || (x.DEBITAMOUNT >= fromAmount && x.DEBITAMOUNT <= toAmount))
                        && (x.DOCUMENTNO.ToLower() == DocumentNo.ToLower())).ToList();


                            listRecCCUploadDtls = sBRSEntities.TBL_MSUPLOADDETAIL.
                            Where(x => (x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 290 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 630 || x.STATUS == 525 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620) && x.BANKMASTERID == bankID) && (x.GROSSAMOUNT >= fromAmount && x.GROSSAMOUNT <= toAmount)
                            && (x.CARDSUFFIX.ToLower() == DocumentNo.ToLower())).ToList();
                        }
                        else
                        {
                            listRecBSUploadDtls = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => (x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 290 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 630 || x.STATUS == 525 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620) && x.BANKMASTERID == bankID) && ((x.CREDITAMOUNT >= fromAmount && x.CREDITAMOUNT <= toAmount)
                            || (x.DEBITAMOUNT >= fromAmount && x.DEBITAMOUNT <= toAmount))).ToList();


                            listRecCCUploadDtls = sBRSEntities.TBL_MSUPLOADDETAIL.
                            Where(x => (x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 290 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 630 || x.STATUS == 525 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620) && x.BANKMASTERID == bankID) && (x.GROSSAMOUNT >= fromAmount && x.GROSSAMOUNT <= toAmount)).ToList();
                        }

                    }

                    foreach (var itemBS in listRecBSUploadDtls)
                    {
                        tempListBS.BS_ID = itemBS.ID;
                        tempListBS.CC_ID = 0;
                        tempListBS.BS_CC_Type = 1;//BankStatementType
                        tempListBS.DebitAmount = Convert.ToDecimal(itemBS.DEBITAMOUNT);
                        tempListBS.CreditAmount = Convert.ToDecimal(itemBS.CREDITAMOUNT);
                        tempListBS.BankID = Convert.ToDecimal(itemBS.BANKMASTERID);
                        tempListBS.TransactionDate = itemBS.TRANSACTIONDATE.ToString();
                        tempListBS.TransactionDateDisplay = Convert.ToDateTime(itemBS.TRANSACTIONDATE);
                        tempListBS.PostDate = itemBS.TRANSACTIONDATE.ToString();
                        tempListBS.DocumentNo = itemBS.DOCUMENTNO;
                        tempListBS.Remarks = itemBS.DESCRIPTION;
                        tempListBS.Dr_Cr_Type = Convert.ToDecimal(itemBS.DR_CR_TYPE);
                        tempListBS.POINumber = string.Empty;
                        tempListBS.Comment = string.Empty;
                        tempListBS.IsSelected = false;

                        listReconcileGLDtls.Add(tempListBS);

                    }
                    foreach (var itemCC in listRecCCUploadDtls)
                    {
                        tempListCC.BS_ID = 0;
                        tempListCC.CC_ID = itemCC.ID;
                        tempListCC.BS_CC_Type = 2;//CCStatementType
                      
                       
                        tempListCC.BankID = Convert.ToDecimal(itemCC.BANKMASTERID);
                        tempListCC.TransactionDate = itemCC.POSTDATE.ToString();
                        tempListCC.TransactionDateDisplay = Convert.ToDateTime(itemCC.POSTDATE);
                        tempListCC.PostDate = itemCC.POSTDATE.ToString();
                        tempListCC.DocumentNo = itemCC.CARDSUFFIX;
                        tempListCC.Remarks = itemCC.REMARKS;
                        if (itemCC.GROSSAMOUNT > 0)
                        {
                            tempListCC.Dr_Cr_Type = 1;
                            tempListCC.CreditAmount = Convert.ToDecimal(itemCC.GROSSAMOUNT);
                            tempListCC.DebitAmount = 0;
                        }
                        else
                        {
                            tempListCC.Dr_Cr_Type = 2;
                            tempListCC.DebitAmount = Convert.ToDecimal(itemCC.GROSSAMOUNT);
                            tempListCC.CreditAmount = 0;
                        }
                        
                        tempListCC.POINumber = string.Empty;
                        tempListCC.Comment = string.Empty;
                        tempListCC.IsSelected = false;

                        listReconcileGLDtls.Add(tempListCC);

                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionBookingCtrlLogic", "GetUnmatchTnxForByBankID");
            }
            return listReconcileGLDtls;
        }


        public string UpdateTransactionBooking(List<TransactionBookingEntity> listTnxUnmatchBooking, string currentUser, string currentLocation)
        {
            var success = "";
            decimal DrCrAmount = 0;
            var reconcileDetail = new TBL_BSUPLOADDETAIL();
            var reconcileCrediCardDetail = new TBL_MSUPLOADDETAIL();
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    if (currentUser !="" && currentUser != null)
                    {
                        var poiEmptylist = listTnxUnmatchBooking.Where(x => x.POINumber == null).ToList();
                        var POINo = "";
                        var POINew = "";
                        if (poiEmptylist.Count > 0)
                        {
                            var BankId = listTnxUnmatchBooking[0].BankID;
                            var bankCode = sBRSEntities.TBL_BANKMASTER.Find(BankId).BANKCODE;
                            var curMonth = DateTime.Now.Month;
                            var tabSerSeq = sBRSEntities.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.PREFIX == bankCode);
                            if (tabSerSeq != null)
                            {
                                if (tabSerSeq.CURMONTH == curMonth)
                                {

                                }
                                else
                                {
                                    tabSerSeq.CURMONTH = curMonth;
                                    tabSerSeq.SEQUENCE = 1;
                                }
                            }
                            else
                            {
                                var tBL_SERIALSEQUENCE = new TBL_SERIALSEQUENCE
                                {
                                    TYPE = "TB",
                                    PREFIX = bankCode,
                                    SEQUENCE = 1,
                                    CURMONTH = curMonth
                                };
                                sBRSEntities.TBL_SERIALSEQUENCE.Add(tBL_SERIALSEQUENCE);
                                sBRSEntities.SaveChanges();
                            }

                            var serialSeq = sBRSEntities.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.PREFIX == bankCode);


                            POINo = bankCode + DateTime.Now.ToString("yy") + DateTime.Now.Month + serialSeq.SEQUENCE;
                            success = POINo;
                            POINew = "";
                            serialSeq.SEQUENCE = serialSeq.SEQUENCE + 1;

                        }

                        foreach (var item in listTnxUnmatchBooking)
                        {
                            if (item.POINumber == "" || item.POINumber == null)
                            {
                                POINew = POINo;
                            }
                            else
                            {
                                POINew = item.POINumber;
                            }

                            if (item.Dr_Cr_Type == 1)
                            {
                                DrCrAmount = Convert.ToDecimal(item.CreditAmount);
                            }
                            else
                            {
                                DrCrAmount = Convert.ToDecimal(item.DebitAmount);
                            }

                            if (item.BS_CC_Type == 1)
                            {
                                var TnxBookedList = new TBL_TRANSACTIONBOOKING
                                {
                                    BANKID = item.BankID,
                                    TRANSACTIONDATE = Convert.ToDateTime(item.TransactionDate),
                                    DOCUMENTNO = item.DocumentNo,
                                    REMARK = item.Remarks,
                                    AMOUNT = DrCrAmount,
                                    NOTE = item.Comment,
                                    POINO = POINew,
                                    STATUS = 100,
                                    ISACTIVE = 1,
                                    CREATEDBY = currentUser,
                                    CREATEDDATETIME = DateTime.Now,
                                    CREATEDLOCATION = currentLocation,
                                    MODIFIEDBY = currentUser,
                                    MODIFIEDDATETIME = DateTime.Now,
                                    MODIFIEDLOCATION = currentLocation,
                                    DR_CR_TYPE = item.Dr_Cr_Type,
                                    STATEMENTID = item.BS_ID,
                                    STATEMENTTYPE = "BS"

                                };

                                sBRSEntities.TBL_TRANSACTIONBOOKING.Add(TnxBookedList);
                                reconcileDetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.BS_ID); //&& x.TRANSACTIONDATE == item.PostDate

                                reconcileDetail.STATUS = 100;
                                reconcileDetail.MODIFIEDBY = currentUser;
                                reconcileDetail.MODIFIEDDATETIME = DateTime.Now;
                                reconcileDetail.MODIFIEDLOCATION = currentLocation;
                            }
                            else
                            {
                                var TnxBookedList = new TBL_TRANSACTIONBOOKING
                                {
                                    BANKID = item.BankID,
                                    TRANSACTIONDATE = Convert.ToDateTime(item.PostDate),
                                    DOCUMENTNO = item.DocumentNo,
                                    REMARK = item.Remarks,
                                    AMOUNT = DrCrAmount,
                                    NOTE = item.Comment,
                                    POINO = POINew,
                                    STATUS = 100,
                                    ISACTIVE = 1,
                                    CREATEDBY = currentUser,
                                    CREATEDDATETIME = DateTime.Now,
                                    CREATEDLOCATION = currentLocation,
                                    MODIFIEDBY = currentUser,
                                    MODIFIEDDATETIME = DateTime.Now,
                                    MODIFIEDLOCATION = currentLocation,
                                    DR_CR_TYPE = item.Dr_Cr_Type,
                                    STATEMENTID = item.CC_ID,
                                    STATEMENTTYPE = "CC"
                                };

                                sBRSEntities.TBL_TRANSACTIONBOOKING.Add(TnxBookedList);
                                reconcileCrediCardDetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.CC_ID); //&& x.POSTDATE == item.PostDate

                                reconcileCrediCardDetail.STATUS = 100;
                                reconcileCrediCardDetail.MODIFIEDBY = currentUser;
                                reconcileCrediCardDetail.MODIFIEDDATETIME = DateTime.Now;
                                reconcileCrediCardDetail.MODIFIEDLOCATION = currentLocation;
                            }
                        }
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                    }
                    else
                    {
                        success = "Error";
                    }
                 
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    success = "Error";
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionBookingCtrlLogic", "UpdateTransactionBooking");
                }
            }

            return success;
        }

        public bool CheckCurMonth(int curMonth)
        {

            try
            {
                //var curMonth = sBRSEntities.tbl_
            }
            catch (Exception)
            {

                throw;
            }
            return true;
        }
        public bool CheckSaveApproval(List<TransactionBookingEntity> listTnxUnmatchBooking, string currentUser, string currentLocation)
        {
            var success = true;
            decimal DrCrAmount = 0;
            var reconcileDetail = new TBL_BSUPLOADDETAIL();
            var reconcileCrediCardDetail = new TBL_MSUPLOADDETAIL();
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                 

                    foreach (var item in listTnxUnmatchBooking)
                    {
                        var existMatchePoiNo = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.ISACTIVE == 1 && x.STATUS != 100 && x.POINO == item.POINumber);
                        if (existMatchePoiNo != null)
                        {
                            success = false;
                            return success;
                        }
                    }
                   
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    success = false;
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionBookingCtrlLogic", "UpdateTransactionBooking");
                }
            }

            return success;
        }
        
        public bool RemoveSelectedTrans(List<TBL_TRANSACTIONBOOKING> listTnxRemove, string currentUser, string currentLocation)
        {
            var success = false;
         
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    foreach (var item in listTnxRemove)
                    {
                        var transBokking = sBRSEntities.TBL_TRANSACTIONBOOKING.Find(item.ID);
                        if (transBokking!=null)
                        {
                            transBokking.ISACTIVE = 0;
                            transBokking.MODIFIEDBY = currentUser;
                            transBokking.MODIFIEDLOCATION = currentLocation;
                            transBokking.MODIFIEDDATETIME = DateTime.Now;
                        }
                        if (item.STATEMENTTYPE == "BS")
                        {
                            var BsUploadDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(item.STATEMENTID);
                            if (BsUploadDetail != null)
                            {
                                BsUploadDetail.STATUS = 0;
                                BsUploadDetail.MODIFIEDBY = currentUser;
                                BsUploadDetail.MODIFIEDLOCATION = currentLocation;
                                BsUploadDetail.MODIFIEDDATETIME = DateTime.Now;
                            }
                        }
                        else if (item.STATEMENTTYPE == "CC")
                        {
                            var CCUploadDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(item.STATEMENTID);
                            if (CCUploadDetail != null)
                            {
                                CCUploadDetail.STATUS = 0;
                                CCUploadDetail.MODIFIEDBY = currentUser;
                                CCUploadDetail.MODIFIEDLOCATION = currentLocation;
                                CCUploadDetail.MODIFIEDDATETIME = DateTime.Now;
                            }
                        }
                        
                    }
                    sBRSEntities.SaveChanges();
                    transaction.Commit();
                    success = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    success = false;
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionBookingCtrlLogic", "RemoveSelectedTrans");
                }
            }

            return success;
        }
    }

    public struct TransactionBookingEntity
    {
        //public TBL_BSUPLOADDETAIL TblBsUploadDetail { get; set; }
        public decimal BS_CC_Type { get; set; }
        public decimal BS_ID { get; set; }
        public decimal CC_ID { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string Remarks { get; set; }
        public decimal BankID { get; set; }
        public string TransactionDate { get; set; }
        public string PostDate { get; set; }
        public string DocumentNo { get; set; }
        public decimal Dr_Cr_Type { get; set; }
        public bool IsSelected { get; set; }
        public string POINumber { get; set; }
        public string Comment { get; set; }
        public DateTime TransactionDateDisplay { get; set; }
    }


}

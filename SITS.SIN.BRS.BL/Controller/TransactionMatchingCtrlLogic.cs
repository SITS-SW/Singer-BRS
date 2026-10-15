using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Security.AccessControl;
using System.Drawing;
using System.Data.Entity;

namespace SITS.SIN.BRS.BL.Controller
{
    public class TransactionMatchingCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BANKMASTER> GetActiveBankMaster(string EmployeeType, string CurrentUser)
        {
            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();
            var BankList = new List<TBL_BANKMASTER>();
            try
            {
                if (EmployeeType == "Tresury")
                {
                    tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();
                    tBL_BANKMASTERList.Add(new TBL_BANKMASTER { ID = 0, NAME = "ALL", GLCODE = "", ISACTIVE = 1 });
                    BankList = tBL_BANKMASTERList.OrderBy(x => x.ID).Where(x => x.ISACTIVE == 1).ToList();
                }
                else if (EmployeeType == "Finance")
                {
                    tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();
                    var userAccesBankList = sBRSEntities.TBL_USERBANKACCESS.Where(x => x.NAME == CurrentUser).ToList();
                    BankList = tBL_BANKMASTERList.Where(x => userAccesBankList.Any(y => y.BANKMASTERID == x.ID)).ToList();
                }
                return BankList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionMatchingCtrlLogic", "GetActiveBankMaster");
                return BankList;
            }
        }
        public List<TBL_BANKMASTER> GetTransactionBankMaster(int bankid)
        {
            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();

            try
            {
                tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1 && x.ID != bankid).ToList();
                return tBL_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionMatchingCtrlLogic", "GetTransactionBankMaster");
                return tBL_BANKMASTERList;
            }
        }
        public List<TBL_UNDERREMITANCEREASON> GetActiveReasonList()
        {
            var tBL_ReasonList = new List<TBL_UNDERREMITANCEREASON>();
            var orderedReasonList = new List<TBL_UNDERREMITANCEREASON>();
            try
            {
                tBL_ReasonList = sBRSEntities.TBL_UNDERREMITANCEREASON.Where(x => x.ISACTIVE == 1).ToList();
                orderedReasonList = tBL_ReasonList.OrderBy(x => x.REASON).ToList();
                return orderedReasonList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionMatchingCtrlLogic", "GetActiveReasonList");
                return orderedReasonList;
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionMatchingCtrlLogic", "GetActivePaymentTypeList");
                return tBL_PAYMENTMODEList;
            }
        }
        public List<TBL_RSLPERIODMASTER> GetActiveRslPeriodList()
        {

            var tBL_RSLPERIODMASTERList = new List<TBL_RSLPERIODMASTER>();
            var tBL_RSLPERIODMASTERListRet = new List<TBL_RSLPERIODMASTER>();

            try
            {
                tBL_RSLPERIODMASTERList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1).ToList();
                tBL_RSLPERIODMASTERListRet = tBL_RSLPERIODMASTERList.OrderByDescending(x => x.STARTDATE).ToList();
                return tBL_RSLPERIODMASTERListRet;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionMatchingCtrlLogic", "GetActiveRslPeriodList");
                return tBL_RSLPERIODMASTERListRet;
            }
        }
        public bool ReserveTransActionsCheck()
        {


            try
            {
                var tblRecSummery = sBRSEntities.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.TYPE == "ProcessInProgress" && x.SEQUENCE == 1);
                if (tblRecSummery != null)
                {
                    return false;
                }
                else
                {
                    return true;
                }

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionMatchingCtrlLogic", "ReserveTransActionsCheck");
                return false;
            }
        }

        public bool CheckIsUnmatchable(string userId)
        {


            try
            {
                var tblApprover= sBRSEntities.TBL_APPROVER.FirstOrDefault(x => x.ISACTIVE == 1 && x.APPROVERID.ToLower() == userId.ToLower() && x.APPROVERTYPE=="UNMATCH" && x.APPROVERLEVEL=="TM");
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionMatchingCtrlLogic", "CheckIsUnmatchable");
                return false;
            }
        }
        public List<TBL_SITEMASTER> GetActiveSiteList()
        {

            var tBL_SITEMASTERList = new List<TBL_SITEMASTER>();

            try
            {

                tBL_SITEMASTERList = sBRSEntities.TBL_SITEMASTER.OrderBy(x => x.ID).Where(x => x.ISACTIVE == 1).ToList();
                tBL_SITEMASTERList.Add(new TBL_SITEMASTER { ID = 0, SITECODE = "00000", NAME = "ALL", DISTRICTID = 54, ISACTIVE = 1 });
                var SiteList = tBL_SITEMASTERList.OrderBy(x => x.SITECODE).Where(x => x.ISACTIVE == 1).ToList();
                return SiteList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionMatchingCtrlLogic", "GetActiveSiteList");
                return tBL_SITEMASTERList;
            }
        }


        public bool ClearReservation(string currentUser)
        {
            try
            {
                var AllReserveList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.RESERVEDBY == currentUser && x.RESSTATUS == 1).ToList();

                if (AllReserveList != null)
                {
                    if (AllReserveList.Count > 0)
                    {
                        foreach (var Ritem in AllReserveList)
                        {
                            Ritem.RESSTATUS = 0;
                            Ritem.RESERVEDBY = "";
                        }
                    }
                }
                sBRSEntities.SaveChanges();

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionMatchingCtrlLogic", "ClearReservation");
                return false;
            }
            return true;
        }



        public bool ProcessTransActions(List<TransactionMatchingEntity> TransactioList, string currentUser, string currentLocation, string employeeType)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (employeeType == "Tresury")
                        {
                            foreach (var item in TransactioList)
                            {
                                var newbankId = 0;
                                var BankId = item.BANKID;
                                var ReoclcileGlDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.Find(item.ReconcileGLId);
                                if (ReoclcileGlDetail != null)
                                {
                                    if (ReoclcileGlDetail.STATUS != 2000 && ReoclcileGlDetail.STATUS != 2005)
                                    {

                                        if (item.STATUS == 15 || item.STATUS == 10 || item.STATUS == 30 || item.STATUS == 35 || item.STATUS == 50 || item.STATUS == 65 || item.STATUS == 70 || item.STATUS == 75 || item.STATUS == 165 || item.STATUS == 170 || item.STATUS == 175 || item.STATUS == 205 || item.STATUS == 210 || item.STATUS == 220 || item.STATUS == 225 || item.STATUS == 230 || item.STATUS == 235 || item.STATUS == 240 || item.STATUS == 245 || item.STATUS == 260 || item.STATUS == 270 || item.STATUS == 275 || item.STATUS == 280 || item.STATUS == 150 || item.STATUS == 360 || item.STATUS == 355 || item.STATUS == 350 || item.STATUS == 410 || item.STATUS == 415 || item.STATUS == 20 || item.STATUS == 40 || item.STATUS == 55 || item.STATUS == 80 || item.STATUS == 85 || item.STATUS == 265 || item.STATUS == 510)
                                        {
                                            // ReoclcileGlDetail.STATUS = 130;
                                        }
                                        else if (item.STATUS == 515)
                                        {

                                        }
                                        else if (item.STATUS == 135 || item.STATUS == 305 || item.STATUS == 310 || item.STATUS == 315 || item.STATUS == 320 || item.STATUS == 325 || item.STATUS == 505)
                                        {
                                            if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                            {
                                                var stmtid = ReoclcileGlDetail.STATEMENTID;
                                                var ccid = 0;
                                                var bsid = 0;

                                                var BankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                if (BankChange != null)
                                                {
                                                    BankChange.ISACTIVE = 0;
                                                    BankChange.MODIFIEDBY = currentUser;
                                                    BankChange.MODIFIEDLOCATION = currentLocation;
                                                    BankChange.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                                else
                                                {
                                                    var msdetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == ReoclcileGlDetail.STATEMENTID);
                                                    if (msdetail != null)
                                                    {
                                                        if (msdetail.MCCSTATUS == 1015 || msdetail.MCCSTATUS == 1030)
                                                        {
                                                            ccid = Convert.ToInt32(msdetail.CCUPLOADDTLID);

                                                            var bsdetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.CCUPLOADDETAILID == ccid);
                                                            if (bsdetail != null)
                                                            {
                                                                if (bsdetail.BMSTATUS == 1000 || bsdetail.BMSTATUS == 1035)
                                                                {
                                                                    bsid = Convert.ToInt32(bsdetail.ID);
                                                                    var BankChangeBatchList = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != null && x.BATCHID != 0 && (x.BATCHREFID == null || x.BATCHREFID == 0));


                                                                    if (BankChangeBatchList != null)
                                                                    {

                                                                        decimal cahangeAmount = 0;
                                                                        cahangeAmount = Convert.ToDecimal(BankChangeBatchList.AMOUNT) * -1;

                                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = BankChangeBatchList.RECONCILEGLDETAILID, PREVBANKID = BankChangeBatchList.PREVBANKID, CURRENTBANKID = BankChangeBatchList.CURRENTBANKID, AMOUNT = cahangeAmount, CREATEDLOCATION = currentLocation, STATEMENTID = stmtid, CCID = ccid, BSMSID = bsid, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, BATCHREFID = BankChangeBatchList.BATCHID };
                                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);


                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }

                                                }





                                                var ValueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                if (ValueChange != null)
                                                {
                                                    ValueChange.ISACTIVE = 0;
                                                    ValueChange.MODIFIEDBY = currentUser;
                                                    ValueChange.MODIFIEDLOCATION = currentLocation;
                                                    ValueChange.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                                else
                                                {
                                                    var msdetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == ReoclcileGlDetail.STATEMENTID);
                                                    if (msdetail != null)
                                                    {
                                                        if (msdetail.MCCSTATUS == 1015 || msdetail.MCCSTATUS == 1030)
                                                        {
                                                            ccid = Convert.ToInt32(msdetail.CCUPLOADDTLID);

                                                            var bsdetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.CCUPLOADDETAILID == ccid);
                                                            if (bsdetail != null)
                                                            {
                                                                if (bsdetail.BMSTATUS == 1000 || bsdetail.BMSTATUS == 1035)
                                                                {
                                                                    bsid = Convert.ToInt32(bsdetail.ID);
                                                                    var ValueChangeBatchList = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != null && x.BATCHID != 0 && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                                    if (ValueChangeBatchList != null)
                                                                    {
                                                                        decimal cahangeAmount = 0;

                                                                        cahangeAmount = Convert.ToDecimal(ValueChangeBatchList.AMOUNT) * -1;

                                                                        var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ValueChangeBatchList.RECONCILEGLDETAILID, AMOUNT = cahangeAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, BATCHREFID = ValueChangeBatchList.BATCHID, STATEMENTID = ValueChangeBatchList.STATEMENTID, CCID = ccid, BSMSID = bsid };
                                                                        sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                                    }

                                                                }
                                                            }
                                                        }
                                                    }
                                                }





                                                ReoclcileGlDetail.STATUS = 290;


                                            }
                                            else
                                            {
                                                var BankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                if (BankChange != null)
                                                {
                                                    BankChange.ISACTIVE = 0;
                                                    BankChange.MODIFIEDBY = currentUser;
                                                    BankChange.MODIFIEDLOCATION = currentLocation;
                                                    BankChange.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                                var BankChangeBatchList = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != null && x.BATCHID != 0 && (x.BATCHREFID == null || x.BATCHREFID == 0));


                                                if (BankChangeBatchList != null)
                                                {


                                                    decimal cahangeAmount = 0;

                                                    cahangeAmount = Convert.ToDecimal(BankChangeBatchList.AMOUNT) * -1;

                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = BankChangeBatchList.RECONCILEGLDETAILID, PREVBANKID = BankChangeBatchList.PREVBANKID, CURRENTBANKID = BankChangeBatchList.CURRENTBANKID, AMOUNT = cahangeAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, BATCHREFID = BankChangeBatchList.BATCHID, STATEMENTID = BankChangeBatchList.STATEMENTID };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);





                                                }

                                                var ValueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                if (ValueChange != null)
                                                {
                                                    ValueChange.ISACTIVE = 0;
                                                    ValueChange.MODIFIEDBY = currentUser;
                                                    ValueChange.MODIFIEDLOCATION = currentLocation;
                                                    ValueChange.MODIFIEDDATETIME = DateTime.Now;
                                                }

                                                var ValueChangeBatchList = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != null && x.BATCHID != 0 && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                if (ValueChangeBatchList != null)
                                                {
                                                    decimal cahangeAmount = 0;

                                                    cahangeAmount = Convert.ToDecimal(ValueChangeBatchList.AMOUNT) * -1;


                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ValueChangeBatchList.RECONCILEGLDETAILID, AMOUNT = cahangeAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, BATCHREFID = ValueChangeBatchList.BATCHID, STATEMENTID = ValueChangeBatchList.STATEMENTID };
                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);


                                                }


                                                ReoclcileGlDetail.STATUS = 290;
                                            }


                                            if ((item.STATUS == 135 || item.STATUS == 305 || item.STATUS == 310) && item.UNDERREMITANCESTATUS == true)
                                            {
                                                ReoclcileGlDetail.STATUS = 295;
                                                var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                if (BsDetail != null)
                                                {
                                                    BsDetail.STATUS = 0;
                                                    BsDetail.MODIFIEDBY = currentUser;
                                                    BsDetail.MODIFIEDLOCATION = currentLocation;
                                                    BsDetail.MODIFIEDDATETIME = DateTime.Now;

                                                }

                                            }
                                            else if ((item.STATUS == 135 || item.STATUS == 305 || item.STATUS == 310) && (item.ISSUEDCHEQUESTATUS == true || item.HEADOFFICEDEPOSITSTATUS == true || (item.NEWREMARK != "" && item.NEWREMARK != null)))
                                            {
                                                ReoclcileGlDetail.STATUS = 290;
                                                var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                if (BsDetail != null)
                                                {
                                                    BsDetail.STATUS = 0;
                                                    BsDetail.MODIFIEDBY = currentUser;
                                                    BsDetail.MODIFIEDLOCATION = currentLocation;
                                                    BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                            }
                                            else if (item.STATUS == 135 || item.STATUS == 305 || item.STATUS == 310)
                                            {
                                                ReoclcileGlDetail.STATUS = 290;
                                                var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                if (BsDetail != null)
                                                {
                                                    BsDetail.STATUS = 0;
                                                    BsDetail.MODIFIEDBY = currentUser;
                                                    BsDetail.MODIFIEDLOCATION = currentLocation;
                                                    BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                            }

                                            if (item.STATUS == 315 && item.UNDERREMITANCESTATUS == true)
                                            {
                                                ReoclcileGlDetail.STATUS = 295;
                                                var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                if (CCDetail != null)
                                                {
                                                    CCDetail.STATUS = 0;
                                                    CCDetail.MODIFIEDBY = currentUser;
                                                    CCDetail.MODIFIEDLOCATION = currentLocation;
                                                    CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                }

                                            }
                                            else if (item.STATUS == 315 && (item.MNUALPUNCHSTATUS == true || item.CCOFFLINESTATUS == true || (item.NEWREMARK != "" && item.NEWREMARK != null)))
                                            {
                                                ReoclcileGlDetail.STATUS = 290;
                                                var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                if (CCDetail != null)
                                                {
                                                    CCDetail.STATUS = 0;
                                                    CCDetail.MODIFIEDBY = currentUser;
                                                    CCDetail.MODIFIEDLOCATION = currentLocation;
                                                    CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                }

                                            }
                                            else if (item.STATUS == 315)
                                            {
                                                ReoclcileGlDetail.STATUS = 290;
                                                var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                if (CCDetail != null)
                                                {
                                                    CCDetail.STATUS = 0;
                                                    CCDetail.MODIFIEDBY = currentUser;
                                                    CCDetail.MODIFIEDLOCATION = currentLocation;
                                                    CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                            }
                                            if (item.STATUS == 325 && item.UNDERREMITANCESTATUS == true)
                                            {
                                                ReoclcileGlDetail.STATUS = 295;

                                                if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                                {
                                                    var ccDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID).ToList();

                                                    if (ccDetailList.Count > 0)
                                                    {

                                                        foreach (var ccitem in ccDetailList)
                                                        {
                                                            ccitem.STATUS = 0;
                                                            ccitem.MODIFIEDBY = currentUser;
                                                            ccitem.MODIFIEDLOCATION = currentLocation;
                                                            ccitem.MODIFIEDDATETIME = DateTime.Now;
                                                            ccitem.EFMATCHDETID = 0;
                                                        }
                                                    }

                                                }
                                                else if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 2 || ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 3 || ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 4)
                                                {
                                                    var BsDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID).ToList();

                                                    if (BsDetailList.Count > 0)
                                                    {
                                                        foreach (var bsitem in BsDetailList)
                                                        {
                                                            bsitem.STATUS = 0;
                                                            bsitem.MODIFIEDBY = currentUser;
                                                            bsitem.MODIFIEDLOCATION = currentLocation;
                                                            bsitem.MODIFIEDDATETIME = DateTime.Now;
                                                            bsitem.EFMATCHDETID = 0;
                                                        }
                                                    }

                                                }



                                            }
                                            else if (item.STATUS == 325 && (item.MNUALPUNCHSTATUS == true || item.CCOFFLINESTATUS == true || (item.NEWREMARK != "" && item.NEWREMARK != null)))
                                            {
                                                ReoclcileGlDetail.STATUS = 290;
                                                if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                                {
                                                    var ccDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID).ToList();

                                                    if (ccDetailList.Count > 0)
                                                    {
                                                        foreach (var ccitem in ccDetailList)
                                                        {
                                                            ccitem.STATUS = 0;
                                                            ccitem.MODIFIEDBY = currentUser;
                                                            ccitem.MODIFIEDLOCATION = currentLocation;
                                                            ccitem.MODIFIEDDATETIME = DateTime.Now;
                                                            ccitem.EFMATCHDETID = 0;
                                                        }
                                                    }


                                                }
                                                else if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 2 || ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 3 || ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 4)
                                                {
                                                    var BsDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID).ToList();

                                                    if (BsDetailList.Count > 0)
                                                    {
                                                        foreach (var bsitem in BsDetailList)
                                                        {
                                                            bsitem.STATUS = 0;
                                                            bsitem.MODIFIEDBY = currentUser;
                                                            bsitem.MODIFIEDLOCATION = currentLocation;
                                                            bsitem.MODIFIEDDATETIME = DateTime.Now;
                                                            bsitem.EFMATCHDETID = 0;
                                                        }
                                                    }

                                                }


                                            }
                                            else if (item.STATUS == 325)
                                            {
                                                ReoclcileGlDetail.STATUS = 290;
                                                if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                                {
                                                    var ccDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID).ToList();

                                                    if (ccDetailList.Count > 0)
                                                    {
                                                        foreach (var ccitem in ccDetailList)
                                                        {
                                                            ccitem.STATUS = 0;
                                                            ccitem.MODIFIEDBY = currentUser;
                                                            ccitem.MODIFIEDLOCATION = currentLocation;
                                                            ccitem.MODIFIEDDATETIME = DateTime.Now;
                                                            ccitem.EFMATCHDETID = 0;
                                                        }
                                                    }

                                                }
                                                else if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 2 || ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 3 || ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 4)
                                                {
                                                    var BsDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID).ToList();

                                                    if (BsDetailList.Count > 0)
                                                    {
                                                        foreach (var bsitem in BsDetailList)
                                                        {
                                                            bsitem.STATUS = 0;
                                                            bsitem.MODIFIEDBY = currentUser;
                                                            bsitem.MODIFIEDLOCATION = currentLocation;
                                                            bsitem.MODIFIEDDATETIME = DateTime.Now;
                                                            bsitem.EFMATCHDETID = 0;
                                                        }
                                                    }

                                                }

                                            }

                                            if (item.STATUS == 320 && item.UNDERREMITANCESTATUS == true)
                                            {
                                                ReoclcileGlDetail.STATUS = 295;
                                                var statuses = new List<decimal> { 710, 715, 720, 725, 350, 355, 360, 150, 280, 380, 385, 390 };

                                                if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                                {


                                                    var CCItemList = sBRSEntities.TBL_MSUPLOADDETAIL
                                                        .Where(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID && x.ISACTIVE == 1)
                                                        .ToList();

                                                    if (CCItemList.Count > 0)
                                                    {
                                                        foreach (var CCItem in CCItemList)
                                                        {
                                                            var PoItem = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.STATEMENTID == CCItem.ID && x.ISACTIVE == 1 && x.STATEMENTTYPE == "CC");
                                                            if (PoItem != null)
                                                            {
                                                                PoItem.STATUS = 100;
                                                            }
                                                            CCItem.STATUS = 100;

                                                        }
                                                    }


                                                }
                                                else
                                                {
                                                    var BSItemList = sBRSEntities.TBL_BSUPLOADDETAIL
                                                        .Where(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID && x.ISACTIVE == 1)
                                                        .ToList();

                                                    if (BSItemList.Count > 0)
                                                    {
                                                        foreach (var BSItem in BSItemList)
                                                        {
                                                            var PoItem = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.STATEMENTID == BSItem.ID && x.ISACTIVE == 1 && x.STATEMENTTYPE == "BS");
                                                            if (PoItem != null)
                                                            {
                                                                PoItem.STATUS = 100;
                                                            }
                                                            BSItem.STATUS = 100;

                                                        }
                                                    }
                                                }


                                            }
                                            else if (item.STATUS == 320 && (item.MNUALPUNCHSTATUS == true || item.CCOFFLINESTATUS == true || item.ISSUEDCHEQUESTATUS == true || item.HEADOFFICEDEPOSITSTATUS == true || (item.NEWREMARK != "" && item.NEWREMARK != null)))
                                            {
                                                ReoclcileGlDetail.STATUS = 290;
                                                var statuses = new List<decimal> { 710, 715, 720, 725, 350, 355, 360, 150, 280, 380, 385, 390 };

                                                if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                                {


                                                    var CCItemList = sBRSEntities.TBL_MSUPLOADDETAIL
                                                        .Where(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID && x.ISACTIVE == 1)
                                                        .ToList();

                                                    if (CCItemList.Count > 0)
                                                    {
                                                        foreach (var CCItem in CCItemList)
                                                        {
                                                            var PoItem = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.STATEMENTID == CCItem.ID && x.ISACTIVE == 1 && x.STATEMENTTYPE == "CC");
                                                            if (PoItem != null)
                                                            {
                                                                PoItem.STATUS = 100;
                                                            }
                                                            CCItem.STATUS = 100;

                                                        }
                                                    }


                                                }
                                                else
                                                {
                                                    var BSItemList = sBRSEntities.TBL_BSUPLOADDETAIL
                                                        .Where(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID && x.ISACTIVE == 1)
                                                        .ToList();

                                                    if (BSItemList.Count > 0)
                                                    {
                                                        foreach (var BSItem in BSItemList)
                                                        {
                                                            var PoItem = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.STATEMENTID == BSItem.ID && x.ISACTIVE == 1 && x.STATEMENTTYPE == "BS");
                                                            if (PoItem != null)
                                                            {
                                                                PoItem.STATUS = 100;
                                                            }
                                                            BSItem.STATUS = 100;

                                                        }
                                                    }
                                                }

                                            }
                                            else if (item.STATUS == 320)
                                            {
                                                ReoclcileGlDetail.STATUS = 290;
                                                var statuses = new List<decimal> { 710, 715, 720, 725, 350, 355, 360, 150, 280, 380, 385, 390 };

                                                if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                                {


                                                    var CCItemList = sBRSEntities.TBL_MSUPLOADDETAIL
                                                        .Where(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID && x.ISACTIVE == 1)
                                                        .ToList();

                                                    if (CCItemList.Count > 0)
                                                    {
                                                        foreach (var CCItem in CCItemList)
                                                        {
                                                            var PoItem = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.STATEMENTID == CCItem.ID && x.ISACTIVE == 1 && x.STATEMENTTYPE == "CC");
                                                            if (PoItem != null)
                                                            {
                                                                PoItem.STATUS = 100;
                                                            }
                                                            CCItem.STATUS = 100;

                                                        }
                                                    }


                                                }
                                                else
                                                {
                                                    var BSItemList = sBRSEntities.TBL_BSUPLOADDETAIL
                                                        .Where(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID && x.ISACTIVE == 1)
                                                        .ToList();

                                                    if (BSItemList.Count > 0)
                                                    {
                                                        foreach (var BSItem in BSItemList)
                                                        {
                                                            var PoItem = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.STATEMENTID == BSItem.ID && x.ISACTIVE == 1 && x.STATEMENTTYPE == "BS");
                                                            if (PoItem != null)
                                                            {
                                                                PoItem.STATUS = 100;
                                                            }
                                                            BSItem.STATUS = 100;

                                                        }
                                                    }
                                                }

                                            }

                                            else if (item.STATUS == 505)
                                            {
                                                ReoclcileGlDetail.STATUS = 290;
                                                var paymentMode = sBRSEntities.TBL_PAYMENTMODE.Find(item.TRANSACTIONPAYMENTMODE);
                                                if (paymentMode != null)
                                                {
                                                    if ((paymentMode.NAME == "Bank Slip" || paymentMode.NAME == "Cheque" || paymentMode.NAME == "Western Union") && item.UNDERREMITANCESTATUS == true)
                                                    {
                                                        ReoclcileGlDetail.STATUS = 295;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = 0;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if ((paymentMode.NAME == "Bank Slip" || paymentMode.NAME == "Cheque" || paymentMode.NAME == "Western Union") && (item.HEADOFFICEDEPOSITSTATUS == true || item.ISSUEDCHEQUESTATUS == true || (item.NEWREMARK != "" && item.NEWREMARK != null)))
                                                    {
                                                        ReoclcileGlDetail.STATUS = 290;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = 0;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (paymentMode.NAME == "Bank Slip" || paymentMode.NAME == "Cheque" || paymentMode.NAME == "Western Union")
                                                    {
                                                        ReoclcileGlDetail.STATUS = 290;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = 0;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    if (paymentMode.NAME == "Credit Card" && item.UNDERREMITANCESTATUS == true)
                                                    {
                                                        ReoclcileGlDetail.STATUS = 295;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = 0;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (paymentMode.NAME == "Credit Card" && (item.MNUALPUNCHSTATUS == true || item.CCOFFLINESTATUS == true || (item.NEWREMARK != "" && item.NEWREMARK != null)))
                                                    {
                                                        ReoclcileGlDetail.STATUS = 290;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = 0;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (paymentMode.NAME == "Credit Card")
                                                    {
                                                        ReoclcileGlDetail.STATUS = 290;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = 0;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }

                                                    }


                                                }

                                            }
                                        }
                                        else if (item.STATUS == 130)
                                        {
                                            //var paymentMode = sBRSEntities.TBL_PAYMENTMODE.Find(item.TRANSACTIONPAYMENTMODE);
                                            var RecFmDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ID == item.ReconcileGLId && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 515)).ToList();
                                            if (item.TRANSACTIONPAYMENTMODE == 2 || item.TRANSACTIONPAYMENTMODE == 3 || item.TRANSACTIONPAYMENTMODE == 4)
                                            {
                                                var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.StatementID && x.STATUS == 0);

                                                if (BsDetail != null && RecFmDetail != null)
                                                {
                                                    BsDetail.STATUS = 510;
                                                    BsDetail.MODIFIEDBY = currentUser;
                                                    BsDetail.MODIFIEDLOCATION = currentLocation;
                                                    BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                    ReoclcileGlDetail.STATUS = 510;
                                                    ReoclcileGlDetail.STATEMENTID = item.StatementID;
                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (item.SelectedTransBank != null)
                                                    {
                                                        BankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                        if (ReoclcileGlDetail.TRANSACTIONBANKID != item.SelectedTransBank.ID)
                                                        {
                                                            var recBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                            if (recBankChangeExist != null)
                                                            {
                                                                recBankChangeExist.ISACTIVE = 0;
                                                            }
                                                            var bankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (bankChange != null)
                                                            {
                                                                if (bankChange.CURRENTBANKID == item.SelectedTransBank.ID)
                                                                {
                                                                    if (bankChange.STATEMENTID == item.StatementID)
                                                                    {
                                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID, BATCHREFID = bankChange.BATCHID };
                                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                                    }
                                                                    else
                                                                    {
                                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID };
                                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                                    }
                                                                   
                                                                }
                                                                else
                                                                {
                                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID };
                                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID };
                                                                sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                            }


                                                        }
                                                    }

                                                }

                                            }
                                            else if (item.TRANSACTIONPAYMENTMODE == 1)
                                            {
                                                var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.StatementID && x.STATUS == 0);
                                                if (CCDetail != null && RecFmDetail != null)
                                                {
                                                    CCDetail.STATUS = 510;
                                                    CCDetail.MODIFIEDBY = currentUser;
                                                    CCDetail.MODIFIEDLOCATION = currentLocation;
                                                    CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                    ReoclcileGlDetail.STATUS = 510;
                                                    ReoclcileGlDetail.STATEMENTID = item.StatementID;
                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (item.SelectedTransBank != null)
                                                    {
                                                        var merchDet = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == CCDetail.CCUPLOADDTLID);
                                                        BankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                        if (ReoclcileGlDetail.TRANSACTIONBANKID != item.SelectedTransBank.ID)
                                                        {
                                                            var recBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                            if (recBankChangeExist != null)
                                                            {
                                                                recBankChangeExist.ISACTIVE = 0;
                                                            }

                                                            var bankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (bankChange != null)
                                                            {
                                                                if (bankChange.CURRENTBANKID == item.SelectedTransBank.ID)
                                                                {
                                                                    if (bankChange.STATEMENTID == item.StatementID)
                                                                    {
                                                                        if (merchDet != null)
                                                                        {

                                                                            if ((merchDet.BMSTATUS == 1000 || merchDet.BMSTATUS == 1035) && (merchDet.MCCSTATUS == 1015 || merchDet.MCCSTATUS == 1030))
                                                                            {
                                                                                var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = bankChange.RECONCILEGLDETAILID, PREVBANKID = bankChange.PREVBANKID, CURRENTBANKID = bankChange.CURRENTBANKID, AMOUNT = bankChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID, BATCHREFID = bankChange.BATCHID };
                                                                                sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                                            }
                                                                        }



                                                                    }
                                                                    else
                                                                    {
                                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID };
                                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                                    }


                                                                }
                                                                else
                                                                {
                                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID };
                                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID };
                                                                sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                            }


                                                        }
                                                    }

                                                }

                                            }


                                        }

                                        else if (item.UNDERREMITANCESTATUS == true)
                                        {
                                            ReoclcileGlDetail.STATUS = 295;

                                        }
                                        else
                                        {
                                            if (item.NEWAMOUNT != 0 && item.SelectedTransBank != null && (item.NEWDOCUMENTNO != "" && item.NEWDOCUMENTNO != null))
                                            {
                                                BankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                var MatchStatus = CheckManualMatch(item.NEWAMOUNT, item.BANKID, item.SelectedTransBank.ID, item.SITEID, item.NEWDOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),true);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 290)
                                                {
                                                    var BalanceAmount = item.NEWAMOUNT - item.AMOUNT;
                                                    var testAmt = String.Format("{0:#,0.000}", BalanceAmount);
                                                    if (testAmt != "0.000")
                                                    {
                                                        var recValueChangeExist = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                        if (recValueChangeExist != null)
                                                        {
                                                            recValueChangeExist.ISACTIVE = 0;
                                                        }
                                                        if (MatchStatus.StatementType == "BS")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                            }
                                                        }
                                                        else if (MatchStatus.StatementType == "CC")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var msDet = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == MatchStatus.SataementId);

                                                                    if (msDet != null && (msDet.MCCSTATUS == 1015 || msDet.MCCSTATUS == 1030))
                                                                    {
                                                                        var merchDet = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == msDet.CCUPLOADDTLID);
                                                                        if (merchDet != null)
                                                                        {
                                                                            if ((merchDet.BMSTATUS == 1000 || merchDet.BMSTATUS == 1035) && (merchDet.MCCSTATUS == 1015 || merchDet.MCCSTATUS == 1030))
                                                                            {
                                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }

                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                            }



                                                        }



                                                    }

                                                    if (MatchStatus.ManualStatus == 420 || MatchStatus.ManualStatus == 425 || MatchStatus.ManualStatus == 235 || MatchStatus.ManualStatus == 240 || MatchStatus.ManualStatus == 245 || MatchStatus.ManualStatus == 275 || MatchStatus.ManualStatus == 265)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }
                                                    else if (MatchStatus.ManualStatus == 205 || MatchStatus.ManualStatus == 210 || MatchStatus.ManualStatus == 220 || MatchStatus.ManualStatus == 225 || MatchStatus.ManualStatus == 230 || MatchStatus.ManualStatus == 270 || MatchStatus.ManualStatus == 260)
                                                    {
                                                        if (item.SelectedTransBank.ID != item.BANKID)
                                                        {
                                                            newbankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                        }
                                                    }
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;

                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = MatchStatus.ManualStatus;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = MatchStatus.ManualStatus;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {

                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 290)
                                                {
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                }
                                            }
                                            else if (item.NEWAMOUNT != 0 && item.SelectedTransBank != null && (item.NEWDOCUMENTNO == "" || item.NEWDOCUMENTNO == null))
                                            {
                                                BankId = Convert.ToInt32(item.SelectedTransBank.ID);

                                                var MatchStatus = CheckManualMatch(item.NEWAMOUNT, item.BANKID, item.SelectedTransBank.ID, item.SITEID, item.DOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID), true);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 290)
                                                {

                                                    var BalanceAmount = item.NEWAMOUNT - item.AMOUNT;
                                                    var testAmt = String.Format("{0:#,0.000}", BalanceAmount);
                                                    if (testAmt != "0.000")
                                                    {

                                                        var recValueChangeExist = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                        if (recValueChangeExist != null)
                                                        {
                                                            recValueChangeExist.ISACTIVE = 0;
                                                        }
                                                        if (MatchStatus.StatementType == "BS")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                               
                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                            }
                                                        }
                                                        else if (MatchStatus.StatementType == "CC")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var msDet = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == MatchStatus.SataementId);

                                                                    if (msDet != null && (msDet.MCCSTATUS == 1015 || msDet.MCCSTATUS == 1030))
                                                                    {
                                                                        var merchDet = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == msDet.CCUPLOADDTLID);
                                                                        if (merchDet != null)
                                                                        {
                                                                            if ((merchDet.BMSTATUS == 1000 || merchDet.BMSTATUS == 1035) && (merchDet.MCCSTATUS == 1015 || merchDet.MCCSTATUS == 1030))
                                                                            {
                                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }

                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                            }


                                                        }
                                                    }


                                                    if (MatchStatus.ManualStatus == 420 || MatchStatus.ManualStatus == 425 || MatchStatus.ManualStatus == 235 || MatchStatus.ManualStatus == 240 || MatchStatus.ManualStatus == 245 || MatchStatus.ManualStatus == 275 || MatchStatus.ManualStatus == 265)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }
                                                    else if (MatchStatus.ManualStatus == 205 || MatchStatus.ManualStatus == 210 || MatchStatus.ManualStatus == 220 || MatchStatus.ManualStatus == 225 || MatchStatus.ManualStatus == 230 || MatchStatus.ManualStatus == 270 || MatchStatus.ManualStatus == 260)
                                                    {
                                                        if (item.SelectedTransBank.ID != item.BANKID)
                                                        {
                                                            newbankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                        }
                                                    }

                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = MatchStatus.ManualStatus;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = MatchStatus.ManualStatus;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 290)
                                                {
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                }
                                            }
                                            else if (item.NEWAMOUNT != 0 && item.SelectedTransBank == null && (item.NEWDOCUMENTNO == "" || item.NEWDOCUMENTNO == null))
                                            {

                                                var MatchStatus = CheckManualMatch(item.NEWAMOUNT, item.BANKID, item.BANKID, item.SITEID, item.DOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),true);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 290)
                                                {
                                                    var BalanceAmount = item.NEWAMOUNT - item.AMOUNT;
                                                    var testAmt = String.Format("{0:#,0.000}", BalanceAmount);
                                                    if (testAmt != "0.000")
                                                    {


                                                        var recValueChangeExist = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                        if (recValueChangeExist != null)
                                                        {
                                                            recValueChangeExist.ISACTIVE = 0;
                                                        }
                                                        if (MatchStatus.StatementType == "BS")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                               
                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                            }
                                                        }
                                                        else if (MatchStatus.StatementType == "CC")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var msDet = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == MatchStatus.SataementId);

                                                                    if (msDet != null && (msDet.MCCSTATUS == 1015 || msDet.MCCSTATUS == 1030))
                                                                    {
                                                                        var merchDet = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == msDet.CCUPLOADDTLID);
                                                                        if (merchDet != null)
                                                                        {
                                                                            if ((merchDet.BMSTATUS == 1000 || merchDet.BMSTATUS == 1035) && (merchDet.MCCSTATUS == 1015 || merchDet.MCCSTATUS == 1030))
                                                                            {
                                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }

                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                            }



                                                        }
                                                    }


                                                    if (MatchStatus.ManualStatus == 420 || MatchStatus.ManualStatus == 425 || MatchStatus.ManualStatus == 235 || MatchStatus.ManualStatus == 240 || MatchStatus.ManualStatus == 245 || MatchStatus.ManualStatus == 275 || MatchStatus.ManualStatus == 265)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }

                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = MatchStatus.ManualStatus;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = MatchStatus.ManualStatus;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 290)
                                                {
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                }
                                            }
                                            else if (item.NEWAMOUNT == 0 && item.SelectedTransBank != null && (item.NEWDOCUMENTNO == "" || item.NEWDOCUMENTNO == null))
                                            {
                                                BankId = Convert.ToInt32(item.SelectedTransBank.ID);

                                                var MatchStatus = CheckManualMatch(item.AMOUNT, item.BANKID, item.SelectedTransBank.ID, item.SITEID, item.DOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),false);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 290)
                                                {
                                                    if (MatchStatus.ManualStatus == 420 || MatchStatus.ManualStatus == 425 || MatchStatus.ManualStatus == 235 || MatchStatus.ManualStatus == 240 || MatchStatus.ManualStatus == 245 || MatchStatus.ManualStatus == 275 || MatchStatus.ManualStatus == 265)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }
                                                    else if (MatchStatus.ManualStatus == 205 || MatchStatus.ManualStatus == 210 || MatchStatus.ManualStatus == 220 || MatchStatus.ManualStatus == 225 || MatchStatus.ManualStatus == 230 || MatchStatus.ManualStatus == 270 || MatchStatus.ManualStatus == 260)
                                                    {
                                                        if (item.SelectedTransBank.ID != item.BANKID)
                                                        {
                                                            newbankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                        }
                                                    }
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = MatchStatus.ManualStatus;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = MatchStatus.ManualStatus;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 290)
                                                {
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                }
                                            }
                                            else if (item.NEWAMOUNT == 0 && item.SelectedTransBank != null && (item.NEWDOCUMENTNO != "" && item.NEWDOCUMENTNO != null))
                                            {
                                                BankId = Convert.ToInt32(item.SelectedTransBank.ID);

                                                var MatchStatus = CheckManualMatch(item.AMOUNT, item.BANKID, item.SelectedTransBank.ID, item.SITEID, item.NEWDOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),false);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 290)
                                                {
                                                    if (MatchStatus.ManualStatus == 420 || MatchStatus.ManualStatus == 425 || MatchStatus.ManualStatus == 235 || MatchStatus.ManualStatus == 240 || MatchStatus.ManualStatus == 245 || MatchStatus.ManualStatus == 275 || MatchStatus.ManualStatus == 265)
                                                    {
                                                        if (item.BANKID != MatchStatus.changeBankId)
                                                        {
                                                            newbankId = MatchStatus.changeBankId;
                                                        }

                                                    }
                                                    else if (MatchStatus.ManualStatus == 205 || MatchStatus.ManualStatus == 210 || MatchStatus.ManualStatus == 220 || MatchStatus.ManualStatus == 225 || MatchStatus.ManualStatus == 230 || MatchStatus.ManualStatus == 270 || MatchStatus.ManualStatus == 260)
                                                    {
                                                        if (item.SelectedTransBank.ID != item.BANKID)
                                                        {
                                                            newbankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                        }
                                                    }
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = MatchStatus.ManualStatus;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = MatchStatus.ManualStatus;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 290)
                                                {
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                }
                                            }
                                            else if (item.NEWAMOUNT == 0 && item.SelectedTransBank == null && (item.NEWDOCUMENTNO != "" && item.NEWDOCUMENTNO != null))
                                            {
                                                var MatchStatus = CheckManualMatch(item.AMOUNT, item.BANKID, item.BANKID, item.SITEID, item.NEWDOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),false);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 290)
                                                {
                                                    if (MatchStatus.ManualStatus == 420 || MatchStatus.ManualStatus == 425 || MatchStatus.ManualStatus == 235 || MatchStatus.ManualStatus == 240 || MatchStatus.ManualStatus == 245 || MatchStatus.ManualStatus == 275 || MatchStatus.ManualStatus == 265)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = MatchStatus.ManualStatus;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = MatchStatus.ManualStatus;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 290)
                                                {
                                                    // ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;
                                                    ReoclcileGlDetail.STATUS = 290;

                                                }
                                            }
                                            else if (item.NEWAMOUNT != 0 && item.SelectedTransBank == null && (item.NEWDOCUMENTNO != "" && item.NEWDOCUMENTNO != null))
                                            {
                                                var MatchStatus = CheckManualMatch(item.NEWAMOUNT, item.BANKID, item.BANKID, item.SITEID, item.NEWDOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),true);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 290)
                                                {
                                                    var BalanceAmount = item.NEWAMOUNT - item.AMOUNT;
                                                    var testAmt = String.Format("{0:#,0.000}", BalanceAmount);
                                                    if (testAmt != "0.000")
                                                    {

                                                        var recValueChangeExist = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                        if (recValueChangeExist != null)
                                                        {
                                                            recValueChangeExist.ISACTIVE = 0;
                                                        }
                                                        if (MatchStatus.StatementType == "BS")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                              
                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                            }
                                                        }
                                                        else if (MatchStatus.StatementType == "CC")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var msDet = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == MatchStatus.SataementId);

                                                                    if (msDet != null && (msDet.MCCSTATUS == 1015 || msDet.MCCSTATUS == 1030))
                                                                    {
                                                                        var merchDet = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == msDet.CCUPLOADDTLID);
                                                                        if (merchDet != null)
                                                                        {
                                                                            if ((merchDet.BMSTATUS == 1000 || merchDet.BMSTATUS == 1035) && (merchDet.MCCSTATUS == 1015 || merchDet.MCCSTATUS == 1030))
                                                                            {
                                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }   
                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                            }



                                                        }
                                                    }


                                                    if (MatchStatus.ManualStatus == 420 || MatchStatus.ManualStatus == 425 || MatchStatus.ManualStatus == 235 || MatchStatus.ManualStatus == 240 || MatchStatus.ManualStatus == 245 || MatchStatus.ManualStatus == 275 || MatchStatus.ManualStatus == 265)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }

                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        BsDetail.STATUS = MatchStatus.ManualStatus;
                                                        BsDetail.MODIFIEDBY = currentUser;
                                                        BsDetail.MODIFIEDLOCATION = currentLocation;
                                                        BsDetail.MODIFIEDDATETIME = DateTime.Now;

                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        CCDetail.STATUS = MatchStatus.ManualStatus;
                                                        CCDetail.MODIFIEDBY = currentUser;
                                                        CCDetail.MODIFIEDLOCATION = currentLocation;
                                                        CCDetail.MODIFIEDDATETIME = DateTime.Now;

                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 290)
                                                {
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;
                                                    // ReoclcileGlDetail.STATUS = item.STATUS;
                                                }
                                            }


                                            else if (item.NEWAMOUNT == 0 && item.SelectedTransBank == null && (item.NEWDOCUMENTNO == "" || item.NEWDOCUMENTNO == null) && item.UNDERREMITANCESTATUS == false && item.NEWREMARK != null)
                                            {
                                                ReoclcileGlDetail.STATUS = 290;

                                            }
                                            else if (item.NEWAMOUNT == 0 && item.SelectedTransBank == null && (item.NEWDOCUMENTNO == "" || item.NEWDOCUMENTNO == null) && item.UNDERREMITANCESTATUS == false && (item.CCOFFLINESTATUS == true || item.MNUALPUNCHSTATUS == true || item.HEADOFFICEDEPOSITSTATUS == true || item.ISSUEDCHEQUESTATUS == true))
                                            {
                                                ReoclcileGlDetail.STATUS = 290;

                                            }

                                        }
                                        var CashBookDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(ReoclcileGlDetail.CASHBOOKID);
                                        if (CashBookDetail != null)
                                        {
                                            CashBookDetail.STATUS = ReoclcileGlDetail.STATUS;
                                        }

                                        var reasonId = 0;

                                        if (item.SelectedReason != null)
                                        {
                                            reasonId = Convert.ToInt32(item.SelectedReason.ID);
                                        }
                                        ReoclcileGlDetail.MODIFIEDBY = currentUser;
                                        ReoclcileGlDetail.MODIFIEDLOCATION = currentLocation;
                                        ReoclcileGlDetail.MODIFIEDDATETIME = DateTime.Now;
                                        ReoclcileGlDetail.RESSTATUS = 0;
                                        ReoclcileGlDetail.RESERVEDBY = "";
                                        ReoclcileGlDetail.AMOUNT = item.AMOUNT;
                                        ReoclcileGlDetail.REASONID = reasonId;
                                        ReoclcileGlDetail.UNDERREMITANCESTATUS = item.UNDERREMITANCESTATUS ? 1 : 0;
                                        ReoclcileGlDetail.MNUALPUNCHSTATUS = item.MNUALPUNCHSTATUS ? 1 : 0;
                                        ReoclcileGlDetail.CCOFFLINESTATUS = item.CCOFFLINESTATUS ? 1 : 0;
                                        ReoclcileGlDetail.ISSUEDCHEQUESTATUS = item.ISSUEDCHEQUESTATUS ? 1 : 0;
                                        ReoclcileGlDetail.HEADOFFICEDEPOSITSTATUS = item.HEADOFFICEDEPOSITSTATUS ? 1 : 0;
                                        ReoclcileGlDetail.NOTE = item.NEWREMARK;

                                        var AllReserveList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.RESERVEDBY == currentUser && x.RESSTATUS == 1).ToList();

                                        if (AllReserveList != null)
                                        {
                                            if (AllReserveList.Count > 0)
                                            {
                                                foreach (var Ritem in AllReserveList)
                                                {
                                                    Ritem.RESSTATUS = 0;
                                                    Ritem.RESERVEDBY = "";
                                                }
                                            }
                                        }

                                        var reconcileHistoryExist = sBRSEntities.TBL_RECONCILEGLHISTORY.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1).ToList();
                                        if (reconcileHistoryExist.Count > 0)
                                        {
                                            foreach (var reconcileHistory in reconcileHistoryExist)
                                            {
                                                reconcileHistory.ISACTIVE = 0;
                                                reconcileHistory.MODIFIEDBY = currentUser;
                                                reconcileHistory.MODIFIEDLOCATION = currentLocation;
                                                reconcileHistory.MODIFIEDDATETIME = DateTime.Now;
                                            }
                                        }

                                        if (item.ImageList != null)
                                        {


                                            if (item.ImageList.Count > 0)
                                            {
                                                foreach (var BImage in item.ImageList)
                                                {
                                                    var path = @"C:\ReconcileDocuments";

                                                    if (!Directory.Exists(path))
                                                    {
                                                        DirectoryInfo DocFolder = Directory.CreateDirectory(path);

                                                    }


                                                    DirectoryInfo subDir = Directory.CreateDirectory(path + @"\" + BImage.ReconDedailId);


                                                    string ImageString = BImage.Image.Replace("data:image/png;base64,", "");
                                                    byte[] imageBytes = Convert.FromBase64String(ImageString);

                                                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                                                    var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.TYPE == "ImageId").FirstOrDefault();
                                                    // Convert byte[] to Image
                                                    ms.Write(imageBytes, 0, imageBytes.Length);
                                                    Image image = Image.FromStream(ms, true);
                                                    image.Save(path + @"\" + BImage.ReconDedailId + @"\" + tBL_SERIALSEQUENCE.SEQUENCE + ".png", System.Drawing.Imaging.ImageFormat.Png);
                                                    tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                                    sBRSEntities.SaveChanges();
                                                }
                                            }
                                        }


                                        if (newbankId != 0)
                                        {
                                            if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                            {

                                                //  var msdetail = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == ReoclcileGlDetail.STATEMENTID);

                                                var recBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                if (recBankChangeExist != null)
                                                {
                                                    recBankChangeExist.ISACTIVE = 0;
                                                }

                                                var bankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                if (bankChange != null)
                                                {
                                                    if (bankChange.CURRENTBANKID == newbankId)
                                                    {

                                                        if (bankChange.STATEMENTID == ReoclcileGlDetail.STATEMENTID)
                                                        {
                                                            var msdetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == ReoclcileGlDetail.STATEMENTID);
                                                            if (msdetail.MCCSTATUS == 1015 || msdetail.MCCSTATUS == 1030)
                                                            {
                                                                var merchDet = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == msdetail.CCUPLOADDTLID);
                                                                if (merchDet != null)
                                                                {
                                                                    if (merchDet.BMSTATUS == 1000 || merchDet.BMSTATUS == 1035)
                                                                    {

                                                                        var tblReconcileBankChange1 = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = bankChange.RECONCILEGLDETAILID, PREVBANKID = bankChange.PREVBANKID, CURRENTBANKID = bankChange.CURRENTBANKID, AMOUNT = bankChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = bankChange.STATEMENTID, BATCHREFID = bankChange.BATCHID };
                                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange1);


                                                                    }
                                                                }

                                                            }

                                                        }
                                                        else
                                                        {
                                                            var tblReconcileBankChange1 = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = newbankId, AMOUNT = ReoclcileGlDetail.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = ReoclcileGlDetail.STATEMENTID };
                                                            sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange1);
                                                        }

                                                    }
                                                    else
                                                    {

                                                        var tblReconcileBankChange1 = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = newbankId, AMOUNT = ReoclcileGlDetail.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = ReoclcileGlDetail.STATEMENTID };
                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange1);
                                                    }
                                                }
                                                else
                                                {
                                                    var tblReconcileBankChange1 = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = newbankId, AMOUNT = ReoclcileGlDetail.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = ReoclcileGlDetail.STATEMENTID };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange1);
                                                }
                                            }
                                            else
                                            {
                                                var recBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                if (recBankChangeExist != null)
                                                {
                                                    recBankChangeExist.ISACTIVE = 0;
                                                }
                                                var bankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                if (bankChange != null)
                                                {
                                                    if (bankChange.STATEMENTID == ReoclcileGlDetail.STATEMENTID)
                                                    {
                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = bankChange.RECONCILEGLDETAILID, PREVBANKID = bankChange.PREVBANKID, CURRENTBANKID = bankChange.CURRENTBANKID, AMOUNT = bankChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = bankChange.STATEMENTID, BATCHREFID = bankChange.BATCHID };
                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                    }
                                                    else
                                                    {
                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = newbankId, AMOUNT = ReoclcileGlDetail.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = ReoclcileGlDetail.STATEMENTID };
                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                    }

                                                }
                                                else
                                                {
                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = newbankId, AMOUNT = ReoclcileGlDetail.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = ReoclcileGlDetail.STATEMENTID };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }
                                            }


                                            var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, DOCUMENTNO = item.NEWDOCUMENTNO, AMOUNT = Convert.ToDecimal(item.NEWAMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = item.UNDERREMITANCESTATUS ? 1 : 0, TRANSACTIONBANKID = newbankId, REASONID = reasonId, TRANSACTIONPAYMENTMODE = item.TRANSACTIONPAYMENTMODE.ToString(), MANUALPUNCHSTATUS = item.MNUALPUNCHSTATUS ? 1 : 0, CCOFFLINESTATUS = item.CCOFFLINESTATUS ? 1 : 0, ACCOUNTTYPE = item.ACCOUNTTYPE, ISSUEDCHEQUESTATUS = item.ISSUEDCHEQUESTATUS ? 1 : 0, HEADOFFICEDEPOSITSTATUS = item.HEADOFFICEDEPOSITSTATUS ? 1 : 0, NOTE = item.NEWREMARK, STATUS = ReoclcileGlDetail.STATUS, TRANSACTIONDATE = ReoclcileGlDetail.TRANSACTIONDATE, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                            sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                        }
                                        else
                                        {
                                            var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, DOCUMENTNO = item.NEWDOCUMENTNO, AMOUNT = Convert.ToDecimal(item.NEWAMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = item.UNDERREMITANCESTATUS ? 1 : 0, TRANSACTIONBANKID = BankId, REASONID = reasonId, TRANSACTIONPAYMENTMODE = item.TRANSACTIONPAYMENTMODE.ToString(), MANUALPUNCHSTATUS = item.MNUALPUNCHSTATUS ? 1 : 0, CCOFFLINESTATUS = item.CCOFFLINESTATUS ? 1 : 0, ACCOUNTTYPE = item.ACCOUNTTYPE, ISSUEDCHEQUESTATUS = item.ISSUEDCHEQUESTATUS ? 1 : 0, HEADOFFICEDEPOSITSTATUS = item.HEADOFFICEDEPOSITSTATUS ? 1 : 0, NOTE = item.NEWREMARK, STATUS = ReoclcileGlDetail.STATUS, TRANSACTIONDATE = ReoclcileGlDetail.TRANSACTIONDATE, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                            sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                        }
                                    }
                                }
                            }
                            sBRSEntities.SaveChanges();
                        }


                        else if (employeeType == "Finance")
                        {
                            foreach (var item in TransactioList)
                            {
                                var newbankId = 0;
                                var BankId = item.BANKID;
                                var ReoclcileGlDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.Find(item.ReconcileGLId);
                                if (ReoclcileGlDetail != null)
                                {
                                    if (ReoclcileGlDetail.STATUS != 2000 && ReoclcileGlDetail.STATUS != 2005)
                                    {


                                        if (item.STATUS == 15 || item.STATUS == 10 || item.STATUS == 30 || item.STATUS == 35 || item.STATUS == 50 || item.STATUS == 65 || item.STATUS == 70 || item.STATUS == 75 || item.STATUS == 165 || item.STATUS == 170 || item.STATUS == 175 || item.STATUS == 205 || item.STATUS == 210 || item.STATUS == 220 || item.STATUS == 225 || item.STATUS == 230 || item.STATUS == 235 || item.STATUS == 240 || item.STATUS == 245 || item.STATUS == 260 || item.STATUS == 270 || item.STATUS == 275 || item.STATUS == 280 || item.STATUS == 150 || item.STATUS == 360 || item.STATUS == 355 || item.STATUS == 350 || item.STATUS == 410 || item.STATUS == 415 || item.STATUS == 20 || item.STATUS == 40 || item.STATUS == 55 || item.STATUS == 80 || item.STATUS == 85 || item.STATUS == 265 || item.STATUS == 510 || item.STATUS == 640 || item.STATUS == 645 || item.STATUS == 650 || item.STATUS == 655 || item.STATUS == 660 || item.STATUS == 665 || item.STATUS == 670 || item.STATUS == 675 || item.STATUS == 680 || item.STATUS == 685 || item.STATUS == 690 || item.STATUS == 695 || item.STATUS == 700 || item.STATUS == 705 || item.STATUS == 710 || item.STATUS == 715 || item.STATUS == 720 || item.STATUS == 725)
                                        {
                                            // ReoclcileGlDetail.STATUS = 130;
                                        }
                                        else if (item.STATUS == 515)
                                        {

                                        }
                                        else if (item.STATUS == 135 || item.STATUS == 305 || item.STATUS == 310 || item.STATUS == 315 || item.STATUS == 320 || item.STATUS == 505 || item.STATUS == 600 || item.STATUS == 605 || item.STATUS == 610 || item.STATUS == 615 || item.STATUS == 620 || item.STATUS == 630)
                                        {
                                            if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                            {
                                                var stmtid = ReoclcileGlDetail.STATEMENTID;
                                                var ccid = 0;
                                                var bsid = 0;


                                                var BankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                if (BankChange != null)
                                                {
                                                    BankChange.ISACTIVE = 0;
                                                    BankChange.MODIFIEDBY = currentUser;
                                                    BankChange.MODIFIEDLOCATION = currentLocation;
                                                    BankChange.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                                else
                                                {
                                                    var msdetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == ReoclcileGlDetail.STATEMENTID);
                                                    if (msdetail != null)
                                                    {
                                                        if (msdetail.MCCSTATUS == 1015 || msdetail.MCCSTATUS == 1030)
                                                        {
                                                            ccid = Convert.ToInt32(msdetail.CCUPLOADDTLID);

                                                            var bsdetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.CCUPLOADDETAILID == ccid);
                                                            if (bsdetail != null)
                                                            {
                                                                if (bsdetail.BMSTATUS == 1000 || bsdetail.BMSTATUS == 1035)
                                                                {
                                                                    bsid = Convert.ToInt32(bsdetail.ID);
                                                                    var BankChangeBatchList = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != null && x.BATCHID != 0 && (x.BATCHREFID == null || x.BATCHREFID == 0));


                                                                    if (BankChangeBatchList != null)
                                                                    {

                                                                        decimal cahangeAmount = 0;

                                                                        cahangeAmount = Convert.ToDecimal(BankChangeBatchList.AMOUNT) * -1;

                                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = BankChangeBatchList.RECONCILEGLDETAILID, PREVBANKID = BankChangeBatchList.PREVBANKID, CURRENTBANKID = BankChangeBatchList.CURRENTBANKID, AMOUNT = cahangeAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, BATCHREFID = BankChangeBatchList.BATCHID, STATEMENTID = BankChangeBatchList.STATEMENTID, CCID = ccid, BSMSID = bsid };
                                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);

                                                                    }

                                                                }
                                                            }
                                                        }
                                                    }
                                                }



                                                var ValueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                if (ValueChange != null)
                                                {
                                                    ValueChange.ISACTIVE = 0;
                                                    ValueChange.MODIFIEDBY = currentUser;
                                                    ValueChange.MODIFIEDLOCATION = currentLocation;
                                                    ValueChange.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                                else
                                                {
                                                    var msdetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == ReoclcileGlDetail.STATEMENTID);
                                                    if (msdetail != null)
                                                    {
                                                        if (msdetail.MCCSTATUS == 1015 || msdetail.MCCSTATUS == 1030)
                                                        {
                                                            ccid = Convert.ToInt32(msdetail.CCUPLOADDTLID);

                                                            var bsdetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.CCUPLOADDETAILID == ccid);
                                                            if (bsdetail != null)
                                                            {
                                                                if (bsdetail.BMSTATUS == 1000 || bsdetail.BMSTATUS == 1035)
                                                                {
                                                                    bsid = Convert.ToInt32(bsdetail.ID);
                                                                    var ValueChangeBatchList = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != null && x.BATCHID != 0 && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                                    if (ValueChangeBatchList != null)
                                                                    {

                                                                        decimal cahangeAmount = 0;

                                                                        cahangeAmount = Convert.ToDecimal(ValueChangeBatchList.AMOUNT) * -1;


                                                                        var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ValueChangeBatchList.RECONCILEGLDETAILID, AMOUNT = cahangeAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, BATCHREFID = ValueChangeBatchList.BATCHID, STATEMENTID = ValueChangeBatchList.STATEMENTID, CCID = ccid, BSMSID = bsid };
                                                                        sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);



                                                                    }

                                                                }
                                                            }
                                                        }
                                                    }
                                                }

                                                ReoclcileGlDetail.STATUS = 790;
                                            }
                                            else
                                            {
                                                var BankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                if (BankChange != null)
                                                {
                                                    BankChange.ISACTIVE = 0;
                                                    BankChange.MODIFIEDBY = currentUser;
                                                    BankChange.MODIFIEDLOCATION = currentLocation;
                                                    BankChange.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                                else
                                                {
                                                    var BankChangeBatchList = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != null && x.BATCHID != 0 && (x.BATCHREFID == null || x.BATCHREFID == 0));


                                                    if (BankChangeBatchList != null)
                                                    {
                                                        decimal cahangeAmount = 0;

                                                        cahangeAmount = Convert.ToDecimal(BankChangeBatchList.AMOUNT) * -1;

                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = BankChangeBatchList.RECONCILEGLDETAILID, PREVBANKID = BankChangeBatchList.PREVBANKID, CURRENTBANKID = BankChangeBatchList.CURRENTBANKID, AMOUNT = cahangeAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, BATCHREFID = BankChangeBatchList.BATCHID };
                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);

                                                    }

                                                }



                                                var ValueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                if (ValueChange != null)
                                                {
                                                    ValueChange.ISACTIVE = 0;
                                                    ValueChange.MODIFIEDBY = currentUser;
                                                    ValueChange.MODIFIEDLOCATION = currentLocation;
                                                    ValueChange.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                                else
                                                {
                                                    var ValueChangeBatchList = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != null && x.BATCHID != 0 && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                    if (ValueChangeBatchList != null)
                                                    {

                                                        decimal cahangeAmount = 0;

                                                        cahangeAmount = Convert.ToDecimal(ValueChangeBatchList.AMOUNT) * -1;

                                                        var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ValueChangeBatchList.RECONCILEGLDETAILID, AMOUNT = cahangeAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, BATCHREFID = ValueChangeBatchList.BATCHID, STATEMENTID = ValueChangeBatchList.STATEMENTID };
                                                        sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);



                                                    }

                                                }

                                                ReoclcileGlDetail.STATUS = 790;
                                            }

                                            if ((item.STATUS == 135 || item.STATUS == 305 || item.STATUS == 310 || item.STATUS == 600 || item.STATUS == 605 || item.STATUS == 610) && item.UNDERREMITANCESTATUS == true)
                                            {
                                                ReoclcileGlDetail.STATUS = 790;
                                                var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                if (BsDetail != null)
                                                {
                                                    BsDetail.STATUS = 0;
                                                    BsDetail.MODIFIEDBY = currentUser;
                                                    BsDetail.MODIFIEDLOCATION = currentLocation;
                                                    BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                }

                                            }
                                            else if ((item.STATUS == 135 || item.STATUS == 305 || item.STATUS == 310 || item.STATUS == 600 || item.STATUS == 605 || item.STATUS == 610) && (item.ISSUEDCHEQUESTATUS == true || item.HEADOFFICEDEPOSITSTATUS == true || (item.NEWREMARK != "" && item.NEWREMARK != null)))
                                            {
                                                ReoclcileGlDetail.STATUS = 790;
                                                var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                if (BsDetail != null)
                                                {
                                                    BsDetail.STATUS = 0;
                                                    BsDetail.MODIFIEDBY = currentUser;
                                                    BsDetail.MODIFIEDLOCATION = currentLocation;
                                                    BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                            }
                                            else if (item.STATUS == 135 || item.STATUS == 305 || item.STATUS == 310 || item.STATUS == 600 || item.STATUS == 605 || item.STATUS == 610)
                                            {
                                                ReoclcileGlDetail.STATUS = 790;
                                                var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                if (BsDetail != null)
                                                {
                                                    BsDetail.STATUS = 0;
                                                    BsDetail.MODIFIEDBY = currentUser;
                                                    BsDetail.MODIFIEDLOCATION = currentLocation;
                                                    BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                            }

                                            if ((item.STATUS == 315 || item.STATUS == 615) && item.UNDERREMITANCESTATUS == true)
                                            {
                                                ReoclcileGlDetail.STATUS = 790;
                                                var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                if (CCDetail != null)
                                                {
                                                    CCDetail.STATUS = 0;
                                                    CCDetail.MODIFIEDBY = currentUser;
                                                    CCDetail.MODIFIEDLOCATION = currentLocation;
                                                    CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                }

                                            }
                                            else if ((item.STATUS == 315 || item.STATUS == 615) && (item.MNUALPUNCHSTATUS == true || item.CCOFFLINESTATUS == true || (item.NEWREMARK != "" && item.NEWREMARK != null)))
                                            {
                                                ReoclcileGlDetail.STATUS = 790;
                                                var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                if (CCDetail != null)
                                                {
                                                    CCDetail.STATUS = 0;
                                                    CCDetail.MODIFIEDBY = currentUser;
                                                    CCDetail.MODIFIEDLOCATION = currentLocation;
                                                    CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                }

                                            }
                                            else if (item.STATUS == 315 || item.STATUS == 615)
                                            {
                                                ReoclcileGlDetail.STATUS = 790;
                                                var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                if (CCDetail != null)
                                                {
                                                    CCDetail.STATUS = 0;
                                                    CCDetail.MODIFIEDBY = currentUser;
                                                    CCDetail.MODIFIEDLOCATION = currentLocation;
                                                    CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                }
                                            }

                                            if ((item.STATUS == 325 || item.STATUS == 525) && item.UNDERREMITANCESTATUS == true)
                                            {
                                                ReoclcileGlDetail.STATUS = 790;

                                                if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                                {
                                                    var ccDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID).ToList();

                                                    if (ccDetailList.Count > 0)
                                                    {
                                                        foreach (var ccitem in ccDetailList)
                                                        {
                                                            ccitem.STATUS = 0;
                                                            ccitem.MODIFIEDBY = currentUser;
                                                            ccitem.MODIFIEDLOCATION = currentLocation;
                                                            ccitem.MODIFIEDDATETIME = DateTime.Now;
                                                            ccitem.EFMATCHDETID = 0;
                                                        }
                                                    }


                                                }
                                                else if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 2 || ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 3 || ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 4)
                                                {
                                                    var BsDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID).ToList();

                                                    if (BsDetailList.Count > 0)
                                                    {
                                                        foreach (var bsitem in BsDetailList)
                                                        {
                                                            bsitem.STATUS = 0;
                                                            bsitem.MODIFIEDBY = currentUser;
                                                            bsitem.MODIFIEDLOCATION = currentLocation;
                                                            bsitem.MODIFIEDDATETIME = DateTime.Now;
                                                            bsitem.EFMATCHDETID = 0;
                                                        }
                                                    }

                                                }

                                            }
                                            else if ((item.STATUS == 325 || item.STATUS == 525) && (item.MNUALPUNCHSTATUS == true || item.CCOFFLINESTATUS == true || (item.NEWREMARK != "" && item.NEWREMARK != null)))
                                            {
                                                ReoclcileGlDetail.STATUS = 790;

                                                if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                                {
                                                    var ccDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID).ToList();

                                                    if (ccDetailList.Count > 0)
                                                    {
                                                        foreach (var ccitem in ccDetailList)
                                                        {
                                                            ccitem.STATUS = 0;
                                                            ccitem.MODIFIEDBY = currentUser;
                                                            ccitem.MODIFIEDLOCATION = currentLocation;
                                                            ccitem.MODIFIEDDATETIME = DateTime.Now;
                                                            ccitem.EFMATCHDETID = 0;
                                                        }
                                                    }


                                                }
                                                else if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 2 || ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 3 || ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 4)
                                                {
                                                    var BsDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID).ToList();

                                                    if (BsDetailList.Count > 0)
                                                    {
                                                        foreach (var bsitem in BsDetailList)
                                                        {
                                                            bsitem.STATUS = 0;
                                                            bsitem.MODIFIEDBY = currentUser;
                                                            bsitem.MODIFIEDLOCATION = currentLocation;
                                                            bsitem.MODIFIEDDATETIME = DateTime.Now;
                                                            bsitem.EFMATCHDETID = 0;
                                                        }
                                                    }

                                                }

                                            }
                                            else if (item.STATUS == 525)
                                            {
                                                ReoclcileGlDetail.STATUS = 790;

                                                if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                                {
                                                    var ccDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID).ToList();

                                                    if (ccDetailList.Count > 0)
                                                    {
                                                        foreach (var ccitem in ccDetailList)
                                                        {
                                                            ccitem.STATUS = 0;
                                                            ccitem.MODIFIEDBY = currentUser;
                                                            ccitem.MODIFIEDLOCATION = currentLocation;
                                                            ccitem.MODIFIEDDATETIME = DateTime.Now;
                                                            ccitem.EFMATCHDETID = 0;
                                                        }
                                                    }
                                                }
                                                else if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 2 || ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 3 || ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 4)
                                                {
                                                    var BsDetailList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID).ToList();

                                                    if (BsDetailList.Count > 0)
                                                    {
                                                        foreach (var bsitem in BsDetailList)
                                                        {
                                                            bsitem.STATUS = 0;
                                                            bsitem.MODIFIEDBY = currentUser;
                                                            bsitem.MODIFIEDLOCATION = currentLocation;
                                                            bsitem.MODIFIEDDATETIME = DateTime.Now;
                                                            bsitem.EFMATCHDETID = 0;
                                                        }
                                                    }

                                                }
                                            }

                                            if ((item.STATUS == 320 || item.STATUS == 620) && item.UNDERREMITANCESTATUS == true)
                                            {
                                                ReoclcileGlDetail.STATUS = 790;
                                                var statuses = new List<decimal> { 710, 715, 720, 725, 350, 355, 360, 150, 280, 380, 385, 390 };

                                                if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                                {


                                                    var CCItemList = sBRSEntities.TBL_MSUPLOADDETAIL
                                                        .Where(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID && x.ISACTIVE == 1)
                                                        .ToList();

                                                    if (CCItemList.Count > 0)
                                                    {
                                                        foreach (var CCItem in CCItemList)
                                                        {
                                                            var PoItem = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.STATEMENTID == CCItem.ID && x.ISACTIVE == 1 && x.STATEMENTTYPE == "CC");
                                                            if (PoItem != null)
                                                            {
                                                                PoItem.STATUS = 100;
                                                            }
                                                            CCItem.STATUS = 100;

                                                        }
                                                    }


                                                }
                                                else
                                                {
                                                    var BSItemList = sBRSEntities.TBL_BSUPLOADDETAIL
                                                        .Where(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID && x.ISACTIVE == 1)
                                                        .ToList();

                                                    if (BSItemList.Count > 0)
                                                    {
                                                        foreach (var BSItem in BSItemList)
                                                        {
                                                            var PoItem = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.STATEMENTID == BSItem.ID && x.ISACTIVE == 1 && x.STATEMENTTYPE == "BS");
                                                            if (PoItem != null)
                                                            {
                                                                PoItem.STATUS = 100;
                                                            }
                                                            BSItem.STATUS = 100;

                                                        }
                                                    }
                                                }


                                            }
                                            else if ((item.STATUS == 320 || item.STATUS == 620) && (item.MNUALPUNCHSTATUS == true || item.CCOFFLINESTATUS == true || item.ISSUEDCHEQUESTATUS == true || item.HEADOFFICEDEPOSITSTATUS == true || (item.NEWREMARK != "" && item.NEWREMARK != null)))
                                            {
                                                ReoclcileGlDetail.STATUS = 790;
                                                var statuses = new List<decimal> { 710, 715, 720, 725, 350, 355, 360, 150, 280, 380, 385, 390 };

                                                if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                                {


                                                    var CCItemList = sBRSEntities.TBL_MSUPLOADDETAIL
                                                        .Where(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID && x.ISACTIVE == 1)
                                                        .ToList();

                                                    if (CCItemList.Count > 0)
                                                    {
                                                        foreach (var CCItem in CCItemList)
                                                        {
                                                            var PoItem = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.STATEMENTID == CCItem.ID && x.ISACTIVE == 1 && x.STATEMENTTYPE == "CC");
                                                            if (PoItem != null)
                                                            {
                                                                PoItem.STATUS = 100;
                                                            }
                                                            CCItem.STATUS = 100;

                                                        }
                                                    }


                                                }
                                                else
                                                {
                                                    var BSItemList = sBRSEntities.TBL_BSUPLOADDETAIL
                                                        .Where(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID && x.ISACTIVE == 1)
                                                        .ToList();

                                                    if (BSItemList.Count > 0)
                                                    {
                                                        foreach (var BSItem in BSItemList)
                                                        {
                                                            var PoItem = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.STATEMENTID == BSItem.ID && x.ISACTIVE == 1 && x.STATEMENTTYPE == "BS");
                                                            if (PoItem != null)
                                                            {
                                                                PoItem.STATUS = 100;
                                                            }
                                                            BSItem.STATUS = 100;

                                                        }
                                                    }
                                                }

                                            }
                                            else if (item.STATUS == 320 || item.STATUS == 620)
                                            {
                                                ReoclcileGlDetail.STATUS = 790;
                                                var statuses = new List<decimal> { 710, 715, 720, 725, 350, 355, 360, 150, 280, 380, 385, 390 };

                                                if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                                {
                                                    

                                                    var CCItemList = sBRSEntities.TBL_MSUPLOADDETAIL
                                                        .Where(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID && x.ISACTIVE ==1)
                                                        .ToList();

                                                    if (CCItemList.Count>0)
                                                    {
                                                        foreach (var CCItem in CCItemList)
                                                        {
                                                            var PoItem = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.STATEMENTID == CCItem.ID && x.ISACTIVE == 1 && x.STATEMENTTYPE =="CC");
                                                            if (PoItem !=null)
                                                            {
                                                                PoItem.STATUS = 100;
                                                            }
                                                            CCItem.STATUS = 100;
                                                            
                                                        }
                                                    }

                                                  
                                                }
                                                else
                                                {
                                                    var BSItemList = sBRSEntities.TBL_BSUPLOADDETAIL
                                                        .Where(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.EFMATCHDETID == ReoclcileGlDetail.CASHBOOKID && x.ISACTIVE == 1)
                                                        .ToList();

                                                    if (BSItemList.Count > 0)
                                                    {
                                                        foreach (var BSItem in BSItemList)
                                                        {
                                                            var PoItem = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS.HasValue && statuses.Contains(x.STATUS.Value)) && x.STATEMENTID == BSItem.ID && x.ISACTIVE == 1 && x.STATEMENTTYPE == "BS");
                                                            if (PoItem != null)
                                                            {
                                                                PoItem.STATUS = 100;
                                                            }
                                                            BSItem.STATUS = 100;

                                                        }
                                                    }
                                                }
                                              
                                            }

                                            else if (item.STATUS == 505 || item.STATUS == 630)
                                            {
                                                var paymentMode = sBRSEntities.TBL_PAYMENTMODE.Find(item.TRANSACTIONPAYMENTMODE);
                                                if (paymentMode != null)
                                                {
                                                    if ((paymentMode.NAME == "Bank Slip" || paymentMode.NAME == "Cheque" || paymentMode.NAME == "Western Union") && item.UNDERREMITANCESTATUS == true)
                                                    {
                                                        ReoclcileGlDetail.STATUS = 790;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = 0;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if ((paymentMode.NAME == "Bank Slip" || paymentMode.NAME == "Cheque" || paymentMode.NAME == "Western Union") && (item.HEADOFFICEDEPOSITSTATUS == true || item.ISSUEDCHEQUESTATUS == true || (item.NEWREMARK != "" && item.NEWREMARK != null)))
                                                    {
                                                        ReoclcileGlDetail.STATUS = 790;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = 0;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (paymentMode.NAME == "Bank Slip" || paymentMode.NAME == "Cheque" || paymentMode.NAME == "Western Union")
                                                    {
                                                        ReoclcileGlDetail.STATUS = 790;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = 0;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    if (paymentMode.NAME == "Credit Card" && item.UNDERREMITANCESTATUS == true)
                                                    {
                                                        ReoclcileGlDetail.STATUS = 790;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = 0;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (paymentMode.NAME == "Credit Card" && (item.MNUALPUNCHSTATUS == true || item.CCOFFLINESTATUS == true || (item.NEWREMARK != "" && item.NEWREMARK != null)))
                                                    {
                                                        ReoclcileGlDetail.STATUS = 790;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = 0;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (paymentMode.NAME == "Credit Card")
                                                    {
                                                        ReoclcileGlDetail.STATUS = 790;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(ReoclcileGlDetail.STATEMENTID);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = 0;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }

                                                    }


                                                }

                                            }
                                        }
                                        else if (item.STATUS == 140)
                                        {
                                            //var paymentMode = sBRSEntities.TBL_PAYMENTMODE.Find(item.TRANSACTIONPAYMENTMODE);
                                            var RecFmDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.ID == item.ReconcileGLId && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)).ToList();
                                            if (item.TRANSACTIONPAYMENTMODE == 2 || item.TRANSACTIONPAYMENTMODE == 3 || item.TRANSACTIONPAYMENTMODE == 4)
                                            {
                                                var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.StatementID && x.STATUS == 0);

                                                if (BsDetail != null && RecFmDetail != null)
                                                {
                                                    BsDetail.STATUS = 625;
                                                    BsDetail.MODIFIEDBY = currentUser;
                                                    BsDetail.MODIFIEDLOCATION = currentLocation;
                                                    BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                    ReoclcileGlDetail.STATUS = 625;
                                                    ReoclcileGlDetail.STATEMENTID = item.StatementID;
                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (item.SelectedTransBank != null)
                                                    {
                                                        BankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                        if (ReoclcileGlDetail.TRANSACTIONBANKID != item.SelectedTransBank.ID)
                                                        {
                                                            var recBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                            if (recBankChangeExist != null)
                                                            {
                                                                recBankChangeExist.ISACTIVE = 0;
                                                            }
                                                            var bankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (bankChange != null)
                                                            {
                                                                if (bankChange.CURRENTBANKID == item.SelectedTransBank.ID)
                                                                {
                                                                    if (bankChange.STATEMENTID == item.StatementID)
                                                                    {
                                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID, BATCHREFID = bankChange.BATCHID };
                                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                                    }
                                                                    else
                                                                    {
                                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID };
                                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID };
                                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID };
                                                                sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                            }


                                                        }
                                                    }

                                                }

                                            }
                                            else if (item.TRANSACTIONPAYMENTMODE == 1)
                                            {
                                                var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.StatementID && x.STATUS == 0);
                                                if (CCDetail != null && RecFmDetail != null)
                                                {
                                                    CCDetail.STATUS = 625;
                                                    CCDetail.MODIFIEDBY = currentUser;
                                                    CCDetail.MODIFIEDLOCATION = currentLocation;
                                                    CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                    ReoclcileGlDetail.STATUS = 625;
                                                    ReoclcileGlDetail.STATEMENTID = item.StatementID;
                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (item.SelectedTransBank != null)
                                                    {
                                                        var merchDet = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == CCDetail.CCUPLOADDTLID);
                                                        BankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                        if (ReoclcileGlDetail.TRANSACTIONBANKID != item.SelectedTransBank.ID)
                                                        {
                                                            var recBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                            if (recBankChangeExist != null)
                                                            {
                                                                recBankChangeExist.ISACTIVE = 0;
                                                            }

                                                            var bankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (bankChange != null)
                                                            {
                                                                if (bankChange.CURRENTBANKID == item.SelectedTransBank.ID)
                                                                {
                                                                    if (bankChange.STATEMENTID == item.StatementID)
                                                                    {
                                                                        if (merchDet != null)
                                                                        {

                                                                            if ((merchDet.BMSTATUS == 1000 || merchDet.BMSTATUS == 1035) && (merchDet.MCCSTATUS == 1015 || merchDet.MCCSTATUS == 1030))
                                                                            {
                                                                                var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = bankChange.RECONCILEGLDETAILID, PREVBANKID = bankChange.PREVBANKID, CURRENTBANKID = bankChange.CURRENTBANKID, AMOUNT = bankChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID, BATCHREFID = bankChange.BATCHID };
                                                                                sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                                            }
                                                                        }



                                                                    }
                                                                    else
                                                                    {
                                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID };
                                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                                    }


                                                                }
                                                                else
                                                                {
                                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID };
                                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = item.SelectedTransBank.ID, AMOUNT = item.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = item.StatementID };
                                                                sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                            }

                                                        }
                                                    }

                                                }

                                            }



                                        }

                                        else if (item.UNDERREMITANCESTATUS == true)
                                        {
                                            ReoclcileGlDetail.STATUS = 790;

                                        }
                                        else
                                        {
                                            if (item.NEWAMOUNT != 0 && item.SelectedTransBank != null && (item.NEWDOCUMENTNO != "" && item.NEWDOCUMENTNO != null))
                                            {
                                                BankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                var MatchStatus = CheckManualMatch(item.NEWAMOUNT, item.BANKID, item.SelectedTransBank.ID, item.SITEID, item.NEWDOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),true);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 790)
                                                {
                                                    var BalanceAmount = item.NEWAMOUNT - item.AMOUNT;
                                                    var testAmt = String.Format("{0:#,0.000}", BalanceAmount);
                                                    if (testAmt != "0.000")
                                                    {

                                                        var recValueChangeExist = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                        if (recValueChangeExist != null)
                                                        {
                                                            recValueChangeExist.ISACTIVE = 0;
                                                        }
                                                        if (MatchStatus.StatementType == "BS")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                            }
                                                        }
                                                        else if (MatchStatus.StatementType == "CC")
                                                        {

                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var msDet = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == MatchStatus.SataementId);

                                                                    if (msDet != null && (msDet.MCCSTATUS == 1015 || msDet.MCCSTATUS == 1030))
                                                                    {
                                                                        var merchDet = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == msDet.CCUPLOADDTLID);
                                                                        if (merchDet != null)
                                                                        {
                                                                            if ((merchDet.BMSTATUS == 1000 || merchDet.BMSTATUS == 1035) && (merchDet.MCCSTATUS == 1015 || merchDet.MCCSTATUS == 1030))
                                                                            {
                                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }   
                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                            }


                                                        }
                                                    }

                                                    if (MatchStatus.ManualStatus == 650 || MatchStatus.ManualStatus == 655 || MatchStatus.ManualStatus == 675 || MatchStatus.ManualStatus == 680 || MatchStatus.ManualStatus == 685 || MatchStatus.ManualStatus == 695 || MatchStatus.ManualStatus == 705)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }
                                                    else if (MatchStatus.ManualStatus == 640 || MatchStatus.ManualStatus == 645 || MatchStatus.ManualStatus == 660 || MatchStatus.ManualStatus == 665 || MatchStatus.ManualStatus == 670 || MatchStatus.ManualStatus == 690 || MatchStatus.ManualStatus == 700)
                                                    {
                                                        if (item.SelectedTransBank.ID != item.BANKID)
                                                        {
                                                            newbankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                        }
                                                    }
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;

                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = MatchStatus.ManualStatus;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;

                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = MatchStatus.ManualStatus;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 790)
                                                {
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                }
                                            }
                                            else if (item.NEWAMOUNT != 0 && item.SelectedTransBank != null && (item.NEWDOCUMENTNO == "" || item.NEWDOCUMENTNO == null))
                                            {
                                                BankId = Convert.ToInt32(item.SelectedTransBank.ID);

                                                var MatchStatus = CheckManualMatch(item.NEWAMOUNT, item.BANKID, item.SelectedTransBank.ID, item.SITEID, item.DOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),true);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 790)
                                                {

                                                    var BalanceAmount = item.NEWAMOUNT - item.AMOUNT;
                                                    var testAmt = String.Format("{0:#,0.000}", BalanceAmount);
                                                    if (testAmt != "0.000")
                                                    {


                                                        var recValueChangeExist = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                        if (recValueChangeExist != null)
                                                        {
                                                            recValueChangeExist.ISACTIVE = 0;
                                                        }
                                                        if (MatchStatus.StatementType == "BS")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }   
                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                            }
                                                        }
                                                        else if (MatchStatus.StatementType == "CC")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var msDet = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == MatchStatus.SataementId);

                                                                    if (msDet != null && (msDet.MCCSTATUS == 1015 || msDet.MCCSTATUS == 1030))
                                                                    {
                                                                        var merchDet = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == msDet.CCUPLOADDTLID);
                                                                        if (merchDet != null)
                                                                        {
                                                                            if ((merchDet.BMSTATUS == 1000 || merchDet.BMSTATUS == 1035) && (merchDet.MCCSTATUS == 1015 || merchDet.MCCSTATUS == 1030))
                                                                            {
                                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                                
                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                            }



                                                        }
                                                    }


                                                    if (MatchStatus.ManualStatus == 650 || MatchStatus.ManualStatus == 655 || MatchStatus.ManualStatus == 675 || MatchStatus.ManualStatus == 680 || MatchStatus.ManualStatus == 685 || MatchStatus.ManualStatus == 695 || MatchStatus.ManualStatus == 705)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }
                                                    else if (MatchStatus.ManualStatus == 640 || MatchStatus.ManualStatus == 645 || MatchStatus.ManualStatus == 660 || MatchStatus.ManualStatus == 665 || MatchStatus.ManualStatus == 670 || MatchStatus.ManualStatus == 690 || MatchStatus.ManualStatus == 700)
                                                    {
                                                        if (item.SelectedTransBank.ID != item.BANKID)
                                                        {
                                                            newbankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                        }
                                                    }

                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (BsDetail != null)
                                                        {

                                                            BsDetail.STATUS = MatchStatus.ManualStatus;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = MatchStatus.ManualStatus;

                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 790)
                                                {
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                }
                                            }
                                            else if (item.NEWAMOUNT != 0 && item.SelectedTransBank == null && (item.NEWDOCUMENTNO == "" || item.NEWDOCUMENTNO == null))
                                            {

                                                var MatchStatus = CheckManualMatch(item.NEWAMOUNT, item.BANKID, item.BANKID, item.SITEID, item.DOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),true);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 790)
                                                {
                                                    var BalanceAmount = item.NEWAMOUNT - item.AMOUNT;
                                                    var testAmt = String.Format("{0:#,0.000}", BalanceAmount);
                                                    if (testAmt != "0.000")
                                                    {

                                                        var recValueChangeExist = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                        if (recValueChangeExist != null)
                                                        {
                                                            recValueChangeExist.ISACTIVE = 0;
                                                        }
                                                        if (MatchStatus.StatementType == "BS")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                            }
                                                        }
                                                        else if (MatchStatus.StatementType == "CC")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var msDet = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == MatchStatus.SataementId);

                                                                    if (msDet != null && (msDet.MCCSTATUS == 1015 || msDet.MCCSTATUS == 1030))
                                                                    {
                                                                        var merchDet = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == msDet.CCUPLOADDTLID);
                                                                        if (merchDet != null)
                                                                        {
                                                                            if ((merchDet.BMSTATUS == 1000 || merchDet.BMSTATUS == 1035) && (merchDet.MCCSTATUS == 1015 || merchDet.MCCSTATUS == 1030))
                                                                            {
                                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }

                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                            }



                                                        }
                                                    }


                                                    if (MatchStatus.ManualStatus == 650 || MatchStatus.ManualStatus == 655 || MatchStatus.ManualStatus == 675 || MatchStatus.ManualStatus == 680 || MatchStatus.ManualStatus == 685 || MatchStatus.ManualStatus == 695 || MatchStatus.ManualStatus == 705)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }

                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = MatchStatus.ManualStatus;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = MatchStatus.ManualStatus;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 790)
                                                {
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                }
                                            }
                                            else if (item.NEWAMOUNT == 0 && item.SelectedTransBank != null && (item.NEWDOCUMENTNO == "" || item.NEWDOCUMENTNO == null))
                                            {
                                                BankId = Convert.ToInt32(item.SelectedTransBank.ID);

                                                var MatchStatus = CheckManualMatch(item.AMOUNT, item.BANKID, item.SelectedTransBank.ID, item.SITEID, item.DOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),false);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 790)
                                                {
                                                    if (MatchStatus.ManualStatus == 650 || MatchStatus.ManualStatus == 655 || MatchStatus.ManualStatus == 675 || MatchStatus.ManualStatus == 680 || MatchStatus.ManualStatus == 685 || MatchStatus.ManualStatus == 695 || MatchStatus.ManualStatus == 705)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }
                                                    else if (MatchStatus.ManualStatus == 640 || MatchStatus.ManualStatus == 645 || MatchStatus.ManualStatus == 660 || MatchStatus.ManualStatus == 665 || MatchStatus.ManualStatus == 670 || MatchStatus.ManualStatus == 690 || MatchStatus.ManualStatus == 700)
                                                    {
                                                        if (item.SelectedTransBank.ID != item.BANKID)
                                                        {
                                                            newbankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                        }
                                                    }
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = MatchStatus.ManualStatus;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = MatchStatus.ManualStatus;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }
                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 790)
                                                {
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                }
                                            }
                                            else if (item.NEWAMOUNT == 0 && item.SelectedTransBank != null && (item.NEWDOCUMENTNO != "" && item.NEWDOCUMENTNO != null))
                                            {
                                                BankId = Convert.ToInt32(item.SelectedTransBank.ID);

                                                var MatchStatus = CheckManualMatch(item.AMOUNT, item.BANKID, item.SelectedTransBank.ID, item.SITEID, item.NEWDOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),false);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 790)
                                                {
                                                    if (MatchStatus.ManualStatus == 650 || MatchStatus.ManualStatus == 655 || MatchStatus.ManualStatus == 675 || MatchStatus.ManualStatus == 680 || MatchStatus.ManualStatus == 685 || MatchStatus.ManualStatus == 695 || MatchStatus.ManualStatus == 705)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }
                                                    else if (MatchStatus.ManualStatus == 640 || MatchStatus.ManualStatus == 645 || MatchStatus.ManualStatus == 660 || MatchStatus.ManualStatus == 665 || MatchStatus.ManualStatus == 670 || MatchStatus.ManualStatus == 690 || MatchStatus.ManualStatus == 700)
                                                    {
                                                        if (item.SelectedTransBank.ID != item.BANKID)
                                                        {
                                                            newbankId = Convert.ToInt32(item.SelectedTransBank.ID);
                                                        }
                                                    }
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = MatchStatus.ManualStatus;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = MatchStatus.ManualStatus;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 790)
                                                {
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                }
                                            }
                                            else if (item.NEWAMOUNT == 0 && item.SelectedTransBank == null && (item.NEWDOCUMENTNO != "" && item.NEWDOCUMENTNO != null))
                                            {
                                                var MatchStatus = CheckManualMatch(item.AMOUNT, item.BANKID, item.BANKID, item.SITEID, item.NEWDOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),false);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 790)
                                                {
                                                    if (MatchStatus.ManualStatus == 650 || MatchStatus.ManualStatus == 655 || MatchStatus.ManualStatus == 675 || MatchStatus.ManualStatus == 680 || MatchStatus.ManualStatus == 685 || MatchStatus.ManualStatus == 695 || MatchStatus.ManualStatus == 705)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (BsDetail != null)
                                                        {
                                                            BsDetail.STATUS = MatchStatus.ManualStatus;
                                                            BsDetail.MODIFIEDBY = currentUser;
                                                            BsDetail.MODIFIEDLOCATION = currentLocation;
                                                            BsDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        if (CCDetail != null)
                                                        {
                                                            CCDetail.STATUS = MatchStatus.ManualStatus;
                                                            CCDetail.MODIFIEDBY = currentUser;
                                                            CCDetail.MODIFIEDLOCATION = currentLocation;
                                                            CCDetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 790)
                                                {
                                                    // ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;
                                                    ReoclcileGlDetail.STATUS = 790;

                                                }
                                            }
                                            else if (item.NEWAMOUNT != 0 && item.SelectedTransBank == null && (item.NEWDOCUMENTNO != "" && item.NEWDOCUMENTNO != null))
                                            {
                                                var MatchStatus = CheckManualMatch(item.NEWAMOUNT, item.BANKID, item.BANKID, item.SITEID, item.NEWDOCUMENTNO, item.TRANSACTIONPAYMENTMODE, item.ACCOUNTTYPE, "", item.STATUS, employeeType, currentUser, currentLocation, Convert.ToInt32(ReoclcileGlDetail.CASHBOOKID),true);
                                                if (MatchStatus.ManualStatus != 0 && MatchStatus.ManualStatus != 790)
                                                {
                                                    var BalanceAmount = item.NEWAMOUNT - item.AMOUNT;
                                                    var testAmt = String.Format("{0:#,0.000}", BalanceAmount);
                                                    if (testAmt != "0.000")
                                                    {


                                                        var recValueChangeExist = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));

                                                        if (recValueChangeExist != null)
                                                        {
                                                            recValueChangeExist.ISACTIVE = 0;
                                                        }
                                                        if (MatchStatus.StatementType == "BS")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                               
                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                            }
                                                        }
                                                        else if (MatchStatus.StatementType == "CC")
                                                        {
                                                            var valueChange = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                            if (valueChange != null)
                                                            {
                                                                if (valueChange.STATEMENTID == MatchStatus.SataementId)
                                                                {

                                                                    var msDet = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == MatchStatus.SataementId);

                                                                    if (msDet != null && (msDet.MCCSTATUS == 1015 || msDet.MCCSTATUS == 1030))
                                                                    {
                                                                        var merchDet = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == msDet.CCUPLOADDTLID);
                                                                        if (merchDet != null)
                                                                        {
                                                                            if ((merchDet.BMSTATUS == 1000 || merchDet.BMSTATUS == 1035) && (merchDet.MCCSTATUS == 1015 || merchDet.MCCSTATUS == 1030))
                                                                            {
                                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = valueChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = valueChange.STATEMENTID, BATCHREFID = valueChange.BATCHID };
                                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);

                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                    sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                var tBL_RECONCILEGLVALUECHANGE = new TBL_RECONCILEGLVALUECHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, AMOUNT = BalanceAmount, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = MatchStatus.SataementId };
                                                                sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Add(tBL_RECONCILEGLVALUECHANGE);
                                                            }



                                                        }
                                                    }

                                                    if (MatchStatus.ManualStatus == 650 || MatchStatus.ManualStatus == 655 || MatchStatus.ManualStatus == 675 || MatchStatus.ManualStatus == 680 || MatchStatus.ManualStatus == 685 || MatchStatus.ManualStatus == 695 || MatchStatus.ManualStatus == 705)
                                                    {
                                                        newbankId = MatchStatus.changeBankId;
                                                    }

                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;

                                                    ReoclcileGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                                    if (MatchStatus.StatementType == "BS")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        BsDetail.STATUS = MatchStatus.ManualStatus;
                                                        BsDetail.MODIFIEDBY = currentUser;
                                                        BsDetail.MODIFIEDLOCATION = currentLocation;
                                                        BsDetail.MODIFIEDDATETIME = DateTime.Now;

                                                    }
                                                    else if (MatchStatus.StatementType == "CC")
                                                    {
                                                        ReoclcileGlDetail.STATEMENTID = MatchStatus.SataementId;
                                                        var CCDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Find(MatchStatus.SataementId);
                                                        CCDetail.STATUS = MatchStatus.ManualStatus;
                                                        CCDetail.MODIFIEDBY = currentUser;
                                                        CCDetail.MODIFIEDLOCATION = currentLocation;
                                                        CCDetail.MODIFIEDDATETIME = DateTime.Now;

                                                    }
                                                    else if (MatchStatus.StatementType == "TB")
                                                    {
                                                        var PODetail = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => x.STATEMENTID == MatchStatus.SataementId);
                                                        if (PODetail != null)
                                                        {
                                                            ReoclcileGlDetail.STATEMENTID = PODetail.STATEMENTID;
                                                            PODetail.STATUS = MatchStatus.ManualStatus;
                                                            PODetail.MODIFIEDBY = currentUser;
                                                            PODetail.MODIFIEDLOCATION = currentLocation;
                                                            PODetail.MODIFIEDDATETIME = DateTime.Now;
                                                        }


                                                    }

                                                }
                                                else if (MatchStatus.ManualStatus == 790)
                                                {
                                                    ReoclcileGlDetail.STATUS = MatchStatus.ManualStatus;
                                                    // ReoclcileGlDetail.STATUS = item.STATUS;
                                                }
                                            }


                                            else if (item.NEWAMOUNT == 0 && item.SelectedTransBank == null && (item.NEWDOCUMENTNO == "" || item.NEWDOCUMENTNO == null) && item.UNDERREMITANCESTATUS == false && item.NEWREMARK != null)
                                            {
                                                ReoclcileGlDetail.STATUS = 790;

                                            }
                                            else if (item.NEWAMOUNT == 0 && item.SelectedTransBank == null && (item.NEWDOCUMENTNO == "" || item.NEWDOCUMENTNO == null) && item.UNDERREMITANCESTATUS == false && (item.CCOFFLINESTATUS == true || item.MNUALPUNCHSTATUS == true || item.HEADOFFICEDEPOSITSTATUS == true || item.ISSUEDCHEQUESTATUS == true))
                                            {
                                                ReoclcileGlDetail.STATUS = 790;

                                            }

                                        }
                                        var CashBookDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(ReoclcileGlDetail.CASHBOOKID);
                                        if (CashBookDetail != null)
                                        {
                                            CashBookDetail.STATUS = ReoclcileGlDetail.STATUS;
                                        }

                                        var reasonId = 0;

                                        if (item.SelectedReason != null)
                                        {
                                            reasonId = Convert.ToInt32(item.SelectedReason.ID);
                                        }
                                        ReoclcileGlDetail.MODIFIEDBY = currentUser;
                                        ReoclcileGlDetail.MODIFIEDLOCATION = currentLocation;
                                        ReoclcileGlDetail.MODIFIEDDATETIME = DateTime.Now;
                                        ReoclcileGlDetail.RESSTATUS = 0;
                                        ReoclcileGlDetail.RESERVEDBY = "";
                                        ReoclcileGlDetail.AMOUNT = item.AMOUNT;
                                        ReoclcileGlDetail.REASONID = reasonId;
                                        ReoclcileGlDetail.UNDERREMITANCESTATUS = item.UNDERREMITANCESTATUS ? 1 : 0;
                                        ReoclcileGlDetail.MNUALPUNCHSTATUS = item.MNUALPUNCHSTATUS ? 1 : 0;
                                        ReoclcileGlDetail.CCOFFLINESTATUS = item.CCOFFLINESTATUS ? 1 : 0;
                                        ReoclcileGlDetail.ISSUEDCHEQUESTATUS = item.ISSUEDCHEQUESTATUS ? 1 : 0;
                                        ReoclcileGlDetail.HEADOFFICEDEPOSITSTATUS = item.HEADOFFICEDEPOSITSTATUS ? 1 : 0;
                                        ReoclcileGlDetail.NOTE = item.NEWREMARK;

                                        var AllReserveList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.RESERVEDBY == currentUser && x.RESSTATUS == 1).ToList();

                                        if (AllReserveList != null)
                                        {
                                            if (AllReserveList.Count > 0)
                                            {
                                                foreach (var Ritem in AllReserveList)
                                                {
                                                    Ritem.RESSTATUS = 0;
                                                    Ritem.RESERVEDBY = "";
                                                }
                                            }
                                        }

                                        var reconcileHistoryExist = sBRSEntities.TBL_RECONCILEGLHISTORY.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1).ToList();
                                        if (reconcileHistoryExist.Count > 0)
                                        {
                                            foreach (var reconcileHistory in reconcileHistoryExist)
                                            {
                                                reconcileHistory.ISACTIVE = 0;
                                                reconcileHistory.MODIFIEDBY = currentUser;
                                                reconcileHistory.MODIFIEDLOCATION = currentLocation;
                                                reconcileHistory.MODIFIEDDATETIME = DateTime.Now;
                                            }
                                        }

                                        if (item.ImageList != null)
                                        {


                                            if (item.ImageList.Count > 0)
                                            {
                                                foreach (var BImage in item.ImageList)
                                                {
                                                    var path = @"C:\ReconcileDocuments";

                                                    if (!Directory.Exists(path))
                                                    {
                                                        DirectoryInfo DocFolder = Directory.CreateDirectory(path);

                                                    }


                                                    DirectoryInfo subDir = Directory.CreateDirectory(path + @"\" + BImage.ReconDedailId);


                                                    string ImageString = BImage.Image.Replace("data:image/png;base64,", "");
                                                    byte[] imageBytes = Convert.FromBase64String(ImageString);

                                                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                                                    var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.TYPE == "ImageId").FirstOrDefault();
                                                    // Convert byte[] to Image
                                                    ms.Write(imageBytes, 0, imageBytes.Length);
                                                    Image image = Image.FromStream(ms, true);
                                                    image.Save(path + @"\" + BImage.ReconDedailId + @"\" + tBL_SERIALSEQUENCE.SEQUENCE + ".png", System.Drawing.Imaging.ImageFormat.Png);
                                                    tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                                    sBRSEntities.SaveChanges();
                                                }
                                            }
                                        }


                                        if (newbankId != 0)
                                        {

                                            if (ReoclcileGlDetail.TRANSACTIONPAYMENTMODE == 1)
                                            {

                                                //  var msdetail = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == ReoclcileGlDetail.STATEMENTID);

                                                var recBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                if (recBankChangeExist != null)
                                                {
                                                    recBankChangeExist.ISACTIVE = 0;
                                                }

                                                var bankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                if (bankChange != null)
                                                {
                                                    if (bankChange.CURRENTBANKID == newbankId)
                                                    {

                                                        if (bankChange.STATEMENTID == ReoclcileGlDetail.STATEMENTID)
                                                        {
                                                            var msdetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == ReoclcileGlDetail.STATEMENTID);
                                                            if (msdetail.MCCSTATUS == 1015 || msdetail.MCCSTATUS == 1030)
                                                            {
                                                                var merchDet = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == msdetail.CCUPLOADDTLID);
                                                                if (merchDet != null)
                                                                {
                                                                    if (merchDet.BMSTATUS == 1000 || merchDet.BMSTATUS == 1035)
                                                                    {

                                                                        var tblReconcileBankChange1 = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = bankChange.RECONCILEGLDETAILID, PREVBANKID = bankChange.PREVBANKID, CURRENTBANKID = bankChange.CURRENTBANKID, AMOUNT = bankChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = bankChange.STATEMENTID, BATCHREFID = bankChange.BATCHID };
                                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange1);


                                                                    }
                                                                }

                                                            }

                                                        }
                                                        else
                                                        {
                                                            var tblReconcileBankChange1 = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = newbankId, AMOUNT = ReoclcileGlDetail.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = ReoclcileGlDetail.STATEMENTID };
                                                            sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange1);
                                                        }

                                                    }
                                                    else
                                                    {

                                                        var tblReconcileBankChange1 = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = newbankId, AMOUNT = ReoclcileGlDetail.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = ReoclcileGlDetail.STATEMENTID };
                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange1);
                                                    }
                                                }
                                                else
                                                {
                                                    var tblReconcileBankChange1 = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = newbankId, AMOUNT = ReoclcileGlDetail.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = ReoclcileGlDetail.STATEMENTID };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange1);
                                                }
                                            }
                                            else
                                            {
                                                var recBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.ISACTIVE == 1 && (x.BATCHID == null || x.BATCHID == 0) && (x.BATCHREFID == null || x.BATCHREFID == 0));
                                                if (recBankChangeExist != null)
                                                {
                                                    recBankChangeExist.ISACTIVE = 0;
                                                }
                                                var bankChange = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.RECONCILEGLDETAILID == ReoclcileGlDetail.ID && x.BATCHID != 0 && x.BATCHID != null && (x.BATCHREFID == 0 || x.BATCHREFID == null)).FirstOrDefault();
                                                if (bankChange != null)
                                                {
                                                    if (bankChange.STATEMENTID == ReoclcileGlDetail.STATEMENTID)
                                                    {
                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = bankChange.RECONCILEGLDETAILID, PREVBANKID = bankChange.PREVBANKID, CURRENTBANKID = bankChange.CURRENTBANKID, AMOUNT = bankChange.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = bankChange.STATEMENTID, BATCHREFID = bankChange.BATCHID };
                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                    }
                                                    else
                                                    {
                                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = newbankId, AMOUNT = ReoclcileGlDetail.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = ReoclcileGlDetail.STATEMENTID };
                                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                    }
                                                    
                                                }
                                                else
                                                {
                                                    var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, PREVBANKID = ReoclcileGlDetail.TRANSACTIONBANKID, CURRENTBANKID = newbankId, AMOUNT = ReoclcileGlDetail.AMOUNT, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, STATEMENTID = ReoclcileGlDetail.STATEMENTID };
                                                    sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                                }
                                            }

                                            var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, DOCUMENTNO = item.NEWDOCUMENTNO, AMOUNT = Convert.ToDecimal(item.NEWAMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = item.UNDERREMITANCESTATUS ? 1 : 0, TRANSACTIONBANKID = newbankId, REASONID = reasonId, TRANSACTIONPAYMENTMODE = item.TRANSACTIONPAYMENTMODE.ToString(), MANUALPUNCHSTATUS = item.MNUALPUNCHSTATUS ? 1 : 0, CCOFFLINESTATUS = item.CCOFFLINESTATUS ? 1 : 0, ACCOUNTTYPE = item.ACCOUNTTYPE, ISSUEDCHEQUESTATUS = item.ISSUEDCHEQUESTATUS ? 1 : 0, HEADOFFICEDEPOSITSTATUS = item.HEADOFFICEDEPOSITSTATUS ? 1 : 0, NOTE = item.NEWREMARK, STATUS = ReoclcileGlDetail.STATUS, TRANSACTIONDATE = ReoclcileGlDetail.TRANSACTIONDATE, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                            sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                        }
                                        else
                                        {
                                            var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = ReoclcileGlDetail.ID, DOCUMENTNO = item.NEWDOCUMENTNO, AMOUNT = Convert.ToDecimal(item.NEWAMOUNT), MATCHEDSTATUS = "", UNDERREMITANCESTATUS = item.UNDERREMITANCESTATUS ? 1 : 0, TRANSACTIONBANKID = BankId, REASONID = reasonId, TRANSACTIONPAYMENTMODE = item.TRANSACTIONPAYMENTMODE.ToString(), MANUALPUNCHSTATUS = item.MNUALPUNCHSTATUS ? 1 : 0, CCOFFLINESTATUS = item.CCOFFLINESTATUS ? 1 : 0, ACCOUNTTYPE = item.ACCOUNTTYPE, ISSUEDCHEQUESTATUS = item.ISSUEDCHEQUESTATUS ? 1 : 0, HEADOFFICEDEPOSITSTATUS = item.HEADOFFICEDEPOSITSTATUS ? 1 : 0, NOTE = item.NEWREMARK, STATUS = ReoclcileGlDetail.STATUS, TRANSACTIONDATE = ReoclcileGlDetail.TRANSACTIONDATE, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                            sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                        }

                                        sBRSEntities.SaveChanges();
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
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransactionMatchingCtrlLogic", "ProcessTransActions-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransactionMatchingCtrlLogic", "ProcessTransActions");

                return false;
            }
        }
        public ManualProcessEntity CheckManualMatch(decimal amount, decimal OldbankId, decimal NewbankId, int siteId, string DocumentNo, int paymentMode, string accountType, string VoucherNo, int status, string employeeType, string currentUser, string currentLocation, int CsahBookId,bool IsAmtChange)
        {
            ManualProcessEntity manualProcessEntity = new ManualProcessEntity();

            try
            {
                var DocumentType = sBRSEntities.TBL_PAYMENTMODE.Find(paymentMode).NAME;
                if (employeeType == "Tresury")
                {
                    if (!string.IsNullOrEmpty(DocumentType) && accountType == "Credit")
                    {
                        if (DocumentType.Trim() == "Bank Slip")
                        {
                            var SiteId = siteId.ToString();
                            var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.SITE_ID == SiteId && x.DOCUMENTNO.Trim() == DocumentNo.Trim() && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                            if (ReconcileItem != null)
                            {
                                manualProcessEntity.ManualStatus = 205;
                                manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                manualProcessEntity.StatementType = "BS";
                            }
                            else
                            {
                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.DOCUMENTNO.Trim() == DocumentNo.Trim() && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                if (ReconcileItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 210;
                                    manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                    manualProcessEntity.StatementType = "BS";
                                }
                                else
                                {
                                    ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.SITE_ID == SiteId && x.DOCUMENTNO.Trim() == DocumentNo.Trim() && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                    if (ReconcileItem != null)
                                    {
                                        manualProcessEntity.ManualStatus = 420;
                                        manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                        manualProcessEntity.StatementType = "BS";
                                        manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                    }
                                    else
                                    {
                                        ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO.Trim() == DocumentNo.Trim() && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                        if (ReconcileItem != null)
                                        {
                                            manualProcessEntity.ManualStatus = 425;
                                            manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                            manualProcessEntity.StatementType = "BS";
                                            manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                        }
                                        else
                                        {

                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATEMENTTYPE == "BS" && x.STATUS == 100 && x.DR_CR_TYPE == 1).ToList();


                                            if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                            {
                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                if (amount == POIAmount)
                                                {

                                                    foreach (var RecItem in ReconcileItemList)
                                                    {
                                                        RecItem.STATUS = 380;
                                                        manualProcessEntity.ManualStatus = 380;
                                                        manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                        manualProcessEntity.StatementType = "TB";
                                                        if (RecItem.STATEMENTTYPE == "BS")
                                                        {
                                                            var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                            if (BsItem != null)
                                                            {
                                                                BsItem.STATUS = 380;
                                                                //BsItem.MODIFIEDBY = currentUser;
                                                                //BsItem.MODIFIEDLOCATION = currentLocation;
                                                                //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                BsItem.EFMATCHDETID = CsahBookId;

                                                            }
                                                        }
                                                        else if (RecItem.STATEMENTTYPE == "CC")
                                                        {
                                                            var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                            if (CCItem != null)
                                                            {
                                                                CCItem.STATUS = 380;
                                                                //CCItem.MODIFIEDBY = currentUser;
                                                                //CCItem.MODIFIEDLOCATION = currentLocation;
                                                                //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                CCItem.EFMATCHDETID = CsahBookId;
                                                            }
                                                        }
                                                    }

                                                }
                                                else
                                                {
                                                    //if (status == 290)
                                                    //{
                                                    //    manualProcessEntity.ManualStatus = 290;
                                                    //    manualProcessEntity.SataementId = 0;
                                                    //}
                                                    //else
                                                    //{
                                                    //    manualProcessEntity.ManualStatus = 0;
                                                    //    manualProcessEntity.SataementId = 0;

                                                    //}

                                                    manualProcessEntity.ManualStatus = 290;
                                                    manualProcessEntity.SataementId = 0;


                                                }

                                            }
                                            else
                                            {
                                                //if (status == 290)
                                                //{
                                                //    manualProcessEntity.ManualStatus = 290;
                                                //    manualProcessEntity.SataementId = 0;
                                                //}
                                                //else
                                                //{
                                                //    manualProcessEntity.ManualStatus = 0;
                                                //    manualProcessEntity.SataementId = 0;
                                                //}

                                                manualProcessEntity.ManualStatus = 290;
                                                manualProcessEntity.SataementId = 0;
                                            }
                                        }

                                    }

                                }

                            }
                        }
                        else if (DocumentType.Trim() == "Credit Card")
                        {
                            var reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.NETAMOUNT == amount && x.AUTHCODE.Trim() == VoucherNo && x.BANKMASTERID == NewbankId && x.SITEID == siteId && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                            if (reconcileCCItem != null)
                            {
                                manualProcessEntity.ManualStatus = 220;
                                manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                manualProcessEntity.StatementType = "CC";
                            }
                            else
                            {
                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && x.BANKMASTERID == NewbankId && x.SITEID == siteId && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                if (reconcileCCItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 225;
                                    manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                    manualProcessEntity.StatementType = "CC";
                                }
                                else
                                {
                                    reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && x.BANKMASTERID == NewbankId && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                    if (reconcileCCItem != null)
                                    {
                                        manualProcessEntity.ManualStatus = 230;
                                        manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                        manualProcessEntity.StatementType = "CC";
                                    }
                                    else
                                    {
                                        reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.AUTHCODE.Trim() == "" && x.SITEID == siteId && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                        if (reconcileCCItem != null)
                                        {

                                            manualProcessEntity.ManualStatus = 235;
                                            manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                            manualProcessEntity.StatementType = "CC";
                                            manualProcessEntity.changeBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                            // CALL BANK CAHNGE
                                        }
                                        else
                                        {
                                            reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.SITEID == siteId && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                            if (reconcileCCItem != null)
                                            {
                                                manualProcessEntity.ManualStatus = 240;
                                                manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                                manualProcessEntity.StatementType = "CC";
                                                manualProcessEntity.changeBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                // CALL BANK CAHNGE
                                            }
                                            else
                                            {
                                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                                if (reconcileCCItem != null)
                                                {
                                                    manualProcessEntity.ManualStatus = 245;
                                                    manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                                    manualProcessEntity.StatementType = "CC";
                                                    manualProcessEntity.changeBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                    // CALL BANK CAHNGE
                                                }
                                                else
                                                {
                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATUS == 100 && x.STATEMENTTYPE == "CC" && x.DR_CR_TYPE == 1).ToList();


                                                    if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                                    {
                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                        if (amount == POIAmount)
                                                        {

                                                            foreach (var RecItem in ReconcileItemList)
                                                            {
                                                                RecItem.STATUS = 390;
                                                                manualProcessEntity.ManualStatus = 390;
                                                                manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                manualProcessEntity.StatementType = "TB";

                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                {
                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                    if (BsItem != null)
                                                                    {
                                                                        BsItem.STATUS = 390;
                                                                        //BsItem.MODIFIEDBY = currentUser;
                                                                        //BsItem.MODIFIEDLOCATION = currentLocation;
                                                                        //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        BsItem.EFMATCHDETID = CsahBookId;
                                                                    }
                                                                }
                                                                else if (RecItem.STATEMENTTYPE == "CC")
                                                                {
                                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                    if (CCItem != null)
                                                                    {
                                                                        CCItem.STATUS = 390;
                                                                        //CCItem.MODIFIEDBY = currentUser;
                                                                        //CCItem.MODIFIEDLOCATION = currentLocation;
                                                                        //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        CCItem.EFMATCHDETID = CsahBookId;
                                                                    }
                                                                }
                                                            }

                                                        }
                                                        else
                                                        {
                                                            //if (status == 290)
                                                            //{
                                                            //    manualProcessEntity.ManualStatus = 290;
                                                            //    manualProcessEntity.SataementId = 0;
                                                            //}
                                                            //else
                                                            //{
                                                            //    manualProcessEntity.ManualStatus = 0;
                                                            //    manualProcessEntity.SataementId = 0;

                                                            //}
                                                            manualProcessEntity.ManualStatus = 290;
                                                            manualProcessEntity.SataementId = 0;
                                                        }

                                                    }
                                                    else
                                                    {
                                                        //if (status == 290)
                                                        //{
                                                        //    manualProcessEntity.ManualStatus = 290;
                                                        //    manualProcessEntity.SataementId = 0;
                                                        //}
                                                        //else
                                                        //{
                                                        //    manualProcessEntity.ManualStatus = 0;
                                                        //    manualProcessEntity.SataementId = 0;
                                                        //}
                                                        manualProcessEntity.ManualStatus = 290;
                                                        manualProcessEntity.SataementId = 0;
                                                    }
                                                }

                                            }

                                        }

                                    }
                                }
                            }

                        }
                        else if (DocumentType.Trim() == "Cheque")
                        {
                            var SiteID = siteId.ToString();
                            var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.DOCUMENTNO.Trim() == DocumentNo && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 25 || x.STATUS == 305 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 605 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                            if (ReconcileItem != null)
                            {
                                manualProcessEntity.ManualStatus = 270;
                                manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                manualProcessEntity.StatementType = "BS";
                            }
                            else
                            {
                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO.Trim() == DocumentNo && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 25 || x.STATUS == 305 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 605 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                if (ReconcileItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 275;
                                    manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                    manualProcessEntity.StatementType = "BS";
                                    manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                }
                                else
                                {
                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATEMENTTYPE == "BS" && x.DR_CR_TYPE == 1 && x.STATUS == 100).ToList();


                                    if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                    {
                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                        if (amount == POIAmount)
                                        {

                                            foreach (var RecItem in ReconcileItemList)
                                            {
                                                RecItem.STATUS = 280;
                                                manualProcessEntity.ManualStatus = 280;
                                                manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                manualProcessEntity.StatementType = "TB";

                                                if (RecItem.STATEMENTTYPE == "BS")
                                                {
                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (BsItem != null)
                                                    {
                                                        BsItem.STATUS = 280;
                                                        //BsItem.MODIFIEDBY = currentUser;
                                                        //BsItem.MODIFIEDLOCATION = currentLocation;
                                                        //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                        BsItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                                else if (RecItem.STATEMENTTYPE == "CC")
                                                {
                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (CCItem != null)
                                                    {
                                                        CCItem.STATUS = 280;
                                                        //CCItem.MODIFIEDBY = currentUser;
                                                        //CCItem.MODIFIEDLOCATION = currentLocation;
                                                        //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                        CCItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }

                                            }

                                        }
                                        else
                                        {
                                            //if (status == 290)
                                            //{
                                            //    manualProcessEntity.ManualStatus = 290;
                                            //    manualProcessEntity.SataementId = 0;
                                            //}
                                            //else
                                            //{
                                            //    manualProcessEntity.ManualStatus = 0;
                                            //    manualProcessEntity.SataementId = 0;

                                            //}

                                            manualProcessEntity.ManualStatus = 290;
                                            manualProcessEntity.SataementId = 0;
                                        }

                                    }
                                    else
                                    {
                                        //if (status == 290)
                                        //{
                                        //    manualProcessEntity.ManualStatus = 290;
                                        //    manualProcessEntity.SataementId = 0;
                                        //}
                                        //else
                                        //{
                                        //    manualProcessEntity.ManualStatus = 0;
                                        //    manualProcessEntity.SataementId = 0;
                                        //}

                                        manualProcessEntity.ManualStatus = 290;
                                        manualProcessEntity.SataementId = 0;
                                    }
                                }
                            }
                        }

                        else if (DocumentType.Trim() == "Western Union")
                        {

                            var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.DOCUMENTNO.Trim() == DocumentNo && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 45 || x.STATUS == 310 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                            if (ReconcileItem != null)
                            {

                                manualProcessEntity.ManualStatus = 260;
                                manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                manualProcessEntity.StatementType = "BS";
                            }
                            else
                            {
                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO.Trim() == DocumentNo && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 45 || x.STATUS == 310 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                if (ReconcileItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 265;
                                    manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                    manualProcessEntity.StatementType = "BS";
                                    manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                }
                                else
                                {
                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATUS == 100 && x.STATEMENTTYPE == "BS" && x.DR_CR_TYPE == 1).ToList();


                                    if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                    {
                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                        if (amount == POIAmount)
                                        {

                                            foreach (var RecItem in ReconcileItemList)
                                            {
                                                RecItem.STATUS = 385;
                                                manualProcessEntity.ManualStatus = 385;
                                                manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                manualProcessEntity.StatementType = "TB";

                                                if (RecItem.STATEMENTTYPE == "BS")
                                                {
                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (BsItem != null)
                                                    {
                                                        BsItem.STATUS = 385;
                                                        //BsItem.MODIFIEDBY = currentUser;
                                                        //BsItem.MODIFIEDLOCATION = currentLocation;
                                                        //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                        BsItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                                else if (RecItem.STATEMENTTYPE == "CC")
                                                {
                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (CCItem != null)
                                                    {
                                                        CCItem.STATUS = 385;
                                                        //CCItem.MODIFIEDBY = currentUser;
                                                        //CCItem.MODIFIEDLOCATION = currentLocation;
                                                        //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                        CCItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }

                                            }

                                        }
                                        else
                                        {
                                            //if (status == 290)
                                            //{
                                            //    manualProcessEntity.ManualStatus = 290;
                                            //    manualProcessEntity.SataementId = 0;
                                            //}
                                            //else
                                            //{
                                            //    manualProcessEntity.ManualStatus = 0;
                                            //    manualProcessEntity.SataementId = 0;

                                            //}

                                            manualProcessEntity.ManualStatus = 290;
                                            manualProcessEntity.SataementId = 0;
                                        }

                                    }
                                    else
                                    {
                                        //if (status == 290)
                                        //{
                                        //    manualProcessEntity.ManualStatus = 290;
                                        //    manualProcessEntity.SataementId = 0;
                                        //}
                                        //else
                                        //{
                                        //    manualProcessEntity.ManualStatus = 0;
                                        //    manualProcessEntity.SataementId = 0;
                                        //}

                                        manualProcessEntity.ManualStatus = 290;
                                        manualProcessEntity.SataementId = 0;
                                    }
                                }


                            }


                        }
                    }
                    else if (!string.IsNullOrEmpty(DocumentType) && accountType == "Debit")
                    {
                        if (DocumentType.Trim() == "Bank Slip")
                        {
                            var SiteID = siteId.ToString();
                            var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.SITE_ID.Trim() == SiteID && x.DOCUMENTNO.Trim() == DocumentNo && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                            if (ReconcileItem != null)
                            {
                                manualProcessEntity.ManualStatus = 205;
                                manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                manualProcessEntity.StatementType = "BS";
                            }
                            else
                            {
                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.DOCUMENTNO.Trim() == DocumentNo && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                if (ReconcileItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 210;
                                    manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                    manualProcessEntity.StatementType = "BS";
                                }
                                else
                                {
                                    ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.SITE_ID == SiteID && x.DOCUMENTNO.Trim() == DocumentNo.Trim() && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                    if (ReconcileItem != null)
                                    {
                                        manualProcessEntity.ManualStatus = 420;
                                        manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                        manualProcessEntity.StatementType = "BS";
                                        manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                    }
                                    else
                                    {
                                        ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO.Trim() == DocumentNo.Trim() && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                        if (ReconcileItem != null)
                                        {
                                            manualProcessEntity.ManualStatus = 425;
                                            manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                            manualProcessEntity.StatementType = "BS";
                                            manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                        }
                                        else
                                        {

                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATEMENTTYPE == "BS" && x.DR_CR_TYPE == 2 && x.STATUS == 100).ToList();


                                            if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                            {
                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                if (amount == (POIAmount * -1))
                                                {

                                                    foreach (var RecItem in ReconcileItemList)
                                                    {
                                                        RecItem.STATUS = 380;
                                                        manualProcessEntity.ManualStatus = 380;
                                                        manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                        manualProcessEntity.StatementType = "TB";

                                                        if (RecItem.STATEMENTTYPE == "BS")
                                                        {
                                                            var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                            if (BsItem != null)
                                                            {
                                                                BsItem.STATUS = 380;
                                                                //BsItem.MODIFIEDBY = currentUser;
                                                                //BsItem.MODIFIEDLOCATION = currentLocation;
                                                                //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                BsItem.EFMATCHDETID = CsahBookId;
                                                            }
                                                        }
                                                        else if (RecItem.STATEMENTTYPE == "CC")
                                                        {
                                                            var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                            if (CCItem != null)
                                                            {
                                                                CCItem.STATUS = 380;
                                                                //CCItem.MODIFIEDBY = currentUser;
                                                                //CCItem.MODIFIEDLOCATION = currentLocation;
                                                                //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                CCItem.EFMATCHDETID = CsahBookId;
                                                            }
                                                        }
                                                    }

                                                }
                                                else
                                                {
                                                    if (status == 290)
                                                    {
                                                        manualProcessEntity.ManualStatus = 290;
                                                        manualProcessEntity.SataementId = 0;
                                                    }
                                                    else
                                                    {
                                                        manualProcessEntity.ManualStatus = 0;
                                                        manualProcessEntity.SataementId = 0;

                                                    }

                                                }

                                            }
                                            else
                                            {
                                                if (status == 290)
                                                {
                                                    manualProcessEntity.ManualStatus = 290;
                                                    manualProcessEntity.SataementId = 0;
                                                }
                                                else
                                                {
                                                    manualProcessEntity.ManualStatus = 0;
                                                    manualProcessEntity.SataementId = 0;
                                                }
                                            }
                                        }

                                    }

                                }
                            }
                        }
                        else if (DocumentType.Trim() == "Credit Card")
                        {
                            var reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && x.AUTHCODE.Trim() == VoucherNo && x.BANKMASTERID == NewbankId && x.SITEID == siteId && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                            if (reconcileCCItem != null)
                            {
                                manualProcessEntity.ManualStatus = 220;
                                manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                manualProcessEntity.StatementType = "CC";
                            }
                            else
                            {
                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && x.BANKMASTERID == NewbankId && x.SITEID == siteId && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                if (reconcileCCItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 225;
                                    manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                    manualProcessEntity.StatementType = "CC";
                                }
                                else
                                {
                                    reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && x.BANKMASTERID == NewbankId && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                    if (reconcileCCItem != null)
                                    {
                                        manualProcessEntity.ManualStatus = 230;
                                        manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                        manualProcessEntity.StatementType = "CC";
                                    }
                                    else
                                    {
                                        reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.AUTHCODE.Trim() == VoucherNo && x.SITEID == siteId && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                        if (reconcileCCItem != null)
                                        {
                                            manualProcessEntity.ManualStatus = 235;
                                            manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                            manualProcessEntity.StatementType = "CC";
                                            manualProcessEntity.changeBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                        }
                                        else
                                        {
                                            reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.SITEID == siteId && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                            if (reconcileCCItem != null)
                                            {
                                                manualProcessEntity.ManualStatus = 240;
                                                manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                                manualProcessEntity.StatementType = "CC";
                                                manualProcessEntity.changeBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                // CALL BANK CAHNGE
                                            }
                                            else
                                            {
                                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                                if (reconcileCCItem != null)
                                                {
                                                    manualProcessEntity.ManualStatus = 245;
                                                    manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                                    manualProcessEntity.StatementType = "CC";
                                                    manualProcessEntity.changeBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                    // CALL BANK CAHNGE
                                                }
                                                else
                                                {
                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATEMENTTYPE == "CC" && x.DR_CR_TYPE == 2 && x.STATUS == 100).ToList();


                                                    if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                                    {
                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                        if (amount == POIAmount)
                                                        {

                                                            foreach (var RecItem in ReconcileItemList)
                                                            {
                                                                RecItem.STATUS = 390;
                                                                manualProcessEntity.ManualStatus = 390;
                                                                manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                manualProcessEntity.StatementType = "TB";

                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                {
                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                    if (BsItem != null)
                                                                    {
                                                                        BsItem.STATUS = 390;
                                                                        //BsItem.MODIFIEDBY = currentUser;
                                                                        //BsItem.MODIFIEDLOCATION = currentLocation;
                                                                        //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        BsItem.EFMATCHDETID = CsahBookId;
                                                                    }
                                                                }
                                                                else if (RecItem.STATEMENTTYPE == "CC")
                                                                {
                                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                    if (CCItem != null)
                                                                    {
                                                                        CCItem.STATUS = 390;
                                                                        //CCItem.MODIFIEDBY = currentUser;
                                                                        //CCItem.MODIFIEDLOCATION = currentLocation;
                                                                        //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        CCItem.EFMATCHDETID = CsahBookId;
                                                                    }
                                                                }
                                                            }

                                                        }
                                                        else
                                                        {
                                                            if (status == 290)
                                                            {
                                                                manualProcessEntity.ManualStatus = 290;
                                                                manualProcessEntity.SataementId = 0;
                                                            }
                                                            else
                                                            {
                                                                manualProcessEntity.ManualStatus = 0;
                                                                manualProcessEntity.SataementId = 0;

                                                            }

                                                        }

                                                    }
                                                    else
                                                    {
                                                        if (status == 290)
                                                        {
                                                            manualProcessEntity.ManualStatus = 290;
                                                            manualProcessEntity.SataementId = 0;
                                                        }
                                                        else
                                                        {
                                                            manualProcessEntity.ManualStatus = 0;
                                                            manualProcessEntity.SataementId = 0;
                                                        }
                                                    }
                                                }

                                            }

                                        }
                                    }
                                }
                            }
                        }
                        else if (DocumentType.Trim() == "Cheque")
                        {
                            var SiteID = siteId.ToString();
                            var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.DOCUMENTNO.Trim() == DocumentNo && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 25 || x.STATUS == 305 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 605 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                            if (ReconcileItem != null)
                            {
                                manualProcessEntity.ManualStatus = 270;
                                manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                manualProcessEntity.StatementType = "BS";
                            }
                            else
                            {
                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO.Trim() == DocumentNo && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 25 || x.STATUS == 305 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 605 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                if (ReconcileItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 275;
                                    manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                    manualProcessEntity.StatementType = "BS";
                                    manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                }
                                else
                                {
                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATEMENTTYPE == "BS" && x.DR_CR_TYPE == 2 && x.STATUS == 100).ToList();


                                    if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                    {
                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                        if (amount == (POIAmount * -1))
                                        {

                                            foreach (var RecItem in ReconcileItemList)
                                            {
                                                RecItem.STATUS = 280;
                                                manualProcessEntity.ManualStatus = 280;
                                                manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                manualProcessEntity.StatementType = "TB";

                                                if (RecItem.STATEMENTTYPE == "BS")
                                                {
                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (BsItem != null)
                                                    {
                                                        BsItem.STATUS = 280;
                                                        //BsItem.MODIFIEDBY = currentUser;
                                                        //BsItem.MODIFIEDLOCATION = currentLocation;
                                                        //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                        BsItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                                else if (RecItem.STATEMENTTYPE == "CC")
                                                {
                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (CCItem != null)
                                                    {
                                                        CCItem.STATUS = 280;
                                                        //CCItem.MODIFIEDBY = currentUser;
                                                        //CCItem.MODIFIEDLOCATION = currentLocation;
                                                        //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                        CCItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                            }

                                        }
                                        else
                                        {
                                            if (status == 290)
                                            {
                                                manualProcessEntity.ManualStatus = 290;
                                                manualProcessEntity.SataementId = 0;
                                            }
                                            else
                                            {
                                                manualProcessEntity.ManualStatus = 0;
                                                manualProcessEntity.SataementId = 0;

                                            }

                                        }

                                    }
                                    else
                                    {
                                        if (status == 290)
                                        {
                                            manualProcessEntity.ManualStatus = 290;
                                            manualProcessEntity.SataementId = 0;
                                        }
                                        else
                                        {
                                            manualProcessEntity.ManualStatus = 0;
                                            manualProcessEntity.SataementId = 0;
                                        }
                                    }
                                }
                            }
                        }
                        else if (DocumentType.Trim() == "Western Union")
                        {
                            var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.DOCUMENTNO.Trim() == DocumentNo && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 45 || x.STATUS == 310 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 605 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                            if (ReconcileItem != null)
                            {
                                manualProcessEntity.ManualStatus = 260;
                                manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                manualProcessEntity.StatementType = "BS";
                            }
                            else
                            {
                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO.Trim() == DocumentNo && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 45 || x.STATUS == 310 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 605 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                if (ReconcileItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 265;
                                    manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                    manualProcessEntity.StatementType = "BS";
                                    manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                }
                                else
                                {
                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATUS == 100 && x.STATEMENTTYPE == "BS" && x.DR_CR_TYPE == 2).ToList();
                                    if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                    {
                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                        if (amount == (POIAmount * -1))
                                        {

                                            foreach (var RecItem in ReconcileItemList)
                                            {
                                                RecItem.STATUS = 385;
                                                manualProcessEntity.ManualStatus = 385;
                                                manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                manualProcessEntity.StatementType = "TB";

                                                if (RecItem.STATEMENTTYPE == "BS")
                                                {
                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (BsItem != null)
                                                    {
                                                        BsItem.STATUS = 385;
                                                        //BsItem.MODIFIEDBY = currentUser;
                                                        //BsItem.MODIFIEDLOCATION = currentLocation;
                                                        //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                        BsItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                                else if (RecItem.STATEMENTTYPE == "CC")
                                                {
                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (CCItem != null)
                                                    {
                                                        CCItem.STATUS = 385;
                                                        //CCItem.MODIFIEDBY = currentUser;
                                                        //CCItem.MODIFIEDLOCATION = currentLocation;
                                                        //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                        CCItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                            }

                                        }
                                        else
                                        {
                                            if (status == 290)
                                            {
                                                manualProcessEntity.ManualStatus = 290;
                                                manualProcessEntity.SataementId = 0;
                                            }
                                            else
                                            {
                                                manualProcessEntity.ManualStatus = 0;
                                                manualProcessEntity.SataementId = 0;

                                            }

                                        }

                                    }
                                    else
                                    {
                                        if (status == 290)
                                        {
                                            manualProcessEntity.ManualStatus = 290;
                                            manualProcessEntity.SataementId = 0;
                                        }
                                        else
                                        {
                                            manualProcessEntity.ManualStatus = 0;
                                            manualProcessEntity.SataementId = 0;
                                        }
                                    }
                                }

                            }
                        }
                    }
                }
                else if (employeeType == "Finance")
                {
                    if (!string.IsNullOrEmpty(DocumentType) && accountType == "Credit")
                    {
                        if (DocumentType.Trim() == "Bank Slip")
                        {
                            var SiteId = siteId.ToString();
                            var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.SITE_ID == SiteId && x.DOCUMENTNO.Trim() == DocumentNo.Trim() && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                            if (ReconcileItem != null)
                            {
                                manualProcessEntity.ManualStatus = 640;
                                manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                manualProcessEntity.StatementType = "BS";
                            }
                            else
                            {
                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.DOCUMENTNO.Trim() == DocumentNo.Trim() && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                if (ReconcileItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 645;
                                    manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                    manualProcessEntity.StatementType = "BS";
                                }
                                else
                                {
                                    ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.SITE_ID == SiteId && x.DOCUMENTNO.Trim() == DocumentNo.Trim() && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                    if (ReconcileItem != null)
                                    {
                                        manualProcessEntity.ManualStatus = 650;
                                        manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                        manualProcessEntity.StatementType = "BS";
                                        manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                    }
                                    else
                                    {
                                        ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO.Trim() == DocumentNo.Trim() && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                        if (ReconcileItem != null)
                                        {
                                            manualProcessEntity.ManualStatus = 655;
                                            manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                            manualProcessEntity.StatementType = "BS";
                                            manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                        }
                                        else
                                        {

                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATUS == 100 && x.STATEMENTTYPE == "BS" && x.DR_CR_TYPE == 1).ToList();


                                            if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                            {
                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                if (amount == POIAmount)
                                                {

                                                    foreach (var RecItem in ReconcileItemList)
                                                    {
                                                        RecItem.STATUS = 710;
                                                        manualProcessEntity.ManualStatus = 710;
                                                        manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                        manualProcessEntity.StatementType = "TB";

                                                        if (RecItem.STATEMENTTYPE == "BS")
                                                        {
                                                            var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                            if (BsItem != null)
                                                            {
                                                                BsItem.STATUS = 710;
                                                                //BsItem.MODIFIEDBY = currentUser;
                                                                //BsItem.MODIFIEDLOCATION = currentLocation;
                                                                //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                BsItem.EFMATCHDETID = CsahBookId;
                                                            }
                                                        }
                                                        else if (RecItem.STATEMENTTYPE == "CC")
                                                        {
                                                            var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                            if (CCItem != null)
                                                            {
                                                                CCItem.STATUS = 710;
                                                                //CCItem.MODIFIEDBY = currentUser;
                                                                //CCItem.MODIFIEDLOCATION = currentLocation;
                                                                //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                CCItem.EFMATCHDETID = CsahBookId;
                                                            }
                                                        }
                                                    }

                                                }
                                                else
                                                {
                                                    //if (status == 290)
                                                    //{
                                                    //    manualProcessEntity.ManualStatus = 290;
                                                    //    manualProcessEntity.SataementId = 0;
                                                    //}
                                                    //else
                                                    //{
                                                    //    manualProcessEntity.ManualStatus = 0;
                                                    //    manualProcessEntity.SataementId = 0;

                                                    //}

                                                    manualProcessEntity.ManualStatus = 790;
                                                    manualProcessEntity.SataementId = 0;


                                                }

                                            }
                                            else
                                            {
                                                //if (status == 290)
                                                //{
                                                //    manualProcessEntity.ManualStatus = 290;
                                                //    manualProcessEntity.SataementId = 0;
                                                //}
                                                //else
                                                //{
                                                //    manualProcessEntity.ManualStatus = 0;
                                                //    manualProcessEntity.SataementId = 0;
                                                //}

                                                manualProcessEntity.ManualStatus = 790;
                                                manualProcessEntity.SataementId = 0;
                                            }
                                        }

                                    }

                                }

                            }
                        }
                        else if (DocumentType.Trim() == "Credit Card")
                        {
                            var reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.NETAMOUNT == amount && x.AUTHCODE.Trim() == VoucherNo && x.BANKMASTERID == NewbankId && x.SITEID == siteId && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                            if (reconcileCCItem != null)
                            {
                                manualProcessEntity.ManualStatus = 660;
                                manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                manualProcessEntity.StatementType = "CC";
                            }
                            else
                            {
                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && x.BANKMASTERID == NewbankId && x.SITEID == siteId && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                if (reconcileCCItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 665;
                                    manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                    manualProcessEntity.StatementType = "CC";
                                }
                                else
                                {
                                    reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && x.BANKMASTERID == NewbankId && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                    if (reconcileCCItem != null)
                                    {
                                        manualProcessEntity.ManualStatus = 670;
                                        manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                        manualProcessEntity.StatementType = "CC";
                                    }
                                    else
                                    {
                                        reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.AUTHCODE.Trim() == "" && x.SITEID == siteId && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                        if (reconcileCCItem != null)
                                        {

                                            manualProcessEntity.ManualStatus = 675;
                                            manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                            manualProcessEntity.StatementType = "CC";
                                            manualProcessEntity.changeBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                            // CALL BANK CAHNGE
                                        }
                                        else
                                        {
                                            reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.SITEID == siteId && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                            if (reconcileCCItem != null)
                                            {
                                                manualProcessEntity.ManualStatus = 680;
                                                manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                                manualProcessEntity.StatementType = "CC";
                                                manualProcessEntity.changeBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                // CALL BANK CAHNGE
                                            }
                                            else
                                            {
                                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                                if (reconcileCCItem != null)
                                                {
                                                    manualProcessEntity.ManualStatus = 685;
                                                    manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                                    manualProcessEntity.StatementType = "CC";
                                                    manualProcessEntity.changeBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                    // CALL BANK CAHNGE
                                                }
                                                else
                                                {
                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATUS == 100 && x.STATEMENTTYPE == "CC" && x.DR_CR_TYPE == 1).ToList();


                                                    if (ReconcileItemList != null && NewbankId == OldbankId && IsAmtChange == false)
                                                    {
                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                        if (amount == POIAmount)
                                                        {

                                                            foreach (var RecItem in ReconcileItemList)
                                                            {
                                                                RecItem.STATUS = 715;
                                                                manualProcessEntity.ManualStatus = 715;
                                                                manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                manualProcessEntity.StatementType = "TB";

                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                {
                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                    if (BsItem != null)
                                                                    {
                                                                        BsItem.STATUS = 715;
                                                                        //BsItem.MODIFIEDBY = currentUser;
                                                                        //BsItem.MODIFIEDLOCATION = currentLocation;
                                                                        //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        BsItem.EFMATCHDETID = CsahBookId;
                                                                    }
                                                                }
                                                                else if (RecItem.STATEMENTTYPE == "CC")
                                                                {
                                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                    if (CCItem != null)
                                                                    {
                                                                        CCItem.STATUS = 715;
                                                                        //CCItem.MODIFIEDBY = currentUser;
                                                                        //CCItem.MODIFIEDLOCATION = currentLocation;
                                                                        //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        CCItem.EFMATCHDETID = CsahBookId;
                                                                    }
                                                                }
                                                            }

                                                        }
                                                        else
                                                        {
                                                            //if (status == 290)
                                                            //{
                                                            //    manualProcessEntity.ManualStatus = 290;
                                                            //    manualProcessEntity.SataementId = 0;
                                                            //}
                                                            //else
                                                            //{
                                                            //    manualProcessEntity.ManualStatus = 0;
                                                            //    manualProcessEntity.SataementId = 0;

                                                            //}
                                                            manualProcessEntity.ManualStatus = 790;
                                                            manualProcessEntity.SataementId = 0;
                                                        }

                                                    }
                                                    else
                                                    {
                                                        //if (status == 290)
                                                        //{
                                                        //    manualProcessEntity.ManualStatus = 290;
                                                        //    manualProcessEntity.SataementId = 0;
                                                        //}
                                                        //else
                                                        //{
                                                        //    manualProcessEntity.ManualStatus = 0;
                                                        //    manualProcessEntity.SataementId = 0;
                                                        //}
                                                        manualProcessEntity.ManualStatus = 790;
                                                        manualProcessEntity.SataementId = 0;
                                                    }
                                                }

                                            }

                                        }

                                    }
                                }
                            }

                        }
                        else if (DocumentType.Trim() == "Cheque")
                        {
                            var SiteID = siteId.ToString();
                            var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.DOCUMENTNO.Trim() == DocumentNo && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 25 || x.STATUS == 305 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 605 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                            if (ReconcileItem != null)
                            {
                                manualProcessEntity.ManualStatus = 690;
                                manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                manualProcessEntity.StatementType = "BS";
                            }
                            else
                            {
                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO.Trim() == DocumentNo && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 25 || x.STATUS == 305 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 605 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                if (ReconcileItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 695;
                                    manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                    manualProcessEntity.StatementType = "BS";
                                    manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                }
                                else
                                {
                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATUS == 100 && x.STATEMENTTYPE == "BS" && x.DR_CR_TYPE == 1).ToList();


                                    if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                    {
                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                        if (amount == POIAmount)
                                        {

                                            foreach (var RecItem in ReconcileItemList)
                                            {
                                                RecItem.STATUS = 720;
                                                manualProcessEntity.ManualStatus = 720;
                                                manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                manualProcessEntity.StatementType = "TB";
                                                if (RecItem.STATEMENTTYPE == "BS")
                                                {
                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (BsItem != null)
                                                    {
                                                        BsItem.STATUS = 720;
                                                        //BsItem.MODIFIEDBY = currentUser;
                                                        //BsItem.MODIFIEDLOCATION = currentLocation;
                                                        //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                        BsItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                                else if (RecItem.STATEMENTTYPE == "CC")
                                                {
                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (CCItem != null)
                                                    {
                                                        CCItem.STATUS = 720;
                                                        //CCItem.MODIFIEDBY = currentUser;
                                                        //CCItem.MODIFIEDLOCATION = currentLocation;
                                                        //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                        CCItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                            }

                                        }
                                        else
                                        {
                                            //if (status == 290)
                                            //{
                                            //    manualProcessEntity.ManualStatus = 290;
                                            //    manualProcessEntity.SataementId = 0;
                                            //}
                                            //else
                                            //{
                                            //    manualProcessEntity.ManualStatus = 0;
                                            //    manualProcessEntity.SataementId = 0;

                                            //}

                                            manualProcessEntity.ManualStatus = 790;
                                            manualProcessEntity.SataementId = 0;
                                        }

                                    }
                                    else
                                    {
                                        //if (status == 290)
                                        //{
                                        //    manualProcessEntity.ManualStatus = 290;
                                        //    manualProcessEntity.SataementId = 0;
                                        //}
                                        //else
                                        //{
                                        //    manualProcessEntity.ManualStatus = 0;
                                        //    manualProcessEntity.SataementId = 0;
                                        //}

                                        manualProcessEntity.ManualStatus = 790;
                                        manualProcessEntity.SataementId = 0;
                                    }
                                }
                            }
                        }

                        else if (DocumentType.Trim() == "Western Union")
                        {

                            var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.DOCUMENTNO.Trim() == DocumentNo && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 45 || x.STATUS == 310 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                            if (ReconcileItem != null)
                            {

                                manualProcessEntity.ManualStatus = 700;
                                manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                manualProcessEntity.StatementType = "BS";
                            }
                            else
                            {
                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO.Trim() == DocumentNo && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 45 || x.STATUS == 310 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                if (ReconcileItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 705;
                                    manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                    manualProcessEntity.StatementType = "BS";
                                    manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                }
                                else
                                {
                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATUS == 100 && x.STATEMENTTYPE == "BS" && x.DR_CR_TYPE == 1).ToList();


                                    if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                    {
                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                        if (amount == POIAmount)
                                        {

                                            foreach (var RecItem in ReconcileItemList)
                                            {
                                                RecItem.STATUS = 725;
                                                manualProcessEntity.ManualStatus = 725;
                                                manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                manualProcessEntity.StatementType = "TB";

                                                if (RecItem.STATEMENTTYPE == "BS")
                                                {
                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (BsItem != null)
                                                    {
                                                        BsItem.STATUS = 725;
                                                        //BsItem.MODIFIEDBY = currentUser;
                                                        //BsItem.MODIFIEDLOCATION = currentLocation;
                                                        //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                        BsItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                                else if (RecItem.STATEMENTTYPE == "CC")
                                                {
                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (CCItem != null)
                                                    {
                                                        CCItem.STATUS = 725;
                                                        //CCItem.MODIFIEDBY = currentUser;
                                                        //CCItem.MODIFIEDLOCATION = currentLocation;
                                                        //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                        CCItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                            }

                                        }
                                        else
                                        {
                                            //if (status == 290)
                                            //{
                                            //    manualProcessEntity.ManualStatus = 290;
                                            //    manualProcessEntity.SataementId = 0;
                                            //}
                                            //else
                                            //{
                                            //    manualProcessEntity.ManualStatus = 0;
                                            //    manualProcessEntity.SataementId = 0;

                                            //}

                                            manualProcessEntity.ManualStatus = 790;
                                            manualProcessEntity.SataementId = 0;
                                        }

                                    }
                                    else
                                    {
                                        //if (status == 290)
                                        //{
                                        //    manualProcessEntity.ManualStatus = 290;
                                        //    manualProcessEntity.SataementId = 0;
                                        //}
                                        //else
                                        //{
                                        //    manualProcessEntity.ManualStatus = 0;
                                        //    manualProcessEntity.SataementId = 0;
                                        //}

                                        manualProcessEntity.ManualStatus = 790;
                                        manualProcessEntity.SataementId = 0;
                                    }
                                }


                            }


                        }
                    }
                    else if (!string.IsNullOrEmpty(DocumentType) && accountType == "Debit")
                    {
                        if (DocumentType.Trim() == "Bank Slip")
                        {
                            var SiteID = siteId.ToString();
                            var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.SITE_ID.Trim() == SiteID && x.DOCUMENTNO.Trim() == DocumentNo && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                            if (ReconcileItem != null)
                            {
                                manualProcessEntity.ManualStatus = 640;
                                manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                manualProcessEntity.StatementType = "BS";
                            }
                            else
                            {
                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.DOCUMENTNO.Trim() == DocumentNo && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                if (ReconcileItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 645;
                                    manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                    manualProcessEntity.StatementType = "BS";
                                }
                                else
                                {
                                    ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.SITE_ID == SiteID && x.DOCUMENTNO.Trim() == DocumentNo.Trim() && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                    if (ReconcileItem != null)
                                    {
                                        manualProcessEntity.ManualStatus = 650;
                                        manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                        manualProcessEntity.StatementType = "BS";
                                        manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                    }
                                    else
                                    {
                                        ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO.Trim() == DocumentNo.Trim() && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 135 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                        if (ReconcileItem != null)
                                        {
                                            manualProcessEntity.ManualStatus = 655;
                                            manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                            manualProcessEntity.StatementType = "BS";
                                            manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                        }
                                        else
                                        {

                                            var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATUS == 100 && x.STATEMENTTYPE == "BS" && x.DR_CR_TYPE == 2).ToList();


                                            if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                            {
                                                var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                if (amount == (POIAmount * -1))
                                                {

                                                    foreach (var RecItem in ReconcileItemList)
                                                    {
                                                        RecItem.STATUS = 710;
                                                        manualProcessEntity.ManualStatus = 710;
                                                        manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                        manualProcessEntity.StatementType = "TB";

                                                        if (RecItem.STATEMENTTYPE == "BS")
                                                        {
                                                            var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                            if (BsItem != null)
                                                            {
                                                                BsItem.STATUS = 710;
                                                                //BsItem.MODIFIEDBY = currentUser;
                                                                //BsItem.MODIFIEDLOCATION = currentLocation;
                                                                //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                BsItem.EFMATCHDETID = CsahBookId;
                                                            }
                                                        }
                                                        else if (RecItem.STATEMENTTYPE == "CC")
                                                        {
                                                            var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                            if (CCItem != null)
                                                            {
                                                                CCItem.STATUS = 710;
                                                                //CCItem.MODIFIEDBY = currentUser;
                                                                //CCItem.MODIFIEDLOCATION = currentLocation;
                                                                //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                CCItem.EFMATCHDETID = CsahBookId;
                                                            }
                                                        }
                                                    }

                                                }
                                                else
                                                {
                                                    //if (status == 290 || status == 790)
                                                    //{
                                                    //    manualProcessEntity.ManualStatus = 790;
                                                    //    manualProcessEntity.SataementId = 0;
                                                    //}
                                                    //else
                                                    //{
                                                    //    manualProcessEntity.ManualStatus = 0;
                                                    //    manualProcessEntity.SataementId = 0;

                                                    //}
                                                    manualProcessEntity.ManualStatus = 790;
                                                    manualProcessEntity.SataementId = 0;
                                                }

                                            }
                                            else
                                            {
                                                //if (status == 290 || status == 790)
                                                //{
                                                //    manualProcessEntity.ManualStatus = 790;
                                                //    manualProcessEntity.SataementId = 0;
                                                //}
                                                //else
                                                //{
                                                //    manualProcessEntity.ManualStatus = 0;
                                                //    manualProcessEntity.SataementId = 0;
                                                //}

                                                manualProcessEntity.ManualStatus = 790;
                                                manualProcessEntity.SataementId = 0;
                                            }
                                        }

                                    }

                                }
                            }
                        }
                        else if (DocumentType.Trim() == "Credit Card")
                        {
                            var reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && x.AUTHCODE.Trim() == VoucherNo && x.BANKMASTERID == NewbankId && x.SITEID == siteId && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                            if (reconcileCCItem != null)
                            {
                                manualProcessEntity.ManualStatus = 660;
                                manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                manualProcessEntity.StatementType = "CC";
                            }
                            else
                            {
                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && x.BANKMASTERID == NewbankId && x.SITEID == siteId && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                if (reconcileCCItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 665;
                                    manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                    manualProcessEntity.StatementType = "CC";
                                }
                                else
                                {
                                    reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && x.BANKMASTERID == NewbankId && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                    if (reconcileCCItem != null)
                                    {
                                        manualProcessEntity.ManualStatus = 670;
                                        manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                        manualProcessEntity.StatementType = "CC";
                                    }
                                    else
                                    {
                                        reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.AUTHCODE.Trim() == VoucherNo && x.SITEID == siteId && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                        if (reconcileCCItem != null)
                                        {
                                            manualProcessEntity.ManualStatus = 675;
                                            manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                            manualProcessEntity.StatementType = "CC";
                                            manualProcessEntity.changeBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                        }
                                        else
                                        {
                                            reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.SITEID == siteId && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                            if (reconcileCCItem != null)
                                            {
                                                manualProcessEntity.ManualStatus = 680;
                                                manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                                manualProcessEntity.StatementType = "CC";
                                                manualProcessEntity.changeBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                // CALL BANK CAHNGE
                                            }
                                            else
                                            {
                                                reconcileCCItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CARDSUFFIX.Trim() == DocumentNo && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525));
                                                if (reconcileCCItem != null)
                                                {
                                                    manualProcessEntity.ManualStatus = 685;
                                                    manualProcessEntity.SataementId = Convert.ToInt32(reconcileCCItem.ID);
                                                    manualProcessEntity.StatementType = "CC";
                                                    manualProcessEntity.changeBankId = Convert.ToInt32(reconcileCCItem.BANKMASTERID);
                                                    // CALL BANK CAHNGE
                                                }
                                                else
                                                {
                                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATUS == 100 && x.STATEMENTTYPE == "CC" && x.DR_CR_TYPE == 2).ToList();


                                                    if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                                    {
                                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                                        if (amount == POIAmount)
                                                        {

                                                            foreach (var RecItem in ReconcileItemList)
                                                            {
                                                                RecItem.STATUS = 715;
                                                                manualProcessEntity.ManualStatus = 715;
                                                                manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                                manualProcessEntity.StatementType = "TB";

                                                                if (RecItem.STATEMENTTYPE == "BS")
                                                                {
                                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                    if (BsItem != null)
                                                                    {
                                                                        BsItem.STATUS = 715;
                                                                        //BsItem.MODIFIEDBY = currentUser;
                                                                        //BsItem.MODIFIEDLOCATION = currentLocation;
                                                                        //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        BsItem.EFMATCHDETID = CsahBookId;
                                                                    }
                                                                }
                                                                else if (RecItem.STATEMENTTYPE == "CC")
                                                                {
                                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                                    if (CCItem != null)
                                                                    {
                                                                        CCItem.STATUS = 715;
                                                                        //CCItem.MODIFIEDBY = currentUser;
                                                                        //CCItem.MODIFIEDLOCATION = currentLocation;
                                                                        //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                                        CCItem.EFMATCHDETID = CsahBookId;
                                                                    }
                                                                }
                                                            }

                                                        }
                                                        else
                                                        {
                                                            //if (status == 290)
                                                            //{
                                                            //    manualProcessEntity.ManualStatus = 290;
                                                            //    manualProcessEntity.SataementId = 0;
                                                            //}
                                                            //else
                                                            //{
                                                            //    manualProcessEntity.ManualStatus = 0;
                                                            //    manualProcessEntity.SataementId = 0;

                                                            //}

                                                            manualProcessEntity.ManualStatus = 790;
                                                            manualProcessEntity.SataementId = 0;

                                                        }

                                                    }
                                                    else
                                                    {
                                                        //if (status == 290)
                                                        //{
                                                        //    manualProcessEntity.ManualStatus = 290;
                                                        //    manualProcessEntity.SataementId = 0;
                                                        //}
                                                        //else
                                                        //{
                                                        //    manualProcessEntity.ManualStatus = 0;
                                                        //    manualProcessEntity.SataementId = 0;
                                                        //}

                                                        manualProcessEntity.ManualStatus = 790;
                                                        manualProcessEntity.SataementId = 0;
                                                    }
                                                }

                                            }

                                        }
                                    }
                                }
                            }
                        }
                        else if (DocumentType.Trim() == "Cheque")
                        {
                            var SiteID = siteId.ToString();
                            var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.DOCUMENTNO.Trim() == DocumentNo && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 25 || x.STATUS == 305 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 605 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                            if (ReconcileItem != null)
                            {
                                manualProcessEntity.ManualStatus = 690;
                                manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                manualProcessEntity.StatementType = "BS";
                            }
                            else
                            {
                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO.Trim() == DocumentNo && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 25 || x.STATUS == 305 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 605 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                                if (ReconcileItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 695;
                                    manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                    manualProcessEntity.StatementType = "BS";
                                    manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                }
                                else
                                {
                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATUS == 100 && x.STATEMENTTYPE == "BS" && x.DR_CR_TYPE == 2).ToList();


                                    if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                    {
                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                        if (amount == (POIAmount * -1))
                                        {

                                            foreach (var RecItem in ReconcileItemList)
                                            {
                                                RecItem.STATUS = 720;
                                                manualProcessEntity.ManualStatus = 720;
                                                manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                manualProcessEntity.StatementType = "TB";

                                                if (RecItem.STATEMENTTYPE == "BS")
                                                {
                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (BsItem != null)
                                                    {
                                                        BsItem.STATUS = 720;
                                                        //BsItem.MODIFIEDBY = currentUser;
                                                        //BsItem.MODIFIEDLOCATION = currentLocation;
                                                        //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                        BsItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                                else if (RecItem.STATEMENTTYPE == "CC")
                                                {
                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (CCItem != null)
                                                    {
                                                        CCItem.STATUS = 720;
                                                        //CCItem.MODIFIEDBY = currentUser;
                                                        //CCItem.MODIFIEDLOCATION = currentLocation;
                                                        //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                        CCItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                            }

                                        }
                                        else
                                        {
                                            //if (status == 290)
                                            //{
                                            //    manualProcessEntity.ManualStatus = 790;
                                            //    manualProcessEntity.SataementId = 0;
                                            //}
                                            //else
                                            //{
                                            //    manualProcessEntity.ManualStatus = 0;
                                            //    manualProcessEntity.SataementId = 0;

                                            //}

                                            manualProcessEntity.ManualStatus = 790;
                                            manualProcessEntity.SataementId = 0;
                                        }

                                    }
                                    else
                                    {
                                        //if (status == 290)
                                        //{
                                        //    manualProcessEntity.ManualStatus = 790;
                                        //    manualProcessEntity.SataementId = 0;
                                        //}
                                        //else
                                        //{
                                        //    manualProcessEntity.ManualStatus = 0;
                                        //    manualProcessEntity.SataementId = 0;
                                        //}

                                        manualProcessEntity.ManualStatus = 790;
                                        manualProcessEntity.SataementId = 0;
                                    }
                                }
                            }
                        }
                        else if (DocumentType.Trim() == "Western Union")
                        {
                            var ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == NewbankId && x.DOCUMENTNO.Trim() == DocumentNo && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 45 || x.STATUS == 310 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                            if (ReconcileItem != null)
                            {
                                manualProcessEntity.ManualStatus = 700;
                                manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                manualProcessEntity.StatementType = "BS";
                            }
                            else
                            {
                                ReconcileItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.DOCUMENTNO.Trim() == DocumentNo && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 45 || x.STATUS == 310 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                if (ReconcileItem != null)
                                {
                                    manualProcessEntity.ManualStatus = 705;
                                    manualProcessEntity.SataementId = Convert.ToInt32(ReconcileItem.ID);
                                    manualProcessEntity.StatementType = "BS";
                                    manualProcessEntity.changeBankId = Convert.ToInt32(ReconcileItem.BANKMASTERID);
                                }
                                else
                                {
                                    var ReconcileItemList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.POINO.Trim() == DocumentNo.Trim() && x.BANKID == NewbankId && x.STATUS == 100 && x.STATEMENTTYPE == "BS" && x.DR_CR_TYPE == 2).ToList();
                                    if (ReconcileItemList != null && OldbankId == NewbankId && IsAmtChange == false)
                                    {
                                        var POIAmount = ReconcileItemList.Sum(x => x.AMOUNT);

                                        if (amount == (POIAmount * -1))
                                        {

                                            foreach (var RecItem in ReconcileItemList)
                                            {
                                                RecItem.STATUS = 725;
                                                manualProcessEntity.ManualStatus = 725;
                                                manualProcessEntity.SataementId = Convert.ToInt32(RecItem.STATEMENTID);
                                                manualProcessEntity.StatementType = "TB";

                                                if (RecItem.STATEMENTTYPE == "BS")
                                                {
                                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (BsItem != null)
                                                    {
                                                        BsItem.STATUS = 725;
                                                        //BsItem.MODIFIEDBY = currentUser;
                                                        //BsItem.MODIFIEDLOCATION = currentLocation;
                                                        //BsItem.MODIFIEDDATETIME = DateTime.Now;
                                                        BsItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                                else if (RecItem.STATEMENTTYPE == "CC")
                                                {
                                                    var CCItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(RecItem.STATEMENTID);
                                                    if (CCItem != null)
                                                    {
                                                        CCItem.STATUS = 725;
                                                        //CCItem.MODIFIEDBY = currentUser;
                                                        //CCItem.MODIFIEDLOCATION = currentLocation;
                                                        //CCItem.MODIFIEDDATETIME = DateTime.Now;
                                                        CCItem.EFMATCHDETID = CsahBookId;
                                                    }
                                                }
                                            }

                                        }
                                        else
                                        {
                                            //if (status == 290)
                                            //{
                                            //    manualProcessEntity.ManualStatus = 790;
                                            //    manualProcessEntity.SataementId = 0;
                                            //}
                                            //else
                                            //{
                                            //    manualProcessEntity.ManualStatus = 0;
                                            //    manualProcessEntity.SataementId = 0;

                                            //}

                                            manualProcessEntity.ManualStatus = 790;
                                            manualProcessEntity.SataementId = 0;
                                        }

                                    }
                                    else
                                    {
                                        //if (status == 290)
                                        //{
                                        //    manualProcessEntity.ManualStatus = 790;
                                        //    manualProcessEntity.SataementId = 0;
                                        //}
                                        //else
                                        //{
                                        //    manualProcessEntity.ManualStatus = 0;
                                        //    manualProcessEntity.SataementId = 0;
                                        //}

                                        manualProcessEntity.ManualStatus = 790;
                                        manualProcessEntity.SataementId = 0;
                                    }
                                }

                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

                return manualProcessEntity;
            }

            return manualProcessEntity;

        }
        public List<SuggestedTransEntity> GetSuggestedTransList(decimal amount, string documentNo, int index, int PaymentModeId)
        {

            var SuggestedTransEntityList = new List<SuggestedTransEntity>();
            //var bsUploadList = new List<TBL_BSUPLOADDETAIL>();
            var ccUploadList = new List<TBL_MSUPLOADDETAIL>();
            var DocumentType = sBRSEntities.TBL_PAYMENTMODE.Find(PaymentModeId).NAME;
            try
            {
                if (DocumentType.Trim() == "Bank Slip" || DocumentType.Trim() == "Cheque" || DocumentType.Trim() == "Western Union")
                {
                    if (amount > 0)
                    {
                        var bsUploadList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.CREDITAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 135 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 505 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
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
                                suggestedTransEntity.AuthCode = "";
                                suggestedTransEntity.rawIndex = index;
                                suggestedTransEntity.StatementiD = Convert.ToInt32(item.ID);
                                SuggestedTransEntityList.Add(suggestedTransEntity);
                            }
                        }
                    }
                    else
                    {
                        var bsUploadList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.DEBITAMOUNT * -1) == amount && (x.STATUS == 0 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 135 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 505 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                        if (bsUploadList.Count > 0)
                        {
                            foreach (var item in bsUploadList)
                            {
                                var suggestedTransEntity = new SuggestedTransEntity();
                                var debitAmount = Convert.ToDecimal(item.DEBITAMOUNT);
                                suggestedTransEntity.AMOUNT = debitAmount * -1;
                                suggestedTransEntity.DOCUMENTNO = item.DOCUMENTNO;
                                suggestedTransEntity.TransactionDate = Convert.ToDateTime(item.TRANSACTIONDATE);
                                suggestedTransEntity.SelectedBank = item.TBL_BANKMASTER;
                                suggestedTransEntity.BankName = item.TBL_BANKMASTER.NAME + "-" + item.TBL_BANKMASTER.GLCODE;
                                suggestedTransEntity.Branch = item.BRANCH;
                                suggestedTransEntity.AuthCode = "";
                                suggestedTransEntity.rawIndex = index;
                                suggestedTransEntity.StatementiD = Convert.ToInt32(item.ID);
                                SuggestedTransEntityList.Add(suggestedTransEntity);
                            }
                        }

                    }
                }
                else if (DocumentType.Trim() == "Credit Card")
                {
                    ccUploadList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.GROSSAMOUNT == amount && (x.STATUS == 0 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 505 || x.STATUS == 325 || x.STATUS == 525)).ToList();
                    if (ccUploadList.Count > 0)
                    {
                        foreach (var item in ccUploadList)
                        {
                            var suggestedTransEntity = new SuggestedTransEntity();
                            var debitAmount = Convert.ToDecimal(item.GROSSAMOUNT);
                            suggestedTransEntity.AMOUNT = debitAmount;
                            suggestedTransEntity.DOCUMENTNO = item.CARDSUFFIX;
                            suggestedTransEntity.TransactionDate = Convert.ToDateTime(item.TRANSACTIONDATE);
                            suggestedTransEntity.SelectedBank = item.TBL_BANKMASTER;
                            suggestedTransEntity.BankName = item.TBL_BANKMASTER.NAME + "-" + item.TBL_BANKMASTER.GLCODE;
                            suggestedTransEntity.Branch = item.BRANCH;
                            suggestedTransEntity.AuthCode = item.AUTHCODE;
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionMatchingCtrlLogic", "GetSuggestedTransList");
                return SuggestedTransEntityList;
            }
        }

        //public List<TransactionMatchingEntity> ReserveTransActions(int BankId, int SiteId, int ModeId, int RslPeriodId, string TransType, string FStartDate, string FEndDate,decimal fromAmount,decimal toAmount, string currentUser, string currentLocation, string employeeType)
        //{
        //    var RECONCILEGLDETAILList = new List<TBL_RECONCILEGLDETAIL>();
        //    var TransactionMatchingEntityList = new List<TransactionMatchingEntity>();
        //    var RslPeriod = new TBL_RSLPERIODMASTER();
        //    DateTime startDate;
        //    DateTime EndDate;
        //    try
        //    {
        //        using (var transaction = sBRSEntities.Database.BeginTransaction())
        //        {
        //            try
        //            {

        //                if (employeeType == "Tresury")
        //                {
        //                    RslPeriod = sBRSEntities.TBL_RSLPERIODMASTER.FirstOrDefault(x => x.ID == RslPeriodId);
        //                    if (RslPeriod != null)
        //                    {
        //                        startDate = Convert.ToDateTime(RslPeriod.STARTDATE);
        //                        EndDate = Convert.ToDateTime(RslPeriod.ENDDATE);
        //                        if (BankId == 0 && SiteId == 0 && TransType == "All")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.STATUS == 5 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 80 || x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 290 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510 || x.STATUS == 515 || x.STATUS == 505)).ToList();

        //                        }
        //                        else if (BankId == 0 && SiteId == 0 && TransType == "Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 20 || x.STATUS == 40 || x.STATUS == 55 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510)).ToList();
        //                        }
        //                        else if (BankId == 0 && SiteId == 0 && TransType == "Not Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 515)).ToList();
        //                        }
        //                        else if (BankId == 0 && SiteId != 0 && TransType == "All")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.SITEID == SiteId && (x.STATUS == 5 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 80 || x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 290 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510 || x.STATUS == 515 || x.STATUS == 505)).ToList();
        //                        }
        //                        else if (BankId == 0 && SiteId != 0 && TransType == "Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.SITEID == SiteId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && (x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 20 || x.STATUS == 40 || x.STATUS == 55 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510)).ToList();
        //                        }
        //                        else if (BankId == 0 && SiteId != 0 && TransType == "Not Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.SITEID == SiteId && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 515 || x.STATUS == 505)).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId == 0 && TransType == "All")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && (x.STATUS == 5 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 80 || x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 290 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510 || x.STATUS == 515 || x.STATUS == 505)).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId == 0 && TransType == "Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONBANKID == BankId && (x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 20 || x.STATUS == 40 || x.STATUS == 55 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510)).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId == 0 && TransType == "Not Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONBANKID == BankId && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 515 || x.STATUS == 505)).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId != 0 && TransType == "All")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.SITEID == SiteId && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && (x.STATUS == 5 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 80 || x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 290 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510 || x.STATUS == 515 || x.STATUS == 505)).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId != 0 && TransType == "Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONBANKID == BankId && x.SITEID == SiteId && (x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 20 || x.STATUS == 40 || x.STATUS == 55 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510)).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId != 0 && TransType == "Not Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONBANKID == BankId && x.SITEID == SiteId && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 515 || x.STATUS == 505)).ToList();
        //                        }
        //                    }
        //                }
        //                else if (employeeType == "Finance")
        //                {
        //                    DateTime FStartDt = Convert.ToDateTime(FStartDate);
        //                    DateTime FEndDt = Convert.ToDateTime(FEndDate);
        //                    if (toAmount > 0)
        //                    {



        //                        if (BankId == 0 && SiteId == 0 && TransType == "All")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT>= fromAmount && x.AMOUNT<= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                        else if (BankId == 0 && SiteId == 0 && TransType == "Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)))).ToList();
        //                        }
        //                        else if (BankId == 0 && SiteId == 0 && TransType == "Not Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();

        //                        }
        //                        else if (BankId == 0 && SiteId != 0 && TransType == "All")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                        else if (BankId == 0 && SiteId != 0 && TransType == "Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)))).ToList();
        //                        }
        //                        else if (BankId == 0 && SiteId != 0 && TransType == "Not Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId == 0 && TransType == "All")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId == 0 && TransType == "Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)))).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId == 0 && TransType == "Not Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId != 0 && TransType == "All")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && x.TRANSACTIONBANKID == BankId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId != 0 && TransType == "Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)))).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId != 0 && TransType == "Not Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && x.SITEID == SiteId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (BankId == 0 && SiteId == 0 && TransType == "All")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                        else if (BankId == 0 && SiteId == 0 && TransType == "Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)))).ToList();
        //                        }
        //                        else if (BankId == 0 && SiteId == 0 && TransType == "Not Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();

        //                        }
        //                        else if (BankId == 0 && SiteId != 0 && TransType == "All")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                        else if (BankId == 0 && SiteId != 0 && TransType == "Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)))).ToList();
        //                        }
        //                        else if (BankId == 0 && SiteId != 0 && TransType == "Not Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId == 0 && TransType == "All")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId == 0 && TransType == "Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)))).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId == 0 && TransType == "Not Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId != 0 && TransType == "All")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && x.TRANSACTIONBANKID == BankId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId != 0 && TransType == "Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725)))).ToList();
        //                        }
        //                        else if (BankId != 0 && SiteId != 0 && TransType == "Not Matched")
        //                        {
        //                            RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && x.SITEID == SiteId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
        //                        }
        //                    }
        //                }
        //                if (RECONCILEGLDETAILList.Count != 0)
        //                {
        //                    foreach (var item in RECONCILEGLDETAILList)
        //                    {

        //                        var transactionMatchingEntity = new TransactionMatchingEntity();
        //                        var reconcileHistoryEntity = new ReconcileHistoryEntity();
        //                        transactionMatchingEntity.TRANSACTIONDATE = item.TRANSACTIONDATE.Value.ToString("yyyy-MM-dd");
        //                        transactionMatchingEntity.SITENAME = item.TBL_SITEMASTER.SITECODE + "-" + item.TBL_SITEMASTER.NAME;
        //                        transactionMatchingEntity.SITEID = Convert.ToInt32(item.TBL_SITEMASTER.ID);
        //                        transactionMatchingEntity.ReconcileGLId = Convert.ToInt32(item.ID);
        //                        transactionMatchingEntity.VOUCHERNO = item.VOUCHERNO;
        //                        transactionMatchingEntity.CBREMARK = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID).REMARKS;
        //                        transactionMatchingEntity.CustomerNo = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID).CUSTOMER_ID;
        //                        transactionMatchingEntity.VoucherType = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID).VOUCHER_TYPE;
        //                        transactionMatchingEntity.ReferenceNo = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID).REFERENCE;
        //                        transactionMatchingEntity.BANKNAME = item.TBL_BANKMASTER.NAME + "-" + item.TBL_BANKMASTER.GLCODE;
        //                        transactionMatchingEntity.BANKID = Convert.ToInt32(item.TBL_BANKMASTER.ID);
        //                        transactionMatchingEntity.DOCUMENTNO = item.DOCUMENTNO;
        //                        transactionMatchingEntity.REMARK = item.NOTE;
        //                        transactionMatchingEntity.AMOUNT = Convert.ToDecimal(item.AMOUNT);
        //                        transactionMatchingEntity.STATUS = Convert.ToInt32(item.STATUS);
        //                        transactionMatchingEntity.ACCOUNTTYPE = item.ACCOUNTTYPE;
        //                        transactionMatchingEntity.TRANSACTIONPAYMENTMODE = Convert.ToInt32(item.TRANSACTIONPAYMENTMODE);
        //                        transactionMatchingEntity.Success = false;
        //                        if (item.STATUS == 205 || item.STATUS == 210 || item.STATUS == 220 || item.STATUS == 225 || item.STATUS == 230 || item.STATUS == 235 || item.STATUS == 240 || item.STATUS == 245 || item.STATUS == 260 || item.STATUS == 270 || item.STATUS == 275 || item.STATUS == 420 || item.STATUS == 425 || item.STATUS == 265 || item.STATUS == 295 || item.STATUS == 290 || item.STATUS == 510 || item.STATUS == 640 || item.STATUS == 645 || item.STATUS == 650 || item.STATUS == 655 || item.STATUS == 660 || item.STATUS == 665 || item.STATUS == 670 || item.STATUS == 675 || item.STATUS == 680 || item.STATUS == 685 || item.STATUS == 690 || item.STATUS == 695 || item.STATUS == 690 || item.STATUS == 695 || item.STATUS == 700 || item.STATUS == 705 || item.STATUS == 710 || item.STATUS == 715 || item.STATUS == 720 || item.STATUS == 725 || item.STATUS == 790)
        //                        {
        //                            reconcileHistoryEntity = GetReconGlHistoryByDetailId(Convert.ToInt32(item.ID));

        //                            transactionMatchingEntity.NEWDOCUMENTNO = reconcileHistoryEntity.NEWDOCUMENTNO;
        //                            transactionMatchingEntity.NEWAMOUNT = reconcileHistoryEntity.NEWAMOUNT;
        //                            transactionMatchingEntity.NEWREMARK = reconcileHistoryEntity.NEWREMARK;
        //                            transactionMatchingEntity.UNDERREMITANCESTATUS = reconcileHistoryEntity.NEWUNDERREMITANCESTATUS;
        //                            transactionMatchingEntity.CCOFFLINESTATUS = reconcileHistoryEntity.NEWCCOFFLINESTATUS;
        //                            transactionMatchingEntity.MNUALPUNCHSTATUS = reconcileHistoryEntity.NEWMNUALPUNCHSTATUS;
        //                            transactionMatchingEntity.NEWDOCUMENTNO = reconcileHistoryEntity.NEWDOCUMENTNO;
        //                            transactionMatchingEntity.REASONID = reconcileHistoryEntity.NEWREASONID;
        //                            transactionMatchingEntity.ISSUEDCHEQUESTATUS = reconcileHistoryEntity.NEWISSUEDCHEQUESTATUS;
        //                            transactionMatchingEntity.HEADOFFICEDEPOSITSTATUS = reconcileHistoryEntity.NEWHEADOFFICEDEPOSITSTATUS;
        //                            transactionMatchingEntity.NEWREMARK = reconcileHistoryEntity.NEWREMARK;
        //                            transactionMatchingEntity.SelectedTransBank = reconcileHistoryEntity.SelectedTransBank;
        //                            transactionMatchingEntity.SelectedReason = reconcileHistoryEntity.SelectedReason;

        //                        }
        //                        var statementDetailEntity = new StatementDetailEntity();
        //                        if (item.STATUS == 15 || item.STATUS == 10 || item.STATUS == 30 || item.STATUS == 35 || item.STATUS == 50 || item.STATUS == 65 || item.STATUS == 70 || item.STATUS == 75 || item.STATUS == 165 || item.STATUS == 170 || item.STATUS == 175 || item.STATUS == 205 || item.STATUS == 210 || item.STATUS == 220 || item.STATUS == 225 || item.STATUS == 230 || item.STATUS == 235 || item.STATUS == 240 || item.STATUS == 245 || item.STATUS == 260 || item.STATUS == 270 || item.STATUS == 275 || item.STATUS == 150 || item.STATUS == 280 || item.STATUS == 350 || item.STATUS == 355 || item.STATUS == 360 || item.STATUS == 380 || item.STATUS == 385 || item.STATUS == 390 || item.STATUS == 410 || item.STATUS == 415 || item.STATUS == 20 || item.STATUS == 40 || item.STATUS == 55 || item.STATUS == 80 || item.STATUS == 85 || item.STATUS == 265 || item.STATUS == 425 || item.STATUS == 420 || item.STATUS == 510 || item.STATUS == 685 || item.STATUS == 625 || item.STATUS == 640 || item.STATUS == 645 || item.STATUS == 650 || item.STATUS == 655 || item.STATUS == 660 || item.STATUS == 665 || item.STATUS == 670 || item.STATUS == 675 || item.STATUS == 680 || item.STATUS == 685 || item.STATUS == 690 || item.STATUS == 695 || item.STATUS == 700 || item.STATUS == 705 || item.STATUS == 710 || item.STATUS == 715 || item.STATUS == 720 || item.STATUS == 725)
        //                        {
        //                            if (item.STATUS == 20 || item.STATUS == 40 || item.STATUS == 55 || item.STATUS == 80)
        //                            {
        //                                statementDetailEntity = GetMtoMBSDetail(item);
        //                                if (statementDetailEntity.BSDOCUMENTNO != string.Empty)
        //                                {
        //                                    transactionMatchingEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO;
        //                                    transactionMatchingEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT;
        //                                    transactionMatchingEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE;
        //                                    transactionMatchingEntity.BSREMARK = statementDetailEntity.BSREMARK;
        //                                }
        //                            }
        //                            else if (item.STATUS == 150 || item.STATUS == 280 || item.STATUS == 350 || item.STATUS == 355 || item.STATUS == 360 || item.STATUS == 380 || item.STATUS == 385 || item.STATUS == 390 || item.STATUS == 710 || item.STATUS == 715 || item.STATUS == 720 || item.STATUS == 725)
        //                            {
        //                                statementDetailEntity = GetPOIBSDetail(item);
        //                                if (statementDetailEntity.BSDOCUMENTNO != string.Empty)
        //                                {
        //                                    transactionMatchingEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO;
        //                                    transactionMatchingEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT;
        //                                    transactionMatchingEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE;
        //                                    transactionMatchingEntity.BSREMARK = statementDetailEntity.BSREMARK;
        //                                }
        //                            }
        //                            else
        //                            {
        //                                statementDetailEntity = GetBSDetail(item);
        //                                if (statementDetailEntity.BSDOCUMENTNO != string.Empty)
        //                                {
        //                                    transactionMatchingEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO;
        //                                    transactionMatchingEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT;
        //                                    transactionMatchingEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE;
        //                                    transactionMatchingEntity.BSREMARK = statementDetailEntity.BSREMARK;
        //                                }
        //                            }

        //                        }
        //                        var transBankList = GetTransactionBankMaster(Convert.ToInt32(item.TRANSACTIONBANKID));
        //                        transactionMatchingEntity.TRANSACTIONBANKList = transBankList;
        //                        transactionMatchingEntity.REASONList = GetActiveReasonList();
        //                        transactionMatchingEntity.ImageList = new List<ImageModelEntity>();
        //                        var path = @"C:\ReconcileDocuments";
        //                        string root = path + @"\" + item.ID;
        //                        if (Directory.Exists(root))
        //                        {
        //                            var filters = new String[] { "png" };
        //                            var files = GetFilesFrom(root, filters, false);
        //                            if (files.Length > 0)
        //                            {
        //                                foreach (var ImageItem in files)
        //                                {
        //                                    byte[] ByteArray = File.ReadAllBytes(ImageItem);
        //                                    var Image = Convert.ToBase64String(ByteArray);
        //                                    var NewImage = "data:image/png;base64," + Image;
        //                                    ImageModelEntity imageModelEntity = new ImageModelEntity();
        //                                    imageModelEntity.Image = NewImage;
        //                                    imageModelEntity.ReconDedailId = Convert.ToInt32(item.ID);
        //                                    transactionMatchingEntity.ImageList.Add(imageModelEntity);
        //                                }
        //                            }
        //                        }

        //                        TransactionMatchingEntityList.Add(transactionMatchingEntity);

        //                        item.RESERVEDBY = currentUser;
        //                        item.RESSTATUS = 1;
        //                    }
        //                    sBRSEntities.SaveChanges();
        //                    transaction.Commit();
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransactionMatchingCtrlLogic", "ReserveTransActions-Transaction");
        //                transaction.Rollback();
        //                return TransactionMatchingEntityList;
        //            }
        //            return TransactionMatchingEntityList;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "TransactionMatchingCtrlLogic", "ReserveTransActions");
        //        return TransactionMatchingEntityList;
        //    }
        //}

        public List<TransactionMatchingEntity> ReserveTransActionsTRE(int BankId, int SiteId, int ModeId, int RslPeriodId, string TransType, string currentUser, string currentLocation)
        {
            var RECONCILEGLDETAILList = new List<TBL_RECONCILEGLDETAIL>();
            var TransactionMatchingEntityList = new List<TransactionMatchingEntity>();
            var RslPeriod = new TBL_RSLPERIODMASTER();
            DateTime startDate;
            DateTime EndDate;
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {

                        RslPeriod = sBRSEntities.TBL_RSLPERIODMASTER.FirstOrDefault(x => x.ID == RslPeriodId);
                        if (RslPeriod != null)
                        {
                            startDate = Convert.ToDateTime(RslPeriod.STARTDATE);
                            EndDate = Convert.ToDateTime(RslPeriod.ENDDATE);
                            if (BankId == 0 && SiteId == 0 && TransType == "All")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.STATUS == 5 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 80 || x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 290 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510 || x.STATUS == 515 || x.STATUS == 505)).ToList();

                            }
                            else if (BankId == 0 && SiteId == 0 && TransType == "Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 20 || x.STATUS == 40 || x.STATUS == 55 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510)).ToList();
                            }
                            else if (BankId == 0 && SiteId == 0 && TransType == "Not Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 515)).ToList();
                            }
                            else if (BankId == 0 && SiteId != 0 && TransType == "All")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.SITEID == SiteId && (x.STATUS == 5 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 80 || x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 290 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510 || x.STATUS == 515 || x.STATUS == 505)).ToList();
                            }
                            else if (BankId == 0 && SiteId != 0 && TransType == "Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.SITEID == SiteId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && (x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 20 || x.STATUS == 40 || x.STATUS == 55 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510)).ToList();
                            }
                            else if (BankId == 0 && SiteId != 0 && TransType == "Not Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.SITEID == SiteId && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 515 || x.STATUS == 505)).ToList();
                            }
                            else if (BankId != 0 && SiteId == 0 && TransType == "All")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && (x.STATUS == 5 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 80 || x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 290 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510 || x.STATUS == 515 || x.STATUS == 505)).ToList();
                            }
                            else if (BankId != 0 && SiteId == 0 && TransType == "Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONBANKID == BankId && (x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 20 || x.STATUS == 40 || x.STATUS == 55 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510)).ToList();
                            }
                            else if (BankId != 0 && SiteId == 0 && TransType == "Not Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONBANKID == BankId && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 515 || x.STATUS == 505)).ToList();
                            }
                            else if (BankId != 0 && SiteId != 0 && TransType == "All")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.SITEID == SiteId && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && (x.STATUS == 5 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 80 || x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 290 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510 || x.STATUS == 515 || x.STATUS == 505)).ToList();
                            }
                            else if (BankId != 0 && SiteId != 0 && TransType == "Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONBANKID == BankId && x.SITEID == SiteId && (x.STATUS == 15 || x.STATUS == 10 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 50 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 150 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 20 || x.STATUS == 40 || x.STATUS == 55 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 265 || x.STATUS == 510)).ToList();
                            }
                            else if (BankId != 0 && SiteId != 0 && TransType == "Not Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= EndDate && x.TRANSACTIONDATE >= startDate) && x.TRS_FRZ_ID != 1 && x.ACCOUNTTYPE == "Credit" && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONBANKID == BankId && x.SITEID == SiteId && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 515 || x.STATUS == 505)).ToList();
                            }
                        }


                        if (RECONCILEGLDETAILList.Count != 0)
                        {
                            foreach (var item in RECONCILEGLDETAILList)
                            {

                                var transactionMatchingEntity = new TransactionMatchingEntity();
                                var reconcileHistoryEntity = new ReconcileHistoryEntity();
                                transactionMatchingEntity.TRANSACTIONDATE = item.TRANSACTIONDATE.Value.ToString("yyyy-MM-dd");
                                transactionMatchingEntity.SITENAME = item.TBL_SITEMASTER.SITECODE + "-" + item.TBL_SITEMASTER.NAME;
                                transactionMatchingEntity.SITEID = Convert.ToInt32(item.TBL_SITEMASTER.ID);
                                transactionMatchingEntity.ReconcileGLId = Convert.ToInt32(item.ID);
                                transactionMatchingEntity.VOUCHERNO = item.VOUCHERNO;
                                transactionMatchingEntity.CBREMARK = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID).REMARKS;
                                transactionMatchingEntity.CustomerNo = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID).CUSTOMER_ID;
                                transactionMatchingEntity.VoucherType = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID).VOUCHER_TYPE;
                                transactionMatchingEntity.ReferenceNo = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID).REFERENCE;
                                transactionMatchingEntity.BANKNAME = item.TBL_BANKMASTER.NAME + "-" + item.TBL_BANKMASTER.GLCODE;
                                transactionMatchingEntity.BANKID = Convert.ToInt32(item.TBL_BANKMASTER.ID);
                                transactionMatchingEntity.DOCUMENTNO = item.DOCUMENTNO;
                                transactionMatchingEntity.REMARK = item.NOTE;
                                transactionMatchingEntity.AMOUNT = Convert.ToDecimal(item.AMOUNT);
                                transactionMatchingEntity.STATUS = Convert.ToInt32(item.STATUS);
                                transactionMatchingEntity.ACCOUNTTYPE = item.ACCOUNTTYPE;
                                transactionMatchingEntity.TRANSACTIONPAYMENTMODE = Convert.ToInt32(item.TRANSACTIONPAYMENTMODE);
                                transactionMatchingEntity.Success = false;
                                if (item.STATUS == 205 || item.STATUS == 210 || item.STATUS == 220 || item.STATUS == 225 || item.STATUS == 230 || item.STATUS == 235 || item.STATUS == 240 || item.STATUS == 245 || item.STATUS == 260 || item.STATUS == 270 || item.STATUS == 275 || item.STATUS == 420 || item.STATUS == 425 || item.STATUS == 265 || item.STATUS == 295 || item.STATUS == 290 || item.STATUS == 510 || item.STATUS == 640 || item.STATUS == 645 || item.STATUS == 650 || item.STATUS == 655 || item.STATUS == 660 || item.STATUS == 665 || item.STATUS == 670 || item.STATUS == 675 || item.STATUS == 680 || item.STATUS == 685 || item.STATUS == 690 || item.STATUS == 695 || item.STATUS == 690 || item.STATUS == 695 || item.STATUS == 700 || item.STATUS == 705 || item.STATUS == 710 || item.STATUS == 715 || item.STATUS == 720 || item.STATUS == 725 || item.STATUS == 790)
                                {
                                    reconcileHistoryEntity = GetReconGlHistoryByDetailId(Convert.ToInt32(item.ID));

                                    transactionMatchingEntity.NEWDOCUMENTNO = reconcileHistoryEntity.NEWDOCUMENTNO;
                                    transactionMatchingEntity.NEWAMOUNT = reconcileHistoryEntity.NEWAMOUNT;
                                    transactionMatchingEntity.NEWREMARK = reconcileHistoryEntity.NEWREMARK;
                                    transactionMatchingEntity.UNDERREMITANCESTATUS = reconcileHistoryEntity.NEWUNDERREMITANCESTATUS;
                                    transactionMatchingEntity.CCOFFLINESTATUS = reconcileHistoryEntity.NEWCCOFFLINESTATUS;
                                    transactionMatchingEntity.MNUALPUNCHSTATUS = reconcileHistoryEntity.NEWMNUALPUNCHSTATUS;
                                    transactionMatchingEntity.NEWDOCUMENTNO = reconcileHistoryEntity.NEWDOCUMENTNO;
                                    transactionMatchingEntity.REASONID = reconcileHistoryEntity.NEWREASONID;
                                    transactionMatchingEntity.ISSUEDCHEQUESTATUS = reconcileHistoryEntity.NEWISSUEDCHEQUESTATUS;
                                    transactionMatchingEntity.HEADOFFICEDEPOSITSTATUS = reconcileHistoryEntity.NEWHEADOFFICEDEPOSITSTATUS;
                                    transactionMatchingEntity.NEWREMARK = reconcileHistoryEntity.NEWREMARK;
                                    transactionMatchingEntity.SelectedTransBank = reconcileHistoryEntity.SelectedTransBank;
                                    transactionMatchingEntity.SelectedReason = reconcileHistoryEntity.SelectedReason;

                                }
                                var statementDetailEntity = new StatementDetailEntity();
                                if (item.STATUS == 15 || item.STATUS == 10 || item.STATUS == 30 || item.STATUS == 35 || item.STATUS == 50 || item.STATUS == 65 || item.STATUS == 70 || item.STATUS == 75 || item.STATUS == 165 || item.STATUS == 170 || item.STATUS == 175 || item.STATUS == 205 || item.STATUS == 210 || item.STATUS == 220 || item.STATUS == 225 || item.STATUS == 230 || item.STATUS == 235 || item.STATUS == 240 || item.STATUS == 245 || item.STATUS == 260 || item.STATUS == 270 || item.STATUS == 275 || item.STATUS == 150 || item.STATUS == 280 || item.STATUS == 350 || item.STATUS == 355 || item.STATUS == 360 || item.STATUS == 380 || item.STATUS == 385 || item.STATUS == 390 || item.STATUS == 410 || item.STATUS == 415 || item.STATUS == 20 || item.STATUS == 40 || item.STATUS == 55 || item.STATUS == 80 || item.STATUS == 85 || item.STATUS == 265 || item.STATUS == 425 || item.STATUS == 420 || item.STATUS == 510 || item.STATUS == 685 || item.STATUS == 625 || item.STATUS == 640 || item.STATUS == 645 || item.STATUS == 650 || item.STATUS == 655 || item.STATUS == 660 || item.STATUS == 665 || item.STATUS == 670 || item.STATUS == 675 || item.STATUS == 680 || item.STATUS == 685 || item.STATUS == 690 || item.STATUS == 695 || item.STATUS == 700 || item.STATUS == 705 || item.STATUS == 710 || item.STATUS == 715 || item.STATUS == 720 || item.STATUS == 725)
                                {
                                    if (item.STATUS == 20 || item.STATUS == 40 || item.STATUS == 55 || item.STATUS == 80)
                                    {
                                        statementDetailEntity = GetMtoMBSDetail(item);
                                        if (statementDetailEntity.BSDOCUMENTNO != string.Empty)
                                        {
                                            transactionMatchingEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO;
                                            transactionMatchingEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT;
                                            transactionMatchingEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE;
                                            transactionMatchingEntity.BSREMARK = statementDetailEntity.BSREMARK;
                                        }
                                    }
                                    else if (item.STATUS == 150 || item.STATUS == 280 || item.STATUS == 350 || item.STATUS == 355 || item.STATUS == 360 || item.STATUS == 380 || item.STATUS == 385 || item.STATUS == 390 || item.STATUS == 710 || item.STATUS == 715 || item.STATUS == 720 || item.STATUS == 725)
                                    {
                                        statementDetailEntity = GetPOIBSDetail(item);
                                        if (statementDetailEntity.BSDOCUMENTNO != string.Empty)
                                        {
                                            transactionMatchingEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO;
                                            transactionMatchingEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT;
                                            transactionMatchingEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE;
                                            transactionMatchingEntity.BSREMARK = statementDetailEntity.BSREMARK;
                                        }
                                    }
                                    else
                                    {
                                        statementDetailEntity = GetBSDetail(item);
                                        if (statementDetailEntity.BSDOCUMENTNO != string.Empty)
                                        {
                                            transactionMatchingEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO;
                                            transactionMatchingEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT;
                                            transactionMatchingEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE;
                                            transactionMatchingEntity.BSREMARK = statementDetailEntity.BSREMARK;
                                        }
                                    }

                                }
                                var transBankList = GetTransactionBankMaster(Convert.ToInt32(item.TRANSACTIONBANKID));
                                transactionMatchingEntity.TRANSACTIONBANKList = transBankList;
                                transactionMatchingEntity.REASONList = GetActiveReasonList();
                                transactionMatchingEntity.ImageList = new List<ImageModelEntity>();
                                var path = @"C:\ReconcileDocuments";
                                string root = path + @"\" + item.ID;
                                if (Directory.Exists(root))
                                {
                                    var filters = new String[] { "png" };
                                    var files = GetFilesFrom(root, filters, false);
                                    if (files.Length > 0)
                                    {
                                        foreach (var ImageItem in files)
                                        {
                                            byte[] ByteArray = File.ReadAllBytes(ImageItem);
                                            var Image = Convert.ToBase64String(ByteArray);
                                            var NewImage = "data:image/png;base64," + Image;
                                            ImageModelEntity imageModelEntity = new ImageModelEntity();
                                            imageModelEntity.Image = NewImage;
                                            imageModelEntity.ReconDedailId = Convert.ToInt32(item.ID);
                                            transactionMatchingEntity.ImageList.Add(imageModelEntity);
                                        }
                                    }
                                }

                                TransactionMatchingEntityList.Add(transactionMatchingEntity);

                                item.RESERVEDBY = currentUser;
                                item.RESSTATUS = 1;
                            }
                            sBRSEntities.SaveChanges();
                            transaction.Commit();
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransactionMatchingCtrlLogic", "ReserveTransActions-Transaction");
                        transaction.Rollback();
                        return TransactionMatchingEntityList;
                    }
                    return TransactionMatchingEntityList;
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "TransactionMatchingCtrlLogic", "ReserveTransActions");
                return TransactionMatchingEntityList;
            }
        }

        public List<TransactionMatchingEntity> ReserveTransActionsFin(int BankId, int SiteId, int ModeId, string TransType, string FStartDate, string FEndDate, decimal fromAmount, decimal toAmount, string currentUser, string currentLocation)
        {
            var RECONCILEGLDETAILList = new List<TBL_RECONCILEGLDETAIL>();
            var TransactionMatchingEntityList = new List<TransactionMatchingEntity>();
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {



                        DateTime FStartDt = Convert.ToDateTime(FStartDate);
                        DateTime FEndDt = Convert.ToDateTime(FEndDate);
                        if (fromAmount == 0 && toAmount == 0)
                        {
                            if (BankId == 0 && SiteId == 0 && TransType == "All")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId == 0 && SiteId == 0 && TransType == "Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId == 0 && SiteId == 0 && TransType == "Not Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();

                            }
                            else if (BankId == 0 && SiteId != 0 && TransType == "All")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId == 0 && SiteId != 0 && TransType == "Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId == 0 && SiteId != 0 && TransType == "Not Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
                            }
                            else if (BankId != 0 && SiteId == 0 && TransType == "All")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId != 0 && SiteId == 0 && TransType == "Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId != 0 && SiteId == 0 && TransType == "Not Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
                            }
                            else if (BankId != 0 && SiteId != 0 && TransType == "All")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && x.TRANSACTIONBANKID == BankId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId != 0 && SiteId != 0 && TransType == "Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId != 0 && SiteId != 0 && TransType == "Not Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && x.SITEID == SiteId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
                            }
                        }
                        else
                        {

                            if (BankId == 0 && SiteId == 0 && TransType == "All")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId == 0 && SiteId == 0 && TransType == "Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId == 0 && SiteId == 0 && TransType == "Not Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();

                            }
                            else if (BankId == 0 && SiteId != 0 && TransType == "All")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId == 0 && SiteId != 0 && TransType == "Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId == 0 && SiteId != 0 && TransType == "Not Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
                            }
                            else if (BankId != 0 && SiteId == 0 && TransType == "All")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId != 0 && SiteId == 0 && TransType == "Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId != 0 && SiteId == 0 && TransType == "Not Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
                            }
                            else if (BankId != 0 && SiteId != 0 && TransType == "All")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && x.TRANSACTIONBANKID == BankId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 25 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 45 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 60 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 360 || x.STATUS == 355 || x.STATUS == 350 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 625 || x.STATUS == 630 || x.STATUS == 635 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId != 0 && SiteId != 0 && TransType == "Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && x.TRANSACTIONPAYMENTMODE == ModeId && x.SITEID == SiteId && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && (((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1) && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 205 || x.STATUS == 210 || x.STATUS == 220 || x.STATUS == 225 || x.STATUS == 230 || x.STATUS == 235 || x.STATUS == 240 || x.STATUS == 245 || x.STATUS == 260 || x.STATUS == 265 || x.STATUS == 270 || x.STATUS == 275 || x.STATUS == 280 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 10 || x.STATUS == 15 || x.STATUS == 20 || x.STATUS == 30 || x.STATUS == 35 || x.STATUS == 40 || x.STATUS == 50 || x.STATUS == 55 || x.STATUS == 65 || x.STATUS == 70 || x.STATUS == 75 || x.STATUS == 80 || x.STATUS == 165 || x.STATUS == 170 || x.STATUS == 175 || x.STATUS == 410 || x.STATUS == 415 || x.STATUS == 420 || x.STATUS == 425 || x.STATUS == 85 || x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 625 || x.STATUS == 640 || x.STATUS == 645 || x.STATUS == 650 || x.STATUS == 655 || x.STATUS == 660 || x.STATUS == 665 || x.STATUS == 670 || x.STATUS == 675 || x.STATUS == 680 || x.STATUS == 685 || x.STATUS == 690 || x.STATUS == 695 || x.STATUS == 700 || x.STATUS == 705 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725 || x.STATUS == 510)))).ToList();
                            }
                            else if (BankId != 0 && SiteId != 0 && TransType == "Not Matched")
                            {
                                RECONCILEGLDETAILList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.AMOUNT >= fromAmount && x.AMOUNT <= toAmount && x.ISACTIVE == 1 && x.ISDELETE == 0 && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && (x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt) && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && x.SITEID == SiteId && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)))).ToList();
                            }
                        }

                        if (RECONCILEGLDETAILList.Count != 0)
                        {
                            foreach (var item in RECONCILEGLDETAILList)
                            {

                                var transactionMatchingEntity = new TransactionMatchingEntity();
                                var reconcileHistoryEntity = new ReconcileHistoryEntity();
                                transactionMatchingEntity.TRANSACTIONDATE = item.TRANSACTIONDATE.Value.ToString("yyyy-MM-dd");
                                transactionMatchingEntity.SITENAME = item.TBL_SITEMASTER.SITECODE + "-" + item.TBL_SITEMASTER.NAME;
                                transactionMatchingEntity.SITEID = Convert.ToInt32(item.TBL_SITEMASTER.ID);
                                transactionMatchingEntity.ReconcileGLId = Convert.ToInt32(item.ID);
                                transactionMatchingEntity.VOUCHERNO = item.VOUCHERNO;
                                transactionMatchingEntity.CBREMARK = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID).REMARKS;
                                transactionMatchingEntity.CustomerNo = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID).CUSTOMER_ID;
                                transactionMatchingEntity.VoucherType = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID).VOUCHER_TYPE;
                                transactionMatchingEntity.ReferenceNo = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID).REFERENCE;
                                transactionMatchingEntity.BANKNAME = item.TBL_BANKMASTER.NAME + "-" + item.TBL_BANKMASTER.GLCODE;
                                transactionMatchingEntity.BANKID = Convert.ToInt32(item.TBL_BANKMASTER.ID);
                                transactionMatchingEntity.DOCUMENTNO = item.DOCUMENTNO;
                                transactionMatchingEntity.REMARK = item.NOTE;
                                transactionMatchingEntity.AMOUNT = Convert.ToDecimal(item.AMOUNT);
                                transactionMatchingEntity.STATUS = Convert.ToInt32(item.STATUS);
                                transactionMatchingEntity.ACCOUNTTYPE = item.ACCOUNTTYPE;
                                transactionMatchingEntity.TRANSACTIONPAYMENTMODE = Convert.ToInt32(item.TRANSACTIONPAYMENTMODE);
                                transactionMatchingEntity.Success = false;
                                if (item.STATUS == 205 || item.STATUS == 210 || item.STATUS == 220 || item.STATUS == 225 || item.STATUS == 230 || item.STATUS == 235 || item.STATUS == 240 || item.STATUS == 245 || item.STATUS == 260 || item.STATUS == 270 || item.STATUS == 275 || item.STATUS == 420 || item.STATUS == 425 || item.STATUS == 265 || item.STATUS == 295 || item.STATUS == 290 || item.STATUS == 510 || item.STATUS == 640 || item.STATUS == 645 || item.STATUS == 650 || item.STATUS == 655 || item.STATUS == 660 || item.STATUS == 665 || item.STATUS == 670 || item.STATUS == 675 || item.STATUS == 680 || item.STATUS == 685 || item.STATUS == 690 || item.STATUS == 695 || item.STATUS == 690 || item.STATUS == 695 || item.STATUS == 700 || item.STATUS == 705 || item.STATUS == 710 || item.STATUS == 715 || item.STATUS == 720 || item.STATUS == 725 || item.STATUS == 790)
                                {
                                    reconcileHistoryEntity = GetReconGlHistoryByDetailId(Convert.ToInt32(item.ID));

                                    transactionMatchingEntity.NEWDOCUMENTNO = reconcileHistoryEntity.NEWDOCUMENTNO;
                                    transactionMatchingEntity.NEWAMOUNT = reconcileHistoryEntity.NEWAMOUNT;
                                    transactionMatchingEntity.NEWREMARK = reconcileHistoryEntity.NEWREMARK;
                                    transactionMatchingEntity.UNDERREMITANCESTATUS = reconcileHistoryEntity.NEWUNDERREMITANCESTATUS;
                                    transactionMatchingEntity.CCOFFLINESTATUS = reconcileHistoryEntity.NEWCCOFFLINESTATUS;
                                    transactionMatchingEntity.MNUALPUNCHSTATUS = reconcileHistoryEntity.NEWMNUALPUNCHSTATUS;
                                    transactionMatchingEntity.NEWDOCUMENTNO = reconcileHistoryEntity.NEWDOCUMENTNO;
                                    transactionMatchingEntity.REASONID = reconcileHistoryEntity.NEWREASONID;
                                    transactionMatchingEntity.ISSUEDCHEQUESTATUS = reconcileHistoryEntity.NEWISSUEDCHEQUESTATUS;
                                    transactionMatchingEntity.HEADOFFICEDEPOSITSTATUS = reconcileHistoryEntity.NEWHEADOFFICEDEPOSITSTATUS;
                                    transactionMatchingEntity.NEWREMARK = reconcileHistoryEntity.NEWREMARK;
                                    transactionMatchingEntity.SelectedTransBank = reconcileHistoryEntity.SelectedTransBank;
                                    transactionMatchingEntity.SelectedReason = reconcileHistoryEntity.SelectedReason;

                                }
                                var statementDetailEntity = new StatementDetailEntity();
                                if (item.STATUS == 15 || item.STATUS == 10 || item.STATUS == 30 || item.STATUS == 35 || item.STATUS == 50 || item.STATUS == 65 || item.STATUS == 70 || item.STATUS == 75 || item.STATUS == 165 || item.STATUS == 170 || item.STATUS == 175 || item.STATUS == 205 || item.STATUS == 210 || item.STATUS == 220 || item.STATUS == 225 || item.STATUS == 230 || item.STATUS == 235 || item.STATUS == 240 || item.STATUS == 245 || item.STATUS == 260 || item.STATUS == 270 || item.STATUS == 275 || item.STATUS == 150 || item.STATUS == 280 || item.STATUS == 350 || item.STATUS == 355 || item.STATUS == 360 || item.STATUS == 380 || item.STATUS == 385 || item.STATUS == 390 || item.STATUS == 410 || item.STATUS == 415 || item.STATUS == 20 || item.STATUS == 40 || item.STATUS == 55 || item.STATUS == 80 || item.STATUS == 85 || item.STATUS == 265 || item.STATUS == 425 || item.STATUS == 420 || item.STATUS == 510 || item.STATUS == 685 || item.STATUS == 625 || item.STATUS == 640 || item.STATUS == 645 || item.STATUS == 650 || item.STATUS == 655 || item.STATUS == 660 || item.STATUS == 665 || item.STATUS == 670 || item.STATUS == 675 || item.STATUS == 680 || item.STATUS == 685 || item.STATUS == 690 || item.STATUS == 695 || item.STATUS == 700 || item.STATUS == 705 || item.STATUS == 710 || item.STATUS == 715 || item.STATUS == 720 || item.STATUS == 725)
                                {
                                    if (item.STATUS == 20 || item.STATUS == 40 || item.STATUS == 55 || item.STATUS == 80)
                                    {
                                        statementDetailEntity = GetMtoMBSDetail(item);
                                        if (statementDetailEntity.BSDOCUMENTNO != string.Empty)
                                        {
                                            transactionMatchingEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO;
                                            transactionMatchingEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT;
                                            transactionMatchingEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE;
                                            transactionMatchingEntity.BSREMARK = statementDetailEntity.BSREMARK;
                                        }
                                    }
                                    else if (item.STATUS == 150 || item.STATUS == 280 || item.STATUS == 350 || item.STATUS == 355 || item.STATUS == 360 || item.STATUS == 380 || item.STATUS == 385 || item.STATUS == 390 || item.STATUS == 710 || item.STATUS == 715 || item.STATUS == 720 || item.STATUS == 725)
                                    {
                                        statementDetailEntity = GetPOIBSDetail(item);
                                        if (statementDetailEntity.BSDOCUMENTNO != string.Empty)
                                        {
                                            transactionMatchingEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO;
                                            transactionMatchingEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT;
                                            transactionMatchingEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE;
                                            transactionMatchingEntity.BSREMARK = statementDetailEntity.BSREMARK;
                                        }
                                    }
                                    else
                                    {
                                        statementDetailEntity = GetBSDetail(item);
                                        if (statementDetailEntity.BSDOCUMENTNO != string.Empty)
                                        {
                                            transactionMatchingEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO;
                                            transactionMatchingEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT;
                                            transactionMatchingEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE;
                                            transactionMatchingEntity.BSREMARK = statementDetailEntity.BSREMARK;
                                        }
                                    }

                                }
                                var transBankList = GetTransactionBankMaster(Convert.ToInt32(item.TRANSACTIONBANKID));
                                transactionMatchingEntity.TRANSACTIONBANKList = transBankList;
                                transactionMatchingEntity.REASONList = GetActiveReasonList();
                                transactionMatchingEntity.ImageList = new List<ImageModelEntity>();
                                var path = @"C:\ReconcileDocuments";
                                string root = path + @"\" + item.ID;
                                if (Directory.Exists(root))
                                {
                                    var filters = new String[] { "png" };
                                    var files = GetFilesFrom(root, filters, false);
                                    if (files.Length > 0)
                                    {
                                        foreach (var ImageItem in files)
                                        {
                                            byte[] ByteArray = File.ReadAllBytes(ImageItem);
                                            var Image = Convert.ToBase64String(ByteArray);
                                            var NewImage = "data:image/png;base64," + Image;
                                            ImageModelEntity imageModelEntity = new ImageModelEntity();
                                            imageModelEntity.Image = NewImage;
                                            imageModelEntity.ReconDedailId = Convert.ToInt32(item.ID);
                                            transactionMatchingEntity.ImageList.Add(imageModelEntity);
                                        }
                                    }
                                }

                                TransactionMatchingEntityList.Add(transactionMatchingEntity);

                                item.RESERVEDBY = currentUser;
                                item.RESSTATUS = 1;
                            }
                            sBRSEntities.SaveChanges();
                            transaction.Commit();
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransactionMatchingCtrlLogic", "ReserveTransActions-Transaction");
                        transaction.Rollback();
                        return TransactionMatchingEntityList;
                    }
                    return TransactionMatchingEntityList;
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "TransactionMatchingCtrlLogic", "ReserveTransActions");
                return TransactionMatchingEntityList;
            }
        }
        public static String[] GetFilesFrom(String searchFolder, String[] filters, bool isRecursive)
        {
            List<String> filesFound = new List<String>();
            var searchOption = isRecursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            foreach (var filter in filters)
            {
                filesFound.AddRange(Directory.GetFiles(searchFolder, String.Format("*.{0}", filter), searchOption));
            }
            return filesFound.ToArray();
        }
        public StatementDetailEntity GetBSDetail(TBL_RECONCILEGLDETAIL Item)
        {
            var statementDetailEntity = new StatementDetailEntity();
            var CreditCardStatement = new TBL_MSUPLOADDETAIL();
            var BankStatement = new TBL_BSUPLOADDETAIL();
            try
            {
                var tBL_PAYMENTMODE = sBRSEntities.TBL_PAYMENTMODE.Find(Item.TRANSACTIONPAYMENTMODE);
                if (tBL_PAYMENTMODE != null)
                {
                    var documenType = tBL_PAYMENTMODE.NAME;
                    if (documenType == "Credit Card")
                    {
                        CreditCardStatement = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == Item.STATEMENTID);
                        statementDetailEntity.BSAMOUNT = CreditCardStatement.NETAMOUNT.ToString();
                        statementDetailEntity.BSDOCUMENTNO = CreditCardStatement.CARDSUFFIX;
                        statementDetailEntity.BSREMARK = CreditCardStatement.REMARKS;
                        statementDetailEntity.BSTRANSACTIONDATE = CreditCardStatement.TRANSACTIONDATE.ToString();
                        return statementDetailEntity;
                    }
                    else
                    {
                        BankStatement = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == Item.STATEMENTID);
                        if (Item.AMOUNT > 0)
                        {
                            statementDetailEntity.BSAMOUNT = BankStatement.CREDITAMOUNT.ToString();
                        }
                        else
                        {
                            statementDetailEntity.BSAMOUNT = BankStatement.DEBITAMOUNT.ToString();
                        }
                        statementDetailEntity.BSDOCUMENTNO = BankStatement.DOCUMENTNO;
                        statementDetailEntity.BSREMARK = BankStatement.REMARKS01;
                        statementDetailEntity.BSTRANSACTIONDATE = BankStatement.TRANSACTIONDATE.ToString();
                        return statementDetailEntity;
                    }
                }

                return statementDetailEntity;


            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "TransactionMatchingCtrlLogic", "GetBSDetail");
                return statementDetailEntity;
            }
        }

        public StatementDetailEntity GetMtoMBSDetail(TBL_RECONCILEGLDETAIL Item)
        {
            var statementDetailEntity = new StatementDetailEntity();
            var CreditCardStatement = new TBL_MSUPLOADDETAIL();
            var BankStatement = new TBL_BSUPLOADDETAIL();
            try
            {
                var tBL_PAYMENTMODE = sBRSEntities.TBL_PAYMENTMODE.Find(Item.TRANSACTIONPAYMENTMODE);
                if (tBL_PAYMENTMODE != null)
                {
                    var documenType = tBL_PAYMENTMODE.NAME;
                    if (documenType == "Credit Card")
                    {
                        var creditCardStatementList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == Item.CASHBOOKID && x.STATUS == Item.STATUS).ToList();
                        if (creditCardStatementList.Count > 0)
                        {
                            foreach (var Mitem in creditCardStatementList)
                            {
                                statementDetailEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT + "," + Mitem.GROSSAMOUNT.ToString();
                                statementDetailEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO + "," + Mitem.CARDSUFFIX;
                                statementDetailEntity.BSREMARK = statementDetailEntity.BSREMARK + "," + Mitem.REMARKS;
                                statementDetailEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE + "," + Mitem.TRANSACTIONDATE.Value.ToShortDateString();
                            }
                            statementDetailEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT.TrimStart(',');
                            statementDetailEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO.TrimStart(',');
                            statementDetailEntity.BSREMARK = statementDetailEntity.BSREMARK.TrimStart(',');
                            statementDetailEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE.TrimStart(',');
                            return statementDetailEntity;
                        }

                    }
                    else
                    {
                        var BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == Item.CASHBOOKID && x.STATUS == Item.STATUS).ToList();

                        if (BankStatementList != null)
                        {
                            foreach (var item in BankStatementList)
                            {
                                if (Item.AMOUNT > 0)
                                {
                                    statementDetailEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT + "," + item.CREDITAMOUNT.ToString();
                                }
                                else
                                {
                                    statementDetailEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT + "," + item.DEBITAMOUNT.ToString();
                                }

                                statementDetailEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO + "," + item.DOCUMENTNO;
                                statementDetailEntity.BSREMARK = statementDetailEntity.BSREMARK + "," + item.REMARKS01;
                                statementDetailEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE + "," + item.TRANSACTIONDATE.Value.ToShortDateString();

                            }
                            statementDetailEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT.TrimStart(',');
                            statementDetailEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO.TrimStart(',');
                            statementDetailEntity.BSREMARK = statementDetailEntity.BSREMARK.TrimStart(',');
                            statementDetailEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE.TrimStart(',');
                            return statementDetailEntity;
                        }


                    }
                }

                return statementDetailEntity;


            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "TransactionMatchingCtrlLogic", "GetBSDetail");
                return statementDetailEntity;
            }
        }

        public StatementDetailEntity GetPOIBSDetail(TBL_RECONCILEGLDETAIL Item)
        {
            var statementDetailEntity = new StatementDetailEntity();
            var transactionBooking = new TBL_TRANSACTIONBOOKING();
            var CreditCardStatement = new TBL_MSUPLOADDETAIL();
            var BankStatement = new TBL_BSUPLOADDETAIL();
            try
            {
                var transactionBookingList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.STATEMENTID == Item.STATEMENTID && x.STATUS == Item.STATUS).ToList();


                if (transactionBookingList.Count > 0)
                {
                    foreach (var Mitem in transactionBookingList)
                    {
                        statementDetailEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT + "," + Mitem.AMOUNT.ToString();
                        statementDetailEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO + "," + Mitem.POINO;
                        statementDetailEntity.BSREMARK = statementDetailEntity.BSREMARK + "," + Mitem.NOTE;
                        statementDetailEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE + "," + Mitem.TRANSACTIONDATE.Value.ToShortDateString();
                    }
                    statementDetailEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT.TrimStart(',');
                    statementDetailEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO.TrimStart(',');
                    statementDetailEntity.BSREMARK = statementDetailEntity.BSREMARK.TrimStart(',');
                    statementDetailEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE.TrimStart(',');
                }

                return statementDetailEntity;

                //if (Item.TRANSACTIONPAYMENTMODE == 1)
                //{

                //    var creditCardStatementList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == Item.CASHBOOKID && x.STATUS == Item.STATUS).ToList();
                //    if (creditCardStatementList.Count > 0)
                //    {
                //        foreach (var Mitem in creditCardStatementList)
                //        {
                //            statementDetailEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT + "," + Mitem.GROSSAMOUNT.ToString();
                //            statementDetailEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO + "," + Mitem.CARDSUFFIX;
                //            statementDetailEntity.BSREMARK = statementDetailEntity.BSREMARK + "," + Mitem.REMARKS;
                //            statementDetailEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE + "," + Mitem.TRANSACTIONDATE.Value.ToShortDateString();
                //        }
                //        statementDetailEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT.TrimStart(',');
                //        statementDetailEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO.TrimStart(',');
                //        statementDetailEntity.BSREMARK = statementDetailEntity.BSREMARK.TrimStart(',');
                //        statementDetailEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE.TrimStart(',');
                //        return statementDetailEntity;
                //    }
                //    else if (Item.TRANSACTIONPAYMENTMODE == 2 || Item.TRANSACTIONPAYMENTMODE == 3 || Item.TRANSACTIONPAYMENTMODE == 4)
                //    {



                //        var BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.EFMATCHDETID == Item.CASHBOOKID && x.STATUS == Item.STATUS).ToList();

                //        if (BankStatementList != null)
                //        {
                //            foreach (var item in BankStatementList)
                //            {
                //                if (Item.AMOUNT > 0)
                //                {
                //                    statementDetailEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT + "," + item.CREDITAMOUNT.ToString();
                //                }
                //                else
                //                {
                //                    statementDetailEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT + "," + item.DEBITAMOUNT.ToString();
                //                }

                //                statementDetailEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO + "," + item.DOCUMENTNO;
                //                statementDetailEntity.BSREMARK = statementDetailEntity.BSREMARK + "," + item.REMARKS01;
                //                statementDetailEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE + "," + item.TRANSACTIONDATE.Value.ToShortDateString();

                //            }
                //            statementDetailEntity.BSAMOUNT = statementDetailEntity.BSAMOUNT.TrimStart(',');
                //            statementDetailEntity.BSDOCUMENTNO = statementDetailEntity.BSDOCUMENTNO.TrimStart(',');
                //            statementDetailEntity.BSREMARK = statementDetailEntity.BSREMARK.TrimStart(',');
                //            statementDetailEntity.BSTRANSACTIONDATE = statementDetailEntity.BSTRANSACTIONDATE.TrimStart(',');
                //            return statementDetailEntity;
                //        }

                //    }



                //}
                //return statementDetailEntity;
            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "TransactionMatchingCtrlLogic", "GetPOIBSDetail");
                return statementDetailEntity;
            }
        }


        public ReconcileHistoryEntity GetReconGlHistoryByDetailId(int Id)
        {
            var ReconcileGLHistory = new TBL_RECONCILEGLHISTORY();
            var reconcileHistoryEntity = new ReconcileHistoryEntity();
            try
            {
                ReconcileGLHistory = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == Id);

                if (ReconcileGLHistory != null)
                {
                    if (ReconcileGLHistory.AMOUNT != null)
                    {
                        reconcileHistoryEntity.NEWAMOUNT = Convert.ToDecimal(ReconcileGLHistory.AMOUNT);
                    }
                    reconcileHistoryEntity.NEWTRANSACTIONDATE = Convert.ToDateTime(ReconcileGLHistory.TRANSACTIONDATE);
                    reconcileHistoryEntity.NEWREMARK = ReconcileGLHistory.NOTE;
                    reconcileHistoryEntity.SelectedTransBank = ReconcileGLHistory.TBL_BANKMASTER;
                    reconcileHistoryEntity.SelectedReason = ReconcileGLHistory.TBL_UNDERREMITANCEREASON;
                    if (ReconcileGLHistory.UNDERREMITANCESTATUS == 0)
                    {
                        reconcileHistoryEntity.NEWUNDERREMITANCESTATUS = false;
                    }
                    else
                    {
                        reconcileHistoryEntity.NEWUNDERREMITANCESTATUS = true;
                    }
                    if (ReconcileGLHistory.CCOFFLINESTATUS == 0)
                    {
                        reconcileHistoryEntity.NEWCCOFFLINESTATUS = false;
                    }
                    else
                    {
                        reconcileHistoryEntity.NEWCCOFFLINESTATUS = true;

                    }
                    if (ReconcileGLHistory.MANUALPUNCHSTATUS == 0)
                    {
                        reconcileHistoryEntity.NEWMNUALPUNCHSTATUS = false;
                    }
                    else
                    {
                        reconcileHistoryEntity.NEWMNUALPUNCHSTATUS = true;

                    }


                    reconcileHistoryEntity.NEWDOCUMENTNO = ReconcileGLHistory.DOCUMENTNO;
                    reconcileHistoryEntity.NEWREASONID = Convert.ToInt32(ReconcileGLHistory.REASONID);

                    if (ReconcileGLHistory.ISSUEDCHEQUESTATUS == 0)
                    {
                        reconcileHistoryEntity.NEWISSUEDCHEQUESTATUS = false;
                    }
                    else
                    {
                        reconcileHistoryEntity.NEWISSUEDCHEQUESTATUS = true;
                    }
                    if (ReconcileGLHistory.HEADOFFICEDEPOSITSTATUS == 0)
                    {
                        reconcileHistoryEntity.NEWHEADOFFICEDEPOSITSTATUS = false;
                    }
                    else
                    {
                        reconcileHistoryEntity.NEWHEADOFFICEDEPOSITSTATUS = true;
                    }

                    reconcileHistoryEntity.NEWCOMMENT = ReconcileGLHistory.NOTE;



                }
                return reconcileHistoryEntity;
            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "TransactionMatchingCtrlLogic", "GetReconGlHistoryByDetailId");
                return reconcileHistoryEntity;
            }
        }


        public struct TransactionMatchingEntity
        {
            public int ReconcileGLId { get; set; }
            public string DOCUMENTNO { get; set; }
            public string VOUCHERNO { get; set; }
            public string CBREMARK { get; set; }

            public string CustomerNo { get; set; }

            public string NEWDOCUMENTNO { get; set; }
            public string BSDOCUMENTNO { get; set; }
            public decimal AMOUNT { get; set; }
            public decimal NEWAMOUNT { get; set; }
            public string BSAMOUNT { get; set; }
            public string MATCHEDSTATUS { get; set; }
            public string BANKNAME { get; set; }
            public int BANKID { get; set; }
            public string REMARK { get; set; }
            public string BSREMARK { get; set; }
            public string NEWREMARK { get; set; }
            public bool IsSelected { get; set; }
            public bool UNDERREMITANCESTATUS { get; set; }
            public List<TBL_BANKMASTER> TRANSACTIONBANKList { get; set; }
            public TBL_BANKMASTER SelectedTransBank { get; set; }
            public List<TBL_UNDERREMITANCEREASON> REASONList { get; set; }
            public TBL_UNDERREMITANCEREASON SelectedReason { get; set; }
            public int REASONID { get; set; }
            public int TRANSACTIONPAYMENTMODE { get; set; }
            public bool MNUALPUNCHSTATUS { get; set; }
            public bool CCOFFLINESTATUS { get; set; }
            public string ACCOUNTTYPE { get; set; }
            public bool ISSUEDCHEQUESTATUS { get; set; }
            public bool HEADOFFICEDEPOSITSTATUS { get; set; }
            public DateTime TRANSACTIONMATCHEDDATE { get; set; }
            public int STATUS { get; set; }
            public List<TBL_SITEMASTER> SITEList { get; set; }
            //public int SITEID { get; set; }
            //public int TRANSACTIONBANKID { get; set; }
            public string SITENAME { get; set; }
            public int SITEID { get; set; }

            public int StatementID { get; set; }
            public string TRANSACTIONDATE { get; set; }
            public string BSTRANSACTIONDATE { get; set; }
            public List<ImageModelEntity> ImageList { get; set; }
            public string VoucherType { get; set; }
            public string ReferenceNo { get; set; }
            public bool Success { get; set; }
        }

        public struct StatementDetailEntity
        {
            public string BSDOCUMENTNO { get; set; }
            public string BSAMOUNT { get; set; }
            public string BSTRANSACTIONDATE { get; set; }
            public string BSREMARK { get; set; }
        }

        //public struct StatementDetailEntity
        //{
        //    public string BSDOCUMENTNO { get; set; }
        //    public decimal BSAMOUNT { get; set; }
        //    public DateTime BSTRANSACTIONDATE { get; set; }
        //    public string BSREMARK { get; set; }
        //}

        public struct ImageModelEntity
        {
            public string Image { get; set; }
            public int ReconDedailId { get; set; }
        }

        public struct SuggestedTransEntity
        {
            public string DOCUMENTNO { get; set; }
            public decimal AMOUNT { get; set; }
            public string DocumentType { get; set; }
            public string BankName { get; set; }
            public string Branch { get; set; }
            public string AuthCode { get; set; }
            public TBL_BANKMASTER SelectedBank { get; set; }
            public DateTime TransactionDate { get; set; }
            public int rawIndex { get; set; }

            public int StatementiD { get; set; }
        }

        public struct ReconcileHistoryEntity
        {

            public decimal NEWAMOUNT { get; set; }
            public DateTime NEWTRANSACTIONDATE { get; set; }
            public string NEWREMARK { get; set; }
            public bool NEWUNDERREMITANCESTATUS { get; set; }
            public bool NEWMNUALPUNCHSTATUS { get; set; }
            public bool NEWCCOFFLINESTATUS { get; set; }
            public string NEWDOCUMENTNO { get; set; }
            public int NEWREASONID { get; set; }
            public bool NEWISSUEDCHEQUESTATUS { get; set; }
            public bool NEWHEADOFFICEDEPOSITSTATUS { get; set; }
            public string NEWCOMMENT { get; set; }

            public TBL_BANKMASTER SelectedTransBank { get; set; }
            public TBL_UNDERREMITANCEREASON SelectedReason { get; set; }

        }
        public struct ManualProcessEntity
        {
            public int ManualStatus { get; set; }
            public int SataementId { get; set; }
            public string StatementType { get; set; }
            public int changeBankId { get; set; }
        }


    }
}

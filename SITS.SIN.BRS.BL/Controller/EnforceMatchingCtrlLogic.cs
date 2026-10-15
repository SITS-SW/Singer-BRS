using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class EnforceMatchingCtrlLogic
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "EnforceMatchingCtrlLogic", "GetActiveBankMaster");
                return BankList;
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

        public List<TransactionRecGLEntity> RetrieveGLTransActions(int BankId, int ModeId, string StartDate, string EndDate, string currentUser, string currentLocation, string employeeType)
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
                        var RecGlList = new List<TBL_RECONCILEGLDETAIL>();
                        var BankStatementList = new List<TBL_BSUPLOADDETAIL>();
                        var CCDetailList = new List<TBL_MSUPLOADDETAIL>();
                        stDate = Convert.ToDateTime(StartDate);
                        endDate = Convert.ToDateTime(EndDate);
                        if (employeeType == "Finance")
                        {
                            RecGlList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONBANKID == BankId && x.TRANSACTIONPAYMENTMODE == ModeId && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 145 || x.STATUS == 325 || x.STATUS == 525)) || (x.ACCOUNTTYPE =="Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 145 || x.STATUS == 325 || x.STATUS == 525 || x.STATUS == 290)))).ToList();
                        }
                        else if (employeeType == "Admin")
                        {
                            if (ModeId == 1)
                            {
                                RecGlList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONBANKID == BankId && x.TRANSACTIONPAYMENTMODE == 1 && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 145 || x.STATUS == 325 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 145 || x.STATUS == 325 || x.STATUS == 525 || x.STATUS == 290)))).ToList();
                            }
                            else
                            {
                                RecGlList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONPAYMENTMODE == 2 || x.TRANSACTIONPAYMENTMODE == 3 || x.TRANSACTIONPAYMENTMODE == 4) && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && ((x.RESSTATUS == 1 && x.RESERVEDBY.Trim() == currentUser.Trim()) || x.RESSTATUS != 1) && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 145 || x.STATUS == 325 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 145 || x.STATUS == 325 || x.STATUS == 525 || x.STATUS == 290)))).ToList();
                            }
                          
                        }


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
                                item.RESERVEDBY = currentUser;
                                item.RESSTATUS = 1;
                            }
                            sBRSEntities.SaveChanges();
                            transaction.Commit();
                        }
                        return TransactionRecGLEntityList;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "EnforceMatchingCtrlLogic", "ReserveTransActions-Transaction");
                        transaction.Rollback();
                        return TransactionRecGLEntityList;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "EnforceMatchingCtrlLogic", "ReserveTransActions");
                return TransactionRecGLEntityList;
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

        public List<TransactionStatementEntity> RetrieveSTMTTransActions(int BankId, int ModeId, string StartDate, string EndDate, string currentUser, string currentLocation, string employeeType)
        {
            var TransactionStatementEntityList = new List<TransactionStatementEntity>();

            try
            {
                DateTime stDate;
                DateTime endDate;
                var BankStatementList = new List<TBL_BSUPLOADDETAIL>();
                var CCDetailList = new List<TBL_MSUPLOADDETAIL>();
                stDate = Convert.ToDateTime(StartDate);
                endDate = Convert.ToDateTime(EndDate);
                var bankId = Convert.ToDecimal(BankId);
                if (employeeType == "Finance")
                {
                    var paymentMode = sBRSEntities.TBL_PAYMENTMODE.FirstOrDefault(x => x.ID == ModeId).NAME;
                    if (paymentMode == "Credit Card")
                    {
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == bankId && (x.POSTDATE <= endDate && x.POSTDATE >= stDate) && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 145 || x.STATUS == 325 || x.STATUS == 525)).ToList();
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
                                StatementItem.Status =Convert.ToInt32(item.STATUS);
                                StatementItem.StatementType = "CC";
                                TransactionStatementEntityList.Add(StatementItem);
                            }
                        }
                    }
                    else
                    {
                        BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankId && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 320 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 795 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 145 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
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
                else if (employeeType == "Admin")
                {
                 
                    if (ModeId == 1)
                    {
                        CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == bankId && (x.POSTDATE <= endDate && x.POSTDATE >= stDate) && (x.STATUS == 0 || x.STATUS == 60 || x.STATUS == 315 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 145 || x.STATUS == 325 || x.STATUS == 525)).ToList();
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
                        BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankId && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 320 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 795 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 145 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010)).ToList();
                        if (BankStatementList.Count > 0)
                        {
                            foreach (var item in BankStatementList)
                            {
                                var StatementItem = new TransactionStatementEntity();
                                StatementItem.ID = Convert.ToInt32(item.ID);
                                StatementItem.TransactionDate =item.TRANSACTIONDATE.ToString();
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

                return TransactionStatementEntityList;


            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "EnforceMatchingCtrlLogic", "RetrieveSTMTTransActions");
                return TransactionStatementEntityList;
            }
        }
        public bool ProcessTransActions(List<TransactionRecGLEntity> GLTransactioList, List<TransactionStatementEntity> STMTTransactioList, int BankId, int PaymetMode, string MatchedType, decimal ChgangeAmount,string Remarks,string StartDate,string EndDate, string currentUser, string currentLocation, string employeeType)
        {
            bool IsSave = true;
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        int status = 0;
                        if (MatchedType=="MM")
                        {
                            status = 2000;
                        }
                        else
                        {
                            status = 2005;
                        }
                        DateTime stDate = Convert.ToDateTime(StartDate);
                        DateTime endDate = Convert.ToDateTime(EndDate);
                        DateTime GLMaxDate =Convert.ToDateTime( GLTransactioList.Max(x => Convert.ToDateTime( x.TransactionDate)));
                        DateTime STMTMaxDate = Convert.ToDateTime( STMTTransactioList.Max(x => Convert.ToDateTime(x.TransactionDate)));

                        if (GLMaxDate > STMTMaxDate)
                        {
                            endDate = GLMaxDate;                        }
                        else
                        {
                            endDate = STMTMaxDate;
                        }
                        var tBL_ENFORCEMATCHDETAIL = new TBL_ENFORCEMATCHDETAIL();
                        if (GLTransactioList.Count>0 && STMTTransactioList.Count>0)
                        {
                             tBL_ENFORCEMATCHDETAIL = new TBL_ENFORCEMATCHDETAIL { BANKMASTERID = BankId, PAYMENTMODE = PaymetMode, MATCHEDTYPE=MatchedType,CHANGEAMOUNT=ChgangeAmount,REMARK=Remarks,FROMDATE=stDate,TODATE=endDate,STATUS= status, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                            sBRSEntities.TBL_ENFORCEMATCHDETAIL.Add(tBL_ENFORCEMATCHDETAIL);
                            sBRSEntities.SaveChanges();
                        }
                        foreach (var item in GLTransactioList)
                        {
                            var recGlDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x=> x.ID == item.ID && ((x.ACCOUNTTYPE == "Credit" && x.TRS_FRZ_ID == 1 && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 145 || x.STATUS == 325 || x.STATUS == 525)) || (x.ACCOUNTTYPE == "Debit" && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 145 || x.STATUS == 325 || x.STATUS == 525 || x.STATUS == 290))));
                            if (recGlDetail != null)
                            {
                                recGlDetail.STATUS = status;
                                recGlDetail.MODIFIEDBY = currentUser;
                                recGlDetail.MODIFIEDDATETIME = DateTime.Now;
                                recGlDetail.MODIFIEDLOCATION = currentLocation;
                                recGlDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                recGlDetail.EFMATCHDETID = tBL_ENFORCEMATCHDETAIL.ID;
                            }
                            else
                            {
                                IsSave = false;
                                break;
                            }

                            var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY();
                            var CashBookDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(recGlDetail.CASHBOOKID);
                            if (CashBookDetail != null)
                            {
                                CashBookDetail.STATUS = status;
                            }
                            var recHistory = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x=> x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == recGlDetail.ID);
                            if (recHistory != null)
                            {
                                recHistory.ISACTIVE = 0;
                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = recGlDetail.ID, DOCUMENTNO = recHistory.DOCUMENTNO, AMOUNT = recHistory.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = recHistory.UNDERREMITANCESTATUS, TRANSACTIONBANKID = recHistory.TRANSACTIONBANKID, REASONID = recHistory.REASONID, TRANSACTIONPAYMENTMODE = recHistory.TRANSACTIONPAYMENTMODE.ToString(), MANUALPUNCHSTATUS = recHistory.MANUALPUNCHSTATUS, CCOFFLINESTATUS = recHistory.CCOFFLINESTATUS, ACCOUNTTYPE = recHistory.ACCOUNTTYPE, ISSUEDCHEQUESTATUS = recHistory.ISSUEDCHEQUESTATUS, HEADOFFICEDEPOSITSTATUS = recHistory.HEADOFFICEDEPOSITSTATUS, NOTE = Remarks, STATUS = status, TRANSACTIONDATE = recHistory.TRANSACTIONDATE, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                            }
                            else
                            {
                                tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = recGlDetail.ID, DOCUMENTNO = recGlDetail.DOCUMENTNO, AMOUNT = recGlDetail.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = recGlDetail.UNDERREMITANCESTATUS, TRANSACTIONBANKID = recGlDetail.TRANSACTIONBANKID, REASONID = recGlDetail.REASONID, TRANSACTIONPAYMENTMODE = recGlDetail.TRANSACTIONPAYMENTMODE.ToString(), MANUALPUNCHSTATUS = recGlDetail.MNUALPUNCHSTATUS, CCOFFLINESTATUS = recGlDetail.CCOFFLINESTATUS, ACCOUNTTYPE = recGlDetail.ACCOUNTTYPE, ISSUEDCHEQUESTATUS = recGlDetail.ISSUEDCHEQUESTATUS, HEADOFFICEDEPOSITSTATUS = recGlDetail.HEADOFFICEDEPOSITSTATUS, NOTE = Remarks, STATUS = status, TRANSACTIONDATE = recGlDetail.TRANSACTIONDATE, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                            }
                           
                           
                            sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                            sBRSEntities.SaveChanges();
                        }
                        if (IsSave == true)
                        {
                            foreach (var STitem in STMTTransactioList)
                            {
                                if (STitem.StatementType == "BS")
                                {
                                    var bsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ID == STitem.ID && x.STATUS == 0);
                                    if (bsDetail != null)
                                    {
                                        bsDetail.STATUS = status;
                                        bsDetail.EFMATCHDETID = tBL_ENFORCEMATCHDETAIL.ID;
                                        bsDetail.MODIFIEDBY = currentUser;
                                        bsDetail.MODIFIEDDATETIME = DateTime.Now;
                                        bsDetail.MODIFIEDLOCATION = currentLocation;
                                    }
                                    else
                                    {
                                        IsSave = false;
                                        break;
                                    }

                                }
                                else if (STitem.StatementType == "CC")
                                {

                                    var ccDetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == STitem.ID && x.STATUS == 0);
                                    if (ccDetail != null)
                                    {
                                        ccDetail.STATUS = status;
                                        ccDetail.EFMATCHDETID = tBL_ENFORCEMATCHDETAIL.ID;
                                        ccDetail.MODIFIEDBY = currentUser;
                                        ccDetail.MODIFIEDDATETIME = DateTime.Now;
                                        ccDetail.MODIFIEDLOCATION = currentLocation;
                                    }
                                    else
                                    {
                                        IsSave = false;
                                        break;
                                    }


                                }
                            }
                        }
                        else
                        {
                            IsSave = false;
                        }
                        if (IsSave == false)
                        {
                            transaction.Rollback();
                            return IsSave;
                        }
                        else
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
                            transaction.Commit();
                            return IsSave;
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "EnforceMatchingCtrlLogic", "ProcessTransActions-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
               
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "EnforceMatchingCtrlLogic", "ProcessTransActions");
                return false;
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
    }
}

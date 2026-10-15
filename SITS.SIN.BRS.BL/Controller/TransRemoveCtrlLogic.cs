using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class TransRemoveCtrlLogic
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransRemoveCtrlLogic", "GetActiveBankMaster");
                return BankList;
            }
        }
        public List<TBL_RSLPERIODMASTER> GetActiveRslByTypeBank(int SourceId,int BankId)
        {

           
          
           

            var tBL_RSLPERIODMASTERList = new List<TBL_RSLPERIODMASTER>();
            var tBL_RSLPERIODMASTERListRet = new List<TBL_RSLPERIODMASTER>();
            var sts = "300";
            try
            {
                if (SourceId == 1 && BankId != 0)
                {
                    var BalanceTaly= sBRSEntities.TBL_BALANCETALLY.Where(x => x.STATEMENTTYPE == "Cash Book" && x.ISACTIVE == 1 && x.BANKMASTERID == BankId).FirstOrDefault();

                    if (BalanceTaly != null)
                    {
                        var maxItem = sBRSEntities.TBL_BALANCETALLY.Where(x => x.STATEMENTTYPE == "Cash Book" && x.ISACTIVE == 1 && x.BANKMASTERID == BankId).Max(x=>x.ID);
                        var MaxBL = sBRSEntities.TBL_BALANCETALLY.Find(maxItem);
                        var maxYear = MaxBL.YEAR;
                        var maxMonth = MaxBL.MONTH;
                        var maxYear1 = maxYear + 1;
                        tBL_RSLPERIODMASTERList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1 && ((x.ENDDATE.Value.Year >= maxYear && x.ENDDATE.Value.Month > maxMonth) || x.ENDDATE.Value.Year >= maxYear1)).ToList();
                        tBL_RSLPERIODMASTERListRet = tBL_RSLPERIODMASTERList.OrderByDescending(x => x.STARTDATE).ToList();
                    }
                    else
                    {
                        tBL_RSLPERIODMASTERList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1).ToList();
                        tBL_RSLPERIODMASTERListRet = tBL_RSLPERIODMASTERList.OrderByDescending(x => x.STARTDATE).ToList();
                    }
                   
                }
                else if (SourceId == 2 && BankId != 0)
                {
                    var BalanceTaly = sBRSEntities.TBL_BALANCETALLY.Where(x => x.STATEMENTTYPE == "Bank Statement" && x.ISACTIVE == 1 && x.BANKMASTERID == BankId).FirstOrDefault();

                    if (BalanceTaly != null)
                    {
                        var maxItem = sBRSEntities.TBL_BALANCETALLY.Where(x => x.STATEMENTTYPE == "Bank Statement" && x.ISACTIVE == 1 && x.BANKMASTERID == BankId).Max(x => x.ID);
                        var MaxBL = sBRSEntities.TBL_BALANCETALLY.Find(maxItem);
                        var maxYear = MaxBL.YEAR;
                        var maxMonth = MaxBL.MONTH;
                        var maxYear1 = maxYear + 1;
                        tBL_RSLPERIODMASTERList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1 && ((x.ENDDATE.Value.Year >= maxYear && x.ENDDATE.Value.Month > maxMonth) || x.ENDDATE.Value.Year >= maxYear1)).ToList();
                        tBL_RSLPERIODMASTERListRet = tBL_RSLPERIODMASTERList.OrderByDescending(x => x.STARTDATE).ToList();
                    }
                }
                else if (SourceId == 3 || SourceId == 4)
                {
                    tBL_RSLPERIODMASTERList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1).ToList();
                    tBL_RSLPERIODMASTERListRet = tBL_RSLPERIODMASTERList.OrderByDescending(x => x.STARTDATE).ToList();
                }
                return tBL_RSLPERIODMASTERListRet;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransRemoveCtrlLogic", "GetActiveRslPeriodList");
                return tBL_RSLPERIODMASTERListRet;
            }
        }

        public bool ValidateTransReserve(int BankId, int RSLId)
        {


            try
            {
                var listRSL = sBRSEntities.TBL_RSLPERIODMASTER.Find(RSLId);
                DateTime fromDate = Convert.ToDateTime(listRSL.STARTDATE.ToString());
                DateTime toDate = Convert.ToDateTime(listRSL.ENDDATE.ToString());
                var tblRecSummery = sBRSEntities.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.TYPE == "ProcessInProgress" && x.SEQUENCE == 1);

                var ReservedList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.RESSTATUS == 1 && x.TRANSACTIONDATE <= toDate && x.TRANSACTIONDATE >= fromDate && x.TRANSACTIONBANKID == BankId).ToList();


                if (tblRecSummery != null || ReservedList.Count > 0)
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransRemoveCtrlLogic", "ValidateTransReserve");
                return false;
            }
        }

        public List<TransactionEntity> RetrieveTransActions(int TypeId, int BankId, int RSLId, string DocNo, string VoucherNo)
        {
            var TransactionEntityList = new List<TransactionEntity>();
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        DateTime stDate;
                        DateTime endDate;
                        var CashBookList = new List<TBL_CASHBOOK_DETAILS>();
                        var BankStatementList = new List<TBL_BSUPLOADDETAIL>();
                        var CCDetailList = new List<TBL_MSUPLOADDETAIL>();
                        var MerchantList = new List<TBL_CCSUPLOADDETAIL>();
                        var listRSL = sBRSEntities.TBL_RSLPERIODMASTER.Find(RSLId);
                        DateTime fromDate = Convert.ToDateTime(listRSL.STARTDATE.ToString());
                        DateTime toDate = Convert.ToDateTime(listRSL.ENDDATE.ToString());
                        if (TypeId == 1)
                        {
                            var bankCode = "";
                            var Glcode = "";
                            var bankMster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                            if (bankMster != null)
                            {
                                bankCode = bankMster.BANKCODE;
                                Glcode = bankMster.GLCODE;
                            }

                            if (DocNo == "" && VoucherNo == "")
                            {
                                CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.TRANSACTION_DATE <= toDate && x.TRANSACTION_DATE >= fromDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 515 || x.STATUS == 290 || x.STATUS == 790) && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == Glcode)).ToList();
                            }
                            else if (DocNo != "" && VoucherNo != "")
                            {
                                CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.TRANSACTION_DATE <= toDate && x.TRANSACTION_DATE >= fromDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 515 || x.STATUS == 290 || x.STATUS == 790) && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == Glcode) && x.DOCUMENTNO == DocNo && x.VOUCHER_NO == VoucherNo).ToList();
                            }
                            else if (DocNo != "" && VoucherNo == "")
                            {
                                CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.TRANSACTION_DATE <= toDate && x.TRANSACTION_DATE >= fromDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 515 || x.STATUS == 290 || x.STATUS == 790) && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == Glcode) && x.DOCUMENTNO == DocNo).ToList();
                            }
                            else if (DocNo == "" && VoucherNo != "")
                            {
                                CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.TRANSACTION_DATE <= toDate && x.TRANSACTION_DATE >= fromDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 515 || x.STATUS == 290 || x.STATUS == 790) && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == Glcode) && x.VOUCHER_NO == VoucherNo).ToList();
                            }

                            if (CashBookList.Count > 0)
                            {
                                foreach (var item in CashBookList)
                                {

                                    var transactionItem = new TransactionEntity();
                                    transactionItem.ID = Convert.ToInt32(item.ID);
                                    transactionItem.TransactionDate = item.TRANSACTION_DATE.ToString();
                                    transactionItem.DocumentNo = item.DOCUMENTNO;
                                    transactionItem.Amount = Convert.ToDecimal(item.AMOUNT);
                                    transactionItem.SIte = item.SITE_ID;
                                    transactionItem.Mode = item.DOCUMENT_TYPE;
                                    transactionItem.VoucherNo = item.VOUCHER_NO;
                                    TransactionEntityList.Add(transactionItem);
                                }

                            }



                        }
                        else if (TypeId == 2)
                        {
                            if (DocNo == "")
                            {
                                BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.TRANSACTIONDATE <= toDate && x.TRANSACTIONDATE >= fromDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 135 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 505 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && x.BANKMASTERID == BankId).ToList();
                            }
                            else
                            {
                                BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.TRANSACTIONDATE <= toDate && x.TRANSACTIONDATE >= fromDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 135 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 505 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && x.BANKMASTERID == BankId && x.DOCUMENTNO == DocNo).ToList();
                            }

                            if (BankStatementList.Count > 0)
                            {
                                foreach (var item in BankStatementList)
                                {


                                    var transactionItem = new TransactionEntity();
                                    transactionItem.ID = Convert.ToInt32(item.ID);
                                    transactionItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                                    transactionItem.DocumentNo = item.DOCUMENTNO;
                                    if (item.DEBITAMOUNT > 0)
                                    {
                                        transactionItem.Amount = Convert.ToDecimal(item.DEBITAMOUNT * -1);
                                    }
                                    else if (item.CREDITAMOUNT > 0)
                                    {
                                        transactionItem.Amount = Convert.ToDecimal(item.CREDITAMOUNT);
                                    }

                                    int siteId = Convert.ToInt32(item.SITE_ID);
                                    var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == siteId);

                                    if (siteMaster != null)
                                    {
                                        transactionItem.SIte = siteMaster.SITECODE;
                                    }
                                    else
                                    {
                                        transactionItem.SIte = "";
                                    }
                                    transactionItem.Mode = "BS-Cheque-WU";
                                    TransactionEntityList.Add(transactionItem);
                                }

                            }
                        }
                        else if (TypeId == 3)
                        {
                            if (DocNo == "")
                            {
                                CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.POSTDATE <= toDate && x.POSTDATE >= fromDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 135 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 505 || x.STATUS == 325 || x.STATUS == 525) && (x.MCCSTATUS == null || x.MCCSTATUS == 0 || x.MCCSTATUS == 1020 || x.MCCSTATUS == 1025) && x.BANKMASTERID == BankId).ToList();
                            }
                            else
                            {
                                CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.POSTDATE <= toDate && x.POSTDATE >= fromDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 135 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 505 || x.STATUS == 325 || x.STATUS == 525) && (x.MCCSTATUS == null || x.MCCSTATUS == 0 || x.MCCSTATUS == 1020 || x.MCCSTATUS == 1025) && x.BANKMASTERID == BankId && x.CARDSUFFIX == DocNo).ToList();
                            }

                            if (CCDetailList.Count > 0)
                            {
                                foreach (var item in CCDetailList)
                                {


                                    var transactionItem = new TransactionEntity();
                                    transactionItem.ID = Convert.ToInt32(item.ID);
                                    transactionItem.TransactionDate = item.POSTDATE.ToString();
                                    transactionItem.DocumentNo = item.CARDSUFFIX;

                                    transactionItem.Amount = Convert.ToDecimal(item.GROSSAMOUNT);

                                    var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == item.SITEID);

                                    if (siteMaster != null)
                                    {
                                        transactionItem.SIte = siteMaster.SITECODE;
                                    }
                                    else
                                    {
                                        transactionItem.SIte = "";
                                    }
                                    transactionItem.Mode = "Credit Card";
                                    TransactionEntityList.Add(transactionItem);
                                }

                            }
                        }
                        else if (TypeId == 4)
                        {

                            if (DocNo == "")
                            {
                                MerchantList = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.POSTDATE <= toDate && x.POSTDATE >= fromDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && (x.MCCSTATUS == null || x.MCCSTATUS == 0 || x.MCCSTATUS == 1020 || x.MCCSTATUS == 1025) && x.BANKMASTERID == BankId).ToList();
                            }
                            else
                            {
                                MerchantList = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.POSTDATE <= toDate && x.POSTDATE >= fromDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && (x.MCCSTATUS == null || x.MCCSTATUS == 0 || x.MCCSTATUS == 1020 || x.MCCSTATUS == 1025) && x.BANKMASTERID == BankId && x.MERCHANTID == DocNo).ToList();
                            }

                            if (MerchantList.Count > 0)
                            {
                                foreach (var item in MerchantList)
                                {


                                    var transactionItem = new TransactionEntity();
                                    transactionItem.ID = Convert.ToInt32(item.ID);
                                    transactionItem.TransactionDate = item.POSTDATE.ToString();
                                    transactionItem.DocumentNo = item.MERCHANTID;

                                    if (item.DEBITAMOUNT > 0)
                                    {
                                        transactionItem.Amount = Convert.ToDecimal(item.DEBITAMOUNT * -1);
                                    }
                                    else if (item.CREDITAMOUNT > 0)
                                    {
                                        transactionItem.Amount = Convert.ToDecimal(item.CREDITAMOUNT);
                                    }


                                    transactionItem.SIte = "";

                                    transactionItem.Mode = "Merchant Statement";
                                    TransactionEntityList.Add(transactionItem);
                                }

                            }
                        }



                        return TransactionEntityList;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransRemoveCtrlLogic", "RetrieveTransActions-Transaction");
                        transaction.Rollback();
                        return TransactionEntityList;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "TransRemoveCtrlLogic", "RetrieveTransActions");
                return TransactionEntityList;
            }
        }




        public bool UpdateTransRemove(List<SelectedDetailEntity> FiteredIdList, int TypeId, int BankId, int RSLId, string DocNo, string VoucherNo, string Remarks, string currentUser, string currentLocation, string employeeType)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        var status = "Pending";
                        if (TypeId == 1)
                        {
                            if (FiteredIdList.Count > 0)
                            {
                                var tBL_TRANSREMAPPROVAL = new TBL_TRANSREMAPPROVAL { BANKMASTERID = BankId, RSLPERIODID = RSLId, SOURCE = "Cash Book", DOCUMENTNO = DocNo, VOUCHERNO = VoucherNo, REMOVALNOTE = Remarks, APPROVALSTATUS = status, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };

                                sBRSEntities.TBL_TRANSREMAPPROVAL.Add(tBL_TRANSREMAPPROVAL);
                                sBRSEntities.SaveChanges();

                                foreach (var item in FiteredIdList)
                                {
                                    var cashBookItem = sBRSEntities.TBL_CASHBOOK_DETAILS.FirstOrDefault(x => x.ID == item.ItemId && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 515 || x.STATUS == 290 || x.STATUS == 790));

                                    if (cashBookItem != null)
                                    {
                                        var recitem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == cashBookItem.ID);
                                        if (recitem != null)
                                        {
                                            recitem.ISDELETE = 1;
                                        }
                                        cashBookItem.ISDELETE = 1;
                                        cashBookItem.APPROVEID = tBL_TRANSREMAPPROVAL.ID;
                                        sBRSEntities.SaveChanges();
                                    }



                                }

                            }
                        }
                        else if (TypeId == 2)
                        {
                            if (FiteredIdList.Count > 0)
                            {
                                var tBL_TRANSREMAPPROVAL = new TBL_TRANSREMAPPROVAL { BANKMASTERID = BankId, RSLPERIODID = RSLId, SOURCE = "Bank Statement", DOCUMENTNO = DocNo, VOUCHERNO = VoucherNo, REMOVALNOTE = Remarks, APPROVALSTATUS = status, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };

                                sBRSEntities.TBL_TRANSREMAPPROVAL.Add(tBL_TRANSREMAPPROVAL);
                                sBRSEntities.SaveChanges();

                                foreach (var item in FiteredIdList)
                                {
                                    var BsItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.ItemId && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 135 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 505 || x.STATUS == 325 || x.STATUS == 525) && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));

                                    if (BsItem != null)
                                    {
                                        BsItem.ISDELETE = 1;
                                        BsItem.APPROVEID = tBL_TRANSREMAPPROVAL.ID;
                                        sBRSEntities.SaveChanges();
                                    }
                                }

                            }
                        }
                        else if (TypeId == 3)
                        {

                            var tBL_TRANSREMAPPROVAL = new TBL_TRANSREMAPPROVAL { BANKMASTERID = BankId, RSLPERIODID = RSLId, SOURCE = "CC Statement", DOCUMENTNO = DocNo, VOUCHERNO = VoucherNo, REMOVALNOTE = Remarks, APPROVALSTATUS = status, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };

                            sBRSEntities.TBL_TRANSREMAPPROVAL.Add(tBL_TRANSREMAPPROVAL);
                            sBRSEntities.SaveChanges();

                            foreach (var item in FiteredIdList)
                            {
                                var MsItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.ItemId && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 135 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 615 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 290 || x.STATUS == 295 || x.STATUS == 795 || x.STATUS == 505 || x.STATUS == 325 || x.STATUS == 525) && (x.MCCSTATUS == null || x.MCCSTATUS == 0 || x.MCCSTATUS == 1020 || x.MCCSTATUS == 1025));

                                if (MsItem != null)
                                {
                                    MsItem.ISDELETE = 1;
                                    MsItem.APPROVEID = tBL_TRANSREMAPPROVAL.ID;
                                    sBRSEntities.SaveChanges();
                                }
                            }

                        }
                        else if (TypeId == 4)
                        {
                            var tBL_TRANSREMAPPROVAL = new TBL_TRANSREMAPPROVAL { BANKMASTERID = BankId, RSLPERIODID = RSLId, SOURCE = "Merchant Statement", DOCUMENTNO = DocNo, VOUCHERNO = VoucherNo, REMOVALNOTE = Remarks, APPROVALSTATUS = status, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };

                            sBRSEntities.TBL_TRANSREMAPPROVAL.Add(tBL_TRANSREMAPPROVAL);
                            sBRSEntities.SaveChanges();

                            foreach (var item in FiteredIdList)
                            {
                                var CCItem = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.ItemId && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && (x.MCCSTATUS == null || x.MCCSTATUS == 0 || x.MCCSTATUS == 1020 || x.MCCSTATUS == 1025));

                                if (CCItem != null)
                                {
                                    var BMCCItem = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.FirstOrDefault(x => x.MARCHANTSTATEMENTID == CCItem.ID);
                                    if (BMCCItem != null)
                                    {
                                        BMCCItem.ISDELETE = 1;
                                    }

                                    var MMCCItem = sBRSEntities.TBL_MERCHANTCCSTATEMENT.FirstOrDefault(x => x.CCUPLOADDETAILID == CCItem.ID);
                                    if (MMCCItem != null)
                                    {
                                        MMCCItem.ISDELETE = 1;
                                    }
                                    CCItem.ISDELETE = 1;
                                    CCItem.APPROVEID = tBL_TRANSREMAPPROVAL.ID;
                                    sBRSEntities.SaveChanges();
                                }



                            }

                        }

                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransRemoveCtrlLogic", "UpdateTransRemove-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransRemoveCtrlLogic", "UpdateTransRemove");
                return false;
            }
        }

        public struct SelectedDetailEntity
        {
            public int ItemId { get; set; }
        }
        public struct TransactionEntity
        {
            public int ID { get; set; }
            public bool IsSelected { get; set; }
            public string TransactionDate { get; set; }
            public string DocumentNo { get; set; }
            public decimal Amount { get; set; }
            public string SIte { get; set; }
            public string Bank { get; set; }
            public string Mode { get; set; }
            public int Status { get; set; }
            public string VoucherNo { get; set; }
        }
    }
}

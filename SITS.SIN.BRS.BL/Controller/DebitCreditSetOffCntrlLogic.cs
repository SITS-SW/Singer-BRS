using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class DebitCreditSetOffCntrlLogic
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "DebitCreditSetOffCntrlLogic", "GetActiveBankMaster");
                return BankList;
            }
        }



        public List<TransactionRecGLEntity> RetrieveGLTransActions(int BankId, int TypeId, string DocumentNo, string StartDate, string EndDate)
        {
            var TransactionRecGLEntityList = new List<TransactionRecGLEntity>();
            try
            {


                DateTime stDate;
                DateTime endDate;
                var RecGlList = new List<TBL_CASHBOOK_DETAILS>();
                var BankStatementList = new List<TBL_BSUPLOADDETAIL>();
                var MSDetailList = new List<TBL_MSUPLOADDETAIL>();
                var CCDetailList = new List<TBL_CCSUPLOADDETAIL>();
                stDate = Convert.ToDateTime(StartDate);
                endDate = Convert.ToDateTime(EndDate);
                var bankCode = "";
                var Glcode = "";
                var bankMster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                if (bankMster != null)
                {
                    bankCode = bankMster.BANKCODE;
                    Glcode = bankMster.GLCODE;
                }

                if (TypeId == 1)
                {
                    RecGlList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.DOCUMENTNO == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525) && x.TRANSACTION_DATE >= stDate && x.TRANSACTION_DATE <= endDate && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == Glcode)).ToList();

                    if (RecGlList.Count > 0)
                    {
                        foreach (var item in RecGlList)
                        {
                            var cashbookItem = new TransactionRecGLEntity();
                            cashbookItem.ID = Convert.ToInt32(item.ID);
                            cashbookItem.TransactionDate = item.TRANSACTION_DATE.ToString();
                            cashbookItem.DocumentNo = item.DOCUMENTNO;
                            cashbookItem.Amount = Convert.ToDecimal(item.AMOUNT);
                            cashbookItem.Site = item.SITE_ID;
                            cashbookItem.Mode = item.DOCUMENT_TYPE;
                            cashbookItem.Status = Convert.ToInt32(item.STATUS);
                            cashbookItem.VoucherNo = item.VOUCHER_NO;
                            TransactionRecGLEntityList.Add(cashbookItem);
                        }

                    }
                }
                else if (TypeId == 2)
                {
                    BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.DOCUMENTNO == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && x.TRANSACTIONDATE >= stDate && x.TRANSACTIONDATE <= endDate && x.BANKMASTERID == BankId).ToList();

                    if (BankStatementList.Count > 0)
                    {
                        foreach (var item in BankStatementList)
                        {
                            var BSItem = new TransactionRecGLEntity();
                            BSItem.ID = Convert.ToInt32(item.ID);
                            BSItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                            BSItem.DocumentNo = item.DOCUMENTNO;
                            if (item.DR_CR_TYPE == 1)
                            {
                                BSItem.Amount = Convert.ToDecimal(item.CREDITAMOUNT);
                            }
                            else if (item.DR_CR_TYPE == 2)
                            {
                                var drAmount = Convert.ToDecimal(item.DEBITAMOUNT);
                                BSItem.Amount = drAmount * -1;
                            }
                            if (!string.IsNullOrEmpty(item.SITE_ID))
                            {
                                var siteId = Convert.ToInt32(item.SITE_ID);
                                var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == siteId);
                                if (siteMaster != null)
                                {
                                    BSItem.Site = siteMaster.NAME;
                                }
                                else
                                {
                                    BSItem.Site = "";
                                }

                            }
                            else
                            {
                                BSItem.Site = "";
                            }

                            BSItem.Mode = "";
                            BSItem.Status = Convert.ToInt32(item.STATUS);
                            BSItem.VoucherNo = "";
                            TransactionRecGLEntityList.Add(BSItem);
                        }

                    }
                }
                else if (TypeId == 3)
                {
                    MSDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.CARDSUFFIX == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 0  && x.POSTDATE >= stDate && x.POSTDATE <= endDate && x.BANKMASTERID == BankId).ToList();

                    if (MSDetailList.Count > 0)
                    {
                        foreach (var item in MSDetailList)
                        {
                            var MSItem = new TransactionRecGLEntity();
                            MSItem.ID = Convert.ToInt32(item.ID);
                            MSItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                            MSItem.DocumentNo = item.CARDSUFFIX;
                            MSItem.Amount = Convert.ToDecimal(item.GROSSAMOUNT);

                            var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == item.SITEID);
                            if (siteMaster != null)
                            {
                                MSItem.Site = siteMaster.NAME;
                            }
                            else
                            {
                                MSItem.Site = "";
                            }


                            MSItem.Mode = "";
                            MSItem.Status = Convert.ToInt32(item.STATUS);
                            MSItem.VoucherNo = "";
                            TransactionRecGLEntityList.Add(MSItem);
                        }

                    }
                }
                else if (TypeId == 4)
                {
                    CCDetailList = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.MERCHANTID == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && (x.MCCSTATUS == null || x.MCCSTATUS == 0 || x.MCCSTATUS == 1020 || x.MCCSTATUS == 1025) && x.POSTDATE >= stDate && x.POSTDATE <= endDate && x.BANKMASTERID == BankId).ToList();

                    if (CCDetailList.Count > 0)
                    {
                        foreach (var item in CCDetailList)
                        {
                            var CCItem = new TransactionRecGLEntity();
                            CCItem.ID = Convert.ToInt32(item.ID);
                            CCItem.TransactionDate = item.POSTDATE.ToString();
                            CCItem.DocumentNo = item.MERCHANTID;
                            if (item.DR_CR_TYPE == 1)
                            {
                                CCItem.Amount = Convert.ToDecimal(item.CREDITAMOUNT);
                            }
                            else if (item.DR_CR_TYPE == 2)
                            {
                                var drAmount = Convert.ToDecimal(item.DEBITAMOUNT);
                                CCItem.Amount = drAmount * -1;
                            }

                            CCItem.Site = "";
                            CCItem.Mode = "";
                            CCItem.Status = Convert.ToInt32(item.STATUS);
                            CCItem.VoucherNo = "";
                            TransactionRecGLEntityList.Add(CCItem);
                        }

                    }
                }


                return TransactionRecGLEntityList;


            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "DebitCreditSetOffCntrlLogic", "ReserveTransActions");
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "DebitCreditSetOffCntrlLogic", "ClearReservation");
                return false;
            }
            return true;
        }


        public bool ProcessTransActions(int TypeId,List<TransactionRecGLEntity> GLTransactioList)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (TypeId == 1)
                        {

                            if (GLTransactioList.Count > 0)
                            {
                                var negativeItemList = GLTransactioList.Where(x => x.Amount < 0).ToList();
                                foreach (var item in GLTransactioList)
                                {
                                    if (item.Amount > 0)
                                    {
                                        var recGlDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);
                                        var negAmount = item.Amount * -1;
                                      
                                        var FilteredItemList = negativeItemList.FirstOrDefault(x => x.Amount == negAmount); 
                                        if (FilteredItemList.ID != 0)
                                        {

                                            var itemToRemove = negativeItemList.Single(r => r.ID == FilteredItemList.ID);
                                            negativeItemList.Remove(itemToRemove);
                                            var cbItem = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.ID);
                                            if (recGlDetail != null)
                                            {
                                                recGlDetail.STATUS = 401;
                                                cbItem = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.ID);
                                                cbItem.STATUS = 401;
                                            }
                                            else
                                            {
                                                cbItem.STATUS = 401;
                                            }
                                            var NegItem = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(FilteredItemList.ID);
                                            var recNegGlDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == FilteredItemList.ID);
                                            if (recNegGlDetail != null)
                                            {
                                                recNegGlDetail.STATUS = 401;
                                                NegItem = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(FilteredItemList.ID);
                                                NegItem.STATUS = 401;
                                                NegItem.SETOFFID = item.ID;
                                            }
                                            else
                                            {
                                                NegItem.STATUS = 401;
                                                NegItem.SETOFFID = item.ID;
                                            }
                                        }


                                       
                                    }
                                   
                                }
                            }

                        }
                        else if (TypeId == 2)
                        {
                            if (GLTransactioList.Count > 0)
                            {
                                var negativeItemList = GLTransactioList.Where(x => x.Amount < 0).ToList();
                                foreach (var item in GLTransactioList)
                                {
                                    if (item.Amount > 0)
                                    {
                                        var negAmount = item.Amount * -1;

                                        var FilteredItemList = negativeItemList.FirstOrDefault(x => x.Amount == negAmount);
                                        if (FilteredItemList.ID != 0)
                                        {

                                            var itemToRemove = negativeItemList.Single(r => r.ID == FilteredItemList.ID);
                                            negativeItemList.Remove(itemToRemove);

                                            var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.ID);
                                            if (BsDetail != null)
                                            {
                                                BsDetail.STATUS = 402;
                                            }
                                            var NegItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(FilteredItemList.ID);
                                            if (NegItem != null)
                                            {
                                                NegItem.STATUS = 402;
                                                NegItem.SETOFFID = item.ID;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else if (TypeId == 3)
                        {
                            if (GLTransactioList.Count > 0)
                            {
                                var negativeItemList = GLTransactioList.Where(x => x.Amount < 0).ToList();
                                foreach (var item in GLTransactioList)
                                {
                                    if (item.Amount > 0)
                                    {
                                        var negAmount = item.Amount * -1;

                                        var FilteredItemList = negativeItemList.FirstOrDefault(x => x.Amount == negAmount);
                                        if (FilteredItemList.ID != 0)
                                        {

                                            var itemToRemove = negativeItemList.Single(r => r.ID == FilteredItemList.ID);
                                            negativeItemList.Remove(itemToRemove);
                                            var MSDetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.ID);
                                            if (MSDetail != null)
                                            {
                                                MSDetail.STATUS = 403;
                                            }
                                            var NegItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(FilteredItemList.ID);
                                            if (NegItem != null)
                                            {
                                                NegItem.STATUS = 403;
                                                NegItem.SETOFFID = item.ID;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else if (TypeId == 4)
                        {

                            if (GLTransactioList.Count > 0)
                            {
                                var negativeItemList = GLTransactioList.Where(x => x.Amount < 0).ToList();
                                foreach (var item in GLTransactioList)
                                {
                                    if (item.Amount > 0)
                                    {
                                        var negAmount = item.Amount * -1;

                                        var FilteredItemList = negativeItemList.FirstOrDefault(x => x.Amount == negAmount);
                                        if (FilteredItemList.ID != 0)
                                        {

                                            var itemToRemove = negativeItemList.Single(r => r.ID == FilteredItemList.ID);
                                            negativeItemList.Remove(itemToRemove);

                                            var recCCDetail = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.ID);
                                            var BMItem = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.FirstOrDefault(x => x.MARCHANTSTATEMENTID == item.ID);
                                            var MCCItem = sBRSEntities.TBL_MERCHANTCCSTATEMENT.FirstOrDefault(x => x.CCUPLOADDETAILID == item.ID);
                                            recCCDetail.STATUS = 404;
                                            recCCDetail.BMSTATUS = 404;
                                            recCCDetail.MCCSTATUS = 404;
                                            if (BMItem != null)
                                            {
                                                BMItem.STATUS = 404;
                                            }
                                            if (MCCItem != null)
                                            {
                                                MCCItem.STATUS = 404;
                                            }
                                            var NegrecCCDetail = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == FilteredItemList.ID);
                                            var NegBMItem = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.FirstOrDefault(x => x.MARCHANTSTATEMENTID == FilteredItemList.ID);
                                            var NegMCCItem = sBRSEntities.TBL_MERCHANTCCSTATEMENT.FirstOrDefault(x => x.CCUPLOADDETAILID == FilteredItemList.ID);
                                            NegrecCCDetail.STATUS = 404;
                                            NegrecCCDetail.BMSTATUS = 404;
                                            NegrecCCDetail.MCCSTATUS = 404;
                                            NegrecCCDetail.SETOFFID = item.ID;
                                            if (NegBMItem != null)
                                            {
                                                NegBMItem.STATUS = 404;
                                            }
                                            if (NegMCCItem != null)
                                            {
                                                NegMCCItem.STATUS = 404;
                                            }
                                        }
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
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "DebitCreditSetOffCntrlLogic", "ProcessTransActions-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "DebitCreditSetOffCntrlLogic", "ProcessTransActions");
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
            public string Site { get; set; }
            public string Mode { get; set; }
            public int Status { get; set; }
            public string VoucherNo { get; set; }
        }
    }
}

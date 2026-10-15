using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class EFUnmatchCtrolLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TransactionRecGLEntity> RetrieveGLTransActions(string efId)
        {
            var TransactionRecGLEntityList = new List<TransactionRecGLEntity>();
             
                    try
                    {

                        var efMatchId = Convert.ToInt32(efId);
                        var RecGlList = new List<TBL_RECONCILEGLDETAIL>();
                        var BankStatementList = new List<TBL_BSUPLOADDETAIL>();
                        var CCDetailList = new List<TBL_MSUPLOADDETAIL>();
                        RecGlList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.EFMATCHDETID == efMatchId && (x.STATUS == 2000 || x.STATUS == 2005) && x.ISACTIVE == 1).ToList();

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
                            }
                        }
                        return TransactionRecGLEntityList;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "EFUnmatchCtrolLogic", "RetrieveGLTransActions");
                        return TransactionRecGLEntityList;
                    }

                
      
        }

        public List<TransactionStatementEntity> RetrieveSTMTTransActions(string efId)
        {

            var TransactionStatementEntityList = new List<TransactionStatementEntity>();

            try
            {
               
                var paymentMode = 0;
                var BankStatementList = new List<TBL_BSUPLOADDETAIL>();
                var CCDetailList = new List<TBL_MSUPLOADDETAIL>();
                var efMatchId = Convert.ToInt32(efId);
                var efDetail = sBRSEntities.TBL_ENFORCEMATCHDETAIL.Find(efMatchId);
                if (efDetail != null)
                {
                    paymentMode = Convert.ToInt32(efDetail.PAYMENTMODE);
                }
                if (paymentMode == 1)
                {
                    CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.EFMATCHDETID == efMatchId && (x.STATUS == 2000 || x.STATUS == 2005) && x.ISACTIVE == 1).ToList();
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
                    BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.EFMATCHDETID == efMatchId && (x.STATUS == 2000 || x.STATUS == 2005) && x.ISACTIVE == 1).ToList();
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


                return TransactionStatementEntityList;


            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "EFUnmatchCtrolLogic", "RetrieveSTMTTransActions");
                return TransactionStatementEntityList;
            }
        }

        public bool ProcessUnmatch(string efId, string userId, string department, string employeeType)
        {

            try
            {

                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {

                    try
                    {

                        var paymentMode = 0;
                        var BankStatementList = new List<TBL_BSUPLOADDETAIL>();
                        var CCDetailList = new List<TBL_MSUPLOADDETAIL>();
                        var efMatchId = Convert.ToInt32(efId);
                        var efDetail = sBRSEntities.TBL_ENFORCEMATCHDETAIL.Find(efMatchId);
                        if (efDetail != null)
                        {
                            efDetail.ISACTIVE = 0;
                            paymentMode = Convert.ToInt32(efDetail.PAYMENTMODE);
                            var RecGlList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.EFMATCHDETID == efMatchId && (x.STATUS == 2000 || x.STATUS == 2005) && x.ISACTIVE == 1).ToList();

                            if (RecGlList.Count > 0)
                            {
                                foreach (var item in RecGlList)
                                {
                                    var cashbookItem = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID);
                                    if (cashbookItem != null)
                                    {
                                        cashbookItem.STATUS = 790;
                                    }
                                    item.STATUS = 790;
                                    item.EFMATCHDETID = null;
                                    item.MODIFIEDBY = userId;
                                    item.MODIFIEDLOCATION = department;
                                    item.MODIFIEDDATETIME = DateTime.Now;

                                }
                            }

                            if (paymentMode == 1)
                            {
                                CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.EFMATCHDETID == efMatchId && (x.STATUS == 2000 || x.STATUS == 2005) && x.ISACTIVE == 1).ToList();
                                if (CCDetailList.Count > 0)
                                {

                                    foreach (var item in CCDetailList)
                                    {
                                        item.STATUS = 0;
                                        item.EFMATCHDETID = null;
                                        item.MODIFIEDBY = userId;
                                        item.MODIFIEDLOCATION = department;
                                        item.MODIFIEDDATETIME = DateTime.Now;
                                    }
                                }
                            }
                            else
                            {
                                BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.EFMATCHDETID == efMatchId && (x.STATUS == 2000 || x.STATUS == 2005) && x.ISACTIVE == 1).ToList();
                                if (BankStatementList.Count > 0)
                                {
                                    foreach (var item in BankStatementList)
                                    {
                                        item.STATUS = 0;
                                        item.EFMATCHDETID = null;
                                        item.MODIFIEDBY = userId;
                                        item.MODIFIEDLOCATION = department;
                                        item.MODIFIEDDATETIME = DateTime.Now;
                                    }
                                }
                            }
                            sBRSEntities.SaveChanges();
                            transaction.Commit();
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "EFUnmatchCtrolLogic", "ProcessUnmatch-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "EFUnmatchCtrolLogic", "ProcessUnmatch");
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

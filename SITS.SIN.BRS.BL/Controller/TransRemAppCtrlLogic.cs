using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class TransRemAppCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();


        public List<TransactionApproveEntity> GetPendingApproval()
        {
            var TransactionAppEntityList = new List<TransactionApproveEntity>();
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {

                        var TransactionAppList = sBRSEntities.TBL_TRANSREMAPPROVAL.Where(x => x.ISACTIVE == 1 && x.APPROVALSTATUS == "Pending").ToList();


                        if (TransactionAppList.Count > 0)
                        {
                            foreach (var item in TransactionAppList)
                            {
                                var transactionApproveEntity = new TransactionApproveEntity();
                                transactionApproveEntity.ID = Convert.ToInt32(item.ID);
                                transactionApproveEntity.DeleteDate = item.CREATEDDATETIME.ToString();
                                transactionApproveEntity.DocNo = item.DOCUMENTNO;
                                transactionApproveEntity.VoucherNo = item.VOUCHERNO;
                                transactionApproveEntity.Source = item.SOURCE;
                                transactionApproveEntity.Status = item.APPROVALSTATUS;
                                transactionApproveEntity.BankId = Convert.ToInt32(item.BANKMASTERID);
                                transactionApproveEntity.Bank = sBRSEntities.TBL_BANKMASTER.Find(item.BANKMASTERID).NAME;
                                var rslPeriod = sBRSEntities.TBL_RSLPERIODMASTER.FirstOrDefault(x => x.ID == item.RSLPERIODID);

                                if (rslPeriod != null)
                                {
                                    transactionApproveEntity.RslPeriod = rslPeriod.STARTDATE.Value.ToShortDateString() + "-" + rslPeriod.ENDDATE.Value.ToShortDateString();
                                }
                                transactionApproveEntity.RslID = Convert.ToInt32(item.RSLPERIODID);
                                transactionApproveEntity.DeleteBy = item.CREATEDBY;
                                transactionApproveEntity.DeleteLocation = item.CREATEDLOCATION;

                                TransactionAppEntityList.Add(transactionApproveEntity);
                            }

                        }
                        return TransactionAppEntityList;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransRemAppCtrlLogic", "GetPendingApproval-Transaction");
                        transaction.Rollback();
                        return TransactionAppEntityList;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "TransRemAppCtrlLogic", "GetPendingApproval");
                return TransactionAppEntityList;
            }
        }




        public List<TransactionEntity> GetDetailList(int itemId, string Source)
        {
            var TransactionEntityList = new List<TransactionEntity>();
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {

                        var CashBookList = new List<TBL_CASHBOOK_DETAILS>();
                        var BankStatementList = new List<TBL_BSUPLOADDETAIL>();
                        var CCDetailList = new List<TBL_MSUPLOADDETAIL>();
                        var MerchantList = new List<TBL_CCSUPLOADDETAIL>();
                        if (Source == "Cash Book")
                        {

                            CashBookList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.APPROVEID == itemId).ToList();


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
                        else if (Source == "Bank Statement")
                        {

                            BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.APPROVEID == itemId).ToList();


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
                        else if (Source == "CC Statement")
                        {

                            CCDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.APPROVEID == itemId).ToList();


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
                        else if (Source == "Merchant Statement")
                        {


                            MerchantList = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.APPROVEID == itemId).ToList();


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
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransRemAppCtrlLogic", "GetDetailList-Transaction");
                        transaction.Rollback();
                        return TransactionEntityList;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "TransRemAppCtrlLogic", "GetDetailList");
                return TransactionEntityList;
            }
        }

        public bool CheckAuthorized(string currentUser, string currentLocation, string employeeType)
        {

            var isAuth = false;
            try
            {
                if (currentUser != "")
                {
                    var approver = sBRSEntities.TBL_APPROVER.FirstOrDefault(x=> x.APPROVERID.ToLower() == currentUser.ToLower());

                    if (approver != null)
                    {
                        isAuth = true;
                    }
                    else
                    {
                        isAuth = false;
                    }
                }


                return isAuth;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransRemAppCtrlLogic", "CheckAuthorized-Transaction");
                return false;
            }


        }
        public bool ApproveTransRemove(string Approval, List<TransactionApproveEntity> TransactionList, string Remarks, string currentUser, string currentLocation, string employeeType)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (Approval == "Approve")
                        {

                            if (TransactionList.Count > 0)
                            {
                                foreach (var item in TransactionList)
                                {
                                    var ApproveItem = sBRSEntities.TBL_TRANSREMAPPROVAL.Find(item.ID);
                                    ApproveItem.APPROVALSTATUS = "Approved";
                                    ApproveItem.MODIFIEDDATETIME = DateTime.Now;
                                    ApproveItem.MODIFIEDLOCATION = currentLocation;
                                    ApproveItem.MODIFIEDBY = currentUser;
                                    ApproveItem.APPROVEDBY = currentUser;
                                    ApproveItem.APPROVALNOTE = Remarks;

                                    if (item.Source == "Cash Book")
                                    {
                                        var itemList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.APPROVEID == item.ID).ToList();
                                        var TotAmount = itemList.Sum(x => x.AMOUNT);
                                        var rslPeriod = sBRSEntities.TBL_RSLPERIODMASTER.FirstOrDefault(x => x.ID == item.RslID);
                                        foreach (var CBitem in itemList)
                                        {
                                            CBitem.ISACTIVE = 0;
                                            CBitem.STATUS = 777;
                                            var RecItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == CBitem.ID);
                                            if (RecItem != null)
                                            {
                                                RecItem.ISACTIVE = 0;
                                                RecItem.STATUS = 777;
                                            }
                                        }

                                        if (rslPeriod != null)
                                        {
                                            var sMonth = rslPeriod.STARTDATE.Value.Month;
                                            var sYear = rslPeriod.STARTDATE.Value.Year;

                                            var cashbookBalItem = sBRSEntities.TBL_CASHBOOK_BALANCE.Where(x => x.YEAR == sYear && x.MONTH == sMonth && x.BANKMASTERID == item.BankId).FirstOrDefault();
                                            if (cashbookBalItem != null)
                                            {
                                                cashbookBalItem.TOTALAMOUNT = cashbookBalItem.TOTALAMOUNT - TotAmount;
                                            }
                                        }

                                    }
                                    else if (item.Source == "Bank Statement")
                                    {
                                        var itemList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.APPROVEID == item.ID).ToList();

                                        foreach (var BSitem in itemList)
                                        {
                                            BSitem.ISACTIVE = 0;
                                            BSitem.STATUS = 777;
                                        }
                                    }
                                    else if (item.Source == "CC Statement")
                                    {
                                        var itemList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.APPROVEID == item.ID).ToList();

                                        foreach (var CCitem in itemList)
                                        {
                                            CCitem.ISACTIVE = 0;
                                            CCitem.STATUS = 777;
                                        }
                                    }
                                    else if (item.Source == "Merchant Statement")
                                    {
                                        var itemList = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.APPROVEID == item.ID).ToList();

                                        foreach (var CCitem in itemList)
                                        {
                                            CCitem.ISACTIVE = 0;
                                            CCitem.STATUS = 777;
                                            var BMCCItem = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.FirstOrDefault(x => x.MARCHANTSTATEMENTID == CCitem.ID);
                                            if (BMCCItem != null)
                                            {
                                                BMCCItem.ISACTIVE = 0;
                                                BMCCItem.STATUS = 777;
                                            }

                                            var MMCCItem = sBRSEntities.TBL_MERCHANTCCSTATEMENT.FirstOrDefault(x => x.CCUPLOADDETAILID == CCitem.ID);
                                            if (MMCCItem != null)
                                            {
                                                MMCCItem.ISACTIVE = 0;
                                                MMCCItem.STATUS = 777;
                                            }
                                        }
                                    }
                                }
                            }


                        }
                        else if (Approval == "Reject")
                        {
                            if (TransactionList.Count > 0)
                            {
                                foreach (var item in TransactionList)
                                {
                                    var ApproveItem = sBRSEntities.TBL_TRANSREMAPPROVAL.Find(item.ID);
                                    ApproveItem.APPROVALSTATUS = "Rejected";
                                    ApproveItem.MODIFIEDDATETIME = DateTime.Now;
                                    ApproveItem.MODIFIEDLOCATION = currentLocation;
                                    ApproveItem.MODIFIEDBY = currentUser;
                                    ApproveItem.APPROVEDBY = currentUser;
                                    ApproveItem.APPROVALNOTE = Remarks;

                                    if (item.Source == "Cash Book")
                                    {
                                        var itemList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.APPROVEID == item.ID).ToList();
                                        foreach (var CBitem in itemList)
                                        {
                                            CBitem.ISDELETE = 0;

                                            var RecItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == CBitem.ID);
                                            if (RecItem != null)
                                            {
                                                RecItem.ISDELETE = 0;
                                            }
                                        }
                                    }
                                    else if (item.Source == "Bank Statement")
                                    {
                                        var itemList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.APPROVEID == item.ID).ToList();

                                        foreach (var BSitem in itemList)
                                        {
                                            BSitem.ISDELETE = 0;
                                        }
                                    }
                                    else if (item.Source == "CC Statement")
                                    {
                                        var itemList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.APPROVEID == item.ID).ToList();

                                        foreach (var CCitem in itemList)
                                        {
                                            CCitem.ISDELETE = 0;
                                        }
                                    }
                                    else if (item.Source == "Merchant Statement")
                                    {
                                        var itemList = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.APPROVEID == item.ID).ToList();

                                        foreach (var CCitem in itemList)
                                        {
                                            CCitem.ISDELETE = 0;

                                            var BMCCItem = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.FirstOrDefault(x => x.MARCHANTSTATEMENTID == CCitem.ID);
                                            if (BMCCItem != null)
                                            {
                                                BMCCItem.ISDELETE = 0;
                                            }

                                            var MMCCItem = sBRSEntities.TBL_MERCHANTCCSTATEMENT.FirstOrDefault(x => x.CCUPLOADDETAILID == CCitem.ID);
                                            if (MMCCItem != null)
                                            {
                                                MMCCItem.ISDELETE = 0;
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
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransRemAppCtrlLogic", "ApproveTransRemove-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "TransRemAppCtrlLogic", "ApproveTransRemove");
                return false;
            }
        }
        public struct TransactionApproveEntity
        {
            public int ID { get; set; }
            public bool IsSelected { get; set; }
            public string DeleteDate { get; set; }
            public string Bank { get; set; }
            public int BankId { get; set; }
            public string Source { get; set; }
            public string RslPeriod { get; set; }
            public int RslID { get; set; }
            public string Status { get; set; }
            public string VoucherNo { get; set; }
            public string DocNo { get; set; }
            public string DeleteBy { get; set; }
            public string DeleteLocation { get; set; }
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

using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class UnderRemRemoveCtrlLogic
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UnderRemRemoveCtrlLogic", "GetActiveBankMaster");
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UnderRemRemoveCtrlLogic", "GetActivePaymentTypeList");
                return tBL_PAYMENTMODEList;
            }
        }

        public List<TransactionRecGLEntity> RetrieveGLTransActions(int BankId, int ModeId, string StartDate, string EndDate)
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
                        if (BankId == 0 && ModeId == 0)
                        {
                            RecGlList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && (x.STATUS==295 || x.STATUS == 795)).ToList();
                        }
                        else if (BankId != 0 && ModeId == 0)
                        {
                            RecGlList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && (x.STATUS == 295 || x.STATUS == 795)).ToList();

                        }
                        else if (BankId == 0 && ModeId != 0)
                        {

                            RecGlList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONPAYMENTMODE == ModeId && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && (x.STATUS == 295 || x.STATUS == 795)).ToList();
                        }
                        else if (BankId != 0 && ModeId != 0)
                        {

                            RecGlList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONPAYMENTMODE == ModeId && x.TRANSACTIONBANKID == BankId && (x.TRANSACTIONDATE <= endDate && x.TRANSACTIONDATE >= stDate) && (x.STATUS == 295 || x.STATUS == 795)).ToList();
                        }


                        if (RecGlList.Count > 0)
                        {
                            foreach (var item in RecGlList)
                            {
                                var UnderRemiTItem = new TransactionRecGLEntity();
                                UnderRemiTItem.ID = Convert.ToInt32(item.ID);
                                UnderRemiTItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                                UnderRemiTItem.DocumentNo = item.DOCUMENTNO;
                                UnderRemiTItem.Amount = Convert.ToDecimal(item.AMOUNT);
                                UnderRemiTItem.SIte = item.TBL_SITEMASTER;
                                UnderRemiTItem.Bank = item.TBL_BANKMASTER;
                                UnderRemiTItem.Mode = sBRSEntities.TBL_PAYMENTMODE.FirstOrDefault(x => x.ID == item.TRANSACTIONPAYMENTMODE);
                                UnderRemiTItem.Status = Convert.ToInt32(item.STATUS);
                                if (item.STATUS ==295)
                                {
                                    UnderRemiTItem.UrType = "Treasury";
                                }
                                else if (item.STATUS == 795)
                                {
                                    UnderRemiTItem.UrType = "Finance";
                                }
                                UnderRemiTItem.VoucherNo = item.VOUCHERNO;
                                TransactionRecGLEntityList.Add(UnderRemiTItem);
                            }
                          
                        }
                        return TransactionRecGLEntityList;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UnderRemRemoveCtrlLogic", "ReserveTransActions-Transaction");
                        transaction.Rollback();
                        return TransactionRecGLEntityList;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "UnderRemRemoveCtrlLogic", "ReserveTransActions");
                return TransactionRecGLEntityList;
            }
        }

      

       
        public bool ProcessTransActions(List<TransactionRecGLEntity> GLTransactioList, string Remarks, string currentUser, string currentLocation, string employeeType)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (GLTransactioList.Count > 0)
                        {
                            foreach (var item in GLTransactioList)
                            {
                                var recGlDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.Find(item.ID);
                                if (item.Status==295)
                                {
                                    recGlDetail.STATUS = 290;
                                    recGlDetail.UNDERREMITANCESTATUS = 0;

                                    var CashBookDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(recGlDetail.CASHBOOKID);
                                    CashBookDetail.STATUS = 290;
                                }
                                else if (item.Status == 795)
                                {
                                    recGlDetail.STATUS = 790;
                                    recGlDetail.UNDERREMITANCESTATUS = 0;
                                    var CashBookDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(recGlDetail.CASHBOOKID);
                                    CashBookDetail.STATUS = 790;
                                }
                                
                                recGlDetail.MODIFIEDBY = currentUser;
                                recGlDetail.MODIFIEDDATETIME = DateTime.Now;
                                recGlDetail.MODIFIEDLOCATION = currentLocation;
                                recGlDetail.NOTE = Remarks;
                                sBRSEntities.SaveChanges();
                            }
                        }
                     
                        

                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UnderRemRemoveCtrlLogic", "ProcessTransActions-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UnderRemRemoveCtrlLogic", "ProcessTransActions");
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
            public string UrType { get; set; }
        }

    }
}

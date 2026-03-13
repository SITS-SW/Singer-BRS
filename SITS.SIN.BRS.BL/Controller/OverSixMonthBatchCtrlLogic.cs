using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class OverSixMonthBatchCtrlLogic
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "OverSixMonthBatchCtrlLogic", "GetActiveBankMaster");
                return BankList;
            }
        }

        public List<TransactionEntity> RetrieveTransActions(int BankId, string endDate)
        {
            var TransactionEntityList = new List<TransactionEntity>();
            try
            {




                DateTime PendDate = Convert.ToDateTime(endDate);
                DateTime OverSixMDay = PendDate.AddMonths(-6);

                var RecDetailListSB = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.TRANSACTIONDATE <= OverSixMDay && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 25 || x.STATUS == 290 || x.STATUS == 790) && x.TRANSACTIONBANKID == BankId && x.RESSTATUS !=1 && x.TRANSACTIONPAYMENTMODE == 2 && x.AMOUNT < 0 && (x.BATCHID == null || x.BATCHID == 0)).ToList();


                if (RecDetailListSB.Count > 0)
                {
                    foreach (var item in RecDetailListSB)
                    {

                        var transactionItem = new TransactionEntity();
                        transactionItem.ID = Convert.ToInt32(item.ID);
                        transactionItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                        transactionItem.DocumentNo = item.DOCUMENTNO;
                        transactionItem.VoucherNo = sBRSEntities.TBL_CASHBOOK_DETAILS.FirstOrDefault(x => x.ID == item.CASHBOOKID).VOUCHER_NO;
                        transactionItem.Amount = Convert.ToDecimal(item.AMOUNT);
                        transactionItem.Bank = item.TBL_BANKMASTER.NAME;
                        transactionItem.Remark = item.NOTE;
                        TransactionEntityList.Add(transactionItem);
                    }

                }








                return TransactionEntityList;



            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "OverSixMonthBatchCtrlLogic", "RetrieveTransActions");
                return TransactionEntityList;
            }
        }

        public string GetLastCretatedDate(int modeId)
        {

            DateTime lastDate;
            string lastdateStr = "";
            try
            {
                if (modeId == 1)
                {
                    lastDate = Convert.ToDateTime(sBRSEntities.TBL_BATCHENTRYMASTER.Where(x => x.BATCHTYPE == "SB").Max(x => x.TODATE));
                    lastdateStr = lastDate.ToShortDateString();
                }
                else if (modeId == 2)
                {
                    lastDate = Convert.ToDateTime(sBRSEntities.TBL_BATCHENTRYMASTER.Where(x => x.BATCHTYPE == "HO").Max(x => x.TODATE));
                    lastdateStr = lastDate.ToShortDateString();
                }
                else if (modeId == 3)
                {
                    lastDate = Convert.ToDateTime(sBRSEntities.TBL_BATCHENTRYMASTER.Where(x => x.BATCHTYPE == "IC").Max(x => x.TODATE));
                    lastdateStr = lastDate.ToShortDateString();
                }


                return lastdateStr;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "OverSixMonthBatchCtrlLogic", "GetLastCretatedDate");
                return lastdateStr;
            }
        }
        public string ProcessTransActions(List<SelectedDetailEntity> FiteredIdList, int BankId, string EndDate, string Remarks, string currentUser, string currentLocation, string employeeType)
        {
            string BatchIdR = "";
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        var BatchNo = "";
                        var status = "Pending";
                        DateTime BendDate = Convert.ToDateTime(EndDate);
                        decimal totalAmount = 0;
                        if (FiteredIdList.Count > 0)
                        {
                            var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();
                            var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "OSC").FirstOrDefault();
                            BatchNo = "OS" + DateTime.Now.Year + DateTime.Now.Month + tBL_SERIALSEQUENCE.SEQUENCE;

                            tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "OS", TRANSACTIONBANKID = BankId, BATCHNO = BatchNo, AMOUNT = 0, STATUS = 3040, NOTE = Remarks, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = BendDate, TODATE = BendDate };

                            sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                            tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                            sBRSEntities.SaveChanges();

                            foreach (var item in FiteredIdList)
                            {
                                var RecItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.ID == item.ItemId);
                                
                                if (RecItem != null)
                                {

                                    RecItem.BATCHID = tBL_BATCHENTRYMASTER.ID;
                                    RecItem.STATUS = 3040;
                                    totalAmount = totalAmount + Convert.ToDecimal(RecItem.AMOUNT);
                                    var cbItem = sBRSEntities.TBL_CASHBOOK_DETAILS.FirstOrDefault(x => x.ID == RecItem.CASHBOOKID);
                                    if (cbItem != null)
                                    {
                                        cbItem.STATUS = 3040;
                                    }
                                }



                            }
                            tBL_BATCHENTRYMASTER.AMOUNT = totalAmount;
                        }

                        BatchIdR = BatchNo;
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return BatchIdR;
                    }
                    catch (Exception ex)
                    {
                        BatchIdR = "";
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "OverSixMonthBatchCtrlLogic", "ProcessTransActions-Transaction");
                        transaction.Rollback();
                        return BatchIdR;
                    }

                }
            }
            catch (Exception ex)
            {
                BatchIdR = "";
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "SendToBankBatchCtrlLogic", "ProcessTransActions");
                return BatchIdR;
            }
        }

        public List<ExportEntity> SentToIFS(List<SelectedDetailEntity> FilteredPendinList, string userId, string department, string employeeType)
        {
            List<ExportEntity> ExportEntityList = new List<ExportEntity>();
            try
            {

                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (FilteredPendinList.Count > 0)
                        {

                            foreach (var item in FilteredPendinList)
                            {
                                ExportEntity exportEntity = new ExportEntity();
                                var BatchEntryMaster = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.ID == item.ItemId);
                                if (BatchEntryMaster != null)
                                {
                                    BatchEntryMaster.STATUS = 3045;
                                    BatchEntryMaster.MODIFIEDBY = userId;
                                    BatchEntryMaster.MODIFIEDLOCATION = department;
                                    BatchEntryMaster.MODIFIEDDATETIME = DateTime.Now;

                                    var recDeatil = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.BATCHID == BatchEntryMaster.ID).ToList();
                                    foreach (var Ritem in recDeatil)
                                    {
                                        Ritem.STATUS = 3045;
                                        var cbItem = sBRSEntities.TBL_CASHBOOK_DETAILS.FirstOrDefault(x => x.ID == Ritem.CASHBOOKID);
                                        if (cbItem != null)
                                        {
                                            cbItem.STATUS = 3045;
                                        }
                                    }
                                    exportEntity.BatchNo = BatchEntryMaster.BATCHNO;
                                    exportEntity.BankName = sBRSEntities.TBL_BANKMASTER.FirstOrDefault(x=> x.ID == BatchEntryMaster.TRANSACTIONBANKID).NAME ;
                                    exportEntity.Amount = Convert.ToDecimal(BatchEntryMaster.AMOUNT);


                                    ExportEntityList.Add(exportEntity);

                                }
                              
                              
                            }

                        }
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return ExportEntityList;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "OverSixMonthBatchCtrlLogic", "SentToIFS-Transaction");
                        transaction.Rollback();
                        return ExportEntityList;
                    }

                }
            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "OverSixMonthBatchCtrlLogic", "SentToIFS");
                return ExportEntityList;
            }

        }

        public bool ProcessCancelation(List<SelectedDetailEntity> FiteredIdList, string currentUser, string currentLocation, string employeeType)
        {
          
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                       

                        if (FiteredIdList.Count > 0)
                        {
                            foreach (var item in FiteredIdList)
                            {
                                var tbl_BtachMaster = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == item.ItemId);

                                if (tbl_BtachMaster != null)
                                {
                                    tbl_BtachMaster.STATUS = 3333;
                                    tbl_BtachMaster.MODIFIEDDATETIME = DateTime.Now;
                                    tbl_BtachMaster.MODIFIEDBY = currentUser;
                                    tbl_BtachMaster.MODIFIEDLOCATION = currentLocation;


                                    var tblResSblist = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.BATCHID == tbl_BtachMaster.ID && x.STATUS==3040).ToList();
                                    if (tblResSblist.Count > 0)
                                    {
                                        foreach (var recItem in tblResSblist)
                                        {
                                            recItem.BATCHID = null;
                                            recItem.STATUS = 290;
                                            var cashBolItem = sBRSEntities.TBL_CASHBOOK_DETAILS.FirstOrDefault(x=> x.ID == recItem.CASHBOOKID);
                                            if (cashBolItem != null)
                                            {
                                                cashBolItem.STATUS = 290;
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
                      
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "OverSixMonthBatchCtrlLogic", "ProcessTransActions-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
               
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "SendToBankBatchCtrlLogic", "ProcessTransActions");
                return false;
            }
        }


        

        public List<TransactionApproveEntity> GetPendingBatchDetails(int bankId)
        {
            var TransactionAppEntityList = new List<TransactionApproveEntity>();
            var TransactionAppList = new List<TBL_BATCHENTRYMASTER>();

            try
            {


                TransactionAppList = sBRSEntities.TBL_BATCHENTRYMASTER.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONBANKID == bankId && x.STATUS == 3040 && x.BATCHTYPE == "OS").ToList();

                if (TransactionAppList.Count > 0)
                {
                    foreach (var item in TransactionAppList)
                    {
                        var transactionApproveEntity = new TransactionApproveEntity();
                        transactionApproveEntity.ID = Convert.ToInt32(item.ID);
                        transactionApproveEntity.Date = item.CREATEDDATETIME.ToString();
                        transactionApproveEntity.BatchNo = item.BATCHNO;
                        transactionApproveEntity.CreatedBy = item.CREATEDBY;
                        transactionApproveEntity.Bank = sBRSEntities.TBL_BANKMASTER.Find(item.TRANSACTIONBANKID).NAME;
                        transactionApproveEntity.Remark = item.NOTE;
                        TransactionAppEntityList.Add(transactionApproveEntity);
                    }

                }
                return TransactionAppEntityList;

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "SendToBankCtrlLogic", "GetPendingApproval");
                return TransactionAppEntityList;
            }
        }
        public struct SelectedDetailEntity
        {
            public int ItemId { get; set; }
        }

        public struct TransactionApproveEntity
        {
            public int ID { get; set; }
            public bool IsSelected { get; set; }
            public string CreatedBy { get; set; }
            public string Date { get; set; }
            public string BatchNo { get; set; }
            public string Bank { get; set; }
            public string Remark { get; set; }

        }
        public struct TransactionEntity
        {
            public int ID { get; set; }
            public bool IsSelected { get; set; }
            public string TransactionDate { get; set; }
            public string DocumentNo { get; set; }
            public string VoucherNo { get; set; }
            public decimal Amount { get; set; }
            public string Bank { get; set; }
            public string Remark { get; set; }
            public string BatchNo { get; set; }
        }
        public struct ExportEntity
        {
            public string BatchNo { get; set; }
            public string BankName { get; set; }
            public decimal Amount { get; set; }
        }
    }
}

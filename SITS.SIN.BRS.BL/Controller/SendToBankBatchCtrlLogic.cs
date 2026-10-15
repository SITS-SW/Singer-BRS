using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class SendToBankBatchCtrlLogic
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SendToBankBatchCtrlLogic", "GetActiveBankMaster");
                return BankList;
            }
        }

        public List<TransactionEntity> RetrieveTransActions(int TypeId, int BankId, string endDate)
        {
            var TransactionEntityList = new List<TransactionEntity>();
            try
            {




                DateTime PendDate = Convert.ToDateTime(endDate);
                if (TypeId == 1)
                {


                    var RecDetailListSB = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.TRANSACTIONDATE <= PendDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 290 || x.STATUS == 790) && x.TRANSACTIONBANKID == BankId && x.CCOFFLINESTATUS == 1 && (x.BATCHID == null || x.BATCHID == 0)).ToList();


                    if (RecDetailListSB.Count > 0)
                    {
                        foreach (var item in RecDetailListSB)
                        {

                            var transactionItem = new TransactionEntity();
                            transactionItem.ID = Convert.ToInt32(item.ID);
                            transactionItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                            transactionItem.DocumentNo = item.DOCUMENTNO;
                            transactionItem.Amount = Convert.ToDecimal(item.AMOUNT);
                            transactionItem.Bank = item.TBL_BANKMASTER.NAME;
                            transactionItem.Remark = item.NOTE;
                            TransactionEntityList.Add(transactionItem);
                        }

                    }



                }
                else if (TypeId == 2)
                {
                    var RecDetailListSB = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.TRANSACTIONDATE <= PendDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 290 || x.STATUS == 790) && x.TRANSACTIONBANKID == BankId && x.HEADOFFICEDEPOSITSTATUS == 1 && (x.BATCHID == null || x.BATCHID == 0)).ToList();


                    if (RecDetailListSB.Count > 0)
                    {
                        foreach (var item in RecDetailListSB)
                        {

                            var transactionItem = new TransactionEntity();
                            transactionItem.ID = Convert.ToInt32(item.ID);
                            transactionItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                            transactionItem.DocumentNo = item.DOCUMENTNO;
                            transactionItem.Amount = Convert.ToDecimal(item.AMOUNT);
                            transactionItem.Bank = item.TBL_BANKMASTER.NAME;
                            transactionItem.Remark = item.NOTE;
                            TransactionEntityList.Add(transactionItem);
                        }

                    }
                }
                else if (TypeId == 3)
                {
                    var RecDetailListSB = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.TRANSACTIONDATE <= PendDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.STATUS == 290 || x.STATUS == 790) && x.TRANSACTIONBANKID == BankId && x.ISSUEDCHEQUESTATUS == 1 && (x.BATCHID == null || x.BATCHID == 0)).ToList();


                    if (RecDetailListSB.Count > 0)
                    {
                        foreach (var item in RecDetailListSB)
                        {

                            var transactionItem = new TransactionEntity();
                            transactionItem.ID = Convert.ToInt32(item.ID);
                            transactionItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                            transactionItem.DocumentNo = item.DOCUMENTNO;
                            transactionItem.Amount = Convert.ToDecimal(item.AMOUNT);
                            transactionItem.Bank = item.TBL_BANKMASTER.NAME;
                            transactionItem.Remark = item.NOTE;
                            TransactionEntityList.Add(transactionItem);
                        }

                    }
                }




                return TransactionEntityList;



            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "SendToBankBatchCtrlLogic", "RetrieveTransActions");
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SendToBankBatchCtrlLogic", "GetLastCretatedDate");
                return lastdateStr;
            }
        }
        public List<TransactionEntity> ProcessTransActions(List<SelectedDetailEntity> FiteredIdList, int TypeId, int BankId, string EndDate, string Remarks, string currentUser, string currentLocation, string employeeType)
        {
            string BatchIdR = "";
            List<TransactionEntity> ExportEntityList = new List<TransactionEntity>();
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        var BatchNo = "";
                        var status = "Pending";
                        DateTime BendDate = Convert.ToDateTime(EndDate);
                        if (TypeId == 1)
                        {
                            if (FiteredIdList.Count > 0)
                            {
                                TransactionEntity exportEntity = new TransactionEntity();
                                var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();
                                var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "SBC").FirstOrDefault();
                                BatchNo = "SB" + DateTime.Now.Year + DateTime.Now.Month + tBL_SERIALSEQUENCE.SEQUENCE;

                                tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "SB", TRANSACTIONBANKID = BankId, BATCHNO = BatchNo, AMOUNT = 0, STATUS = 3000, NOTE = Remarks, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = BendDate, TODATE = BendDate };

                                sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                                tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                sBRSEntities.SaveChanges();
                                decimal sbAmount = 0;
                                foreach (var item in FiteredIdList)
                                {
                                    var RecItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.ID == item.ItemId );

                                    if (RecItem != null)
                                    {
                                        sbAmount = sbAmount + Convert.ToDecimal(RecItem.AMOUNT);
                                        RecItem.BATCHID = tBL_BATCHENTRYMASTER.ID;
                                        exportEntity.TransactionDate = RecItem.TRANSACTIONDATE.Value.ToShortDateString();
                                        exportEntity.Amount = Convert.ToDecimal(RecItem.AMOUNT);
                                        exportEntity.Bank = RecItem.TBL_BANKMASTER.NAME;
                                        exportEntity.DocumentNo = RecItem.DOCUMENTNO;
                                        exportEntity.Remark = RecItem.NOTE;
                                        exportEntity.BatchNo = BatchNo;
                                        ExportEntityList.Add(exportEntity);
                                    }
                                }
                                tBL_BATCHENTRYMASTER.AMOUNT = sbAmount;
                            }
                        }
                        else if (TypeId == 2)
                        {
                            if (FiteredIdList.Count > 0)
                            {
                                var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();
                                var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "HOC").FirstOrDefault();
                                BatchNo = "HO" + DateTime.Now.Year + DateTime.Now.Month + tBL_SERIALSEQUENCE.SEQUENCE;

                                tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "HO", TRANSACTIONBANKID = BankId, BATCHNO = BatchNo, AMOUNT = 0, STATUS = 3000, NOTE = Remarks, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = BendDate, TODATE = BendDate };

                                sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                                tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                sBRSEntities.SaveChanges();
                                decimal HoAmount = 0;
                                TransactionEntity exportEntity = new TransactionEntity();
                                foreach (var item in FiteredIdList)
                                {
                                    var RecItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.ID == item.ItemId);

                                    if (RecItem != null)
                                    {
                                        HoAmount = HoAmount + Convert.ToDecimal(RecItem.AMOUNT);
                                        RecItem.BATCHID = tBL_BATCHENTRYMASTER.ID;
                                        exportEntity.TransactionDate = RecItem.TRANSACTIONDATE.Value.ToShortDateString();
                                        exportEntity.Amount = Convert.ToDecimal(RecItem.AMOUNT);
                                        exportEntity.Bank = RecItem.TBL_BANKMASTER.NAME;
                                        exportEntity.DocumentNo = RecItem.DOCUMENTNO;
                                        exportEntity.Remark = RecItem.NOTE;
                                        exportEntity.BatchNo = BatchNo;
                                        ExportEntityList.Add(exportEntity);
                                    }



                                }
                                tBL_BATCHENTRYMASTER.AMOUNT = HoAmount;

                            }

                        }
                        else if (TypeId == 3)
                        {

                            if (FiteredIdList.Count > 0)
                            {
                                var tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER();
                                var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.PREFIX == "ICC").FirstOrDefault();
                                BatchNo = "IC" + DateTime.Now.Year + DateTime.Now.Month + tBL_SERIALSEQUENCE.SEQUENCE;

                                tBL_BATCHENTRYMASTER = new TBL_BATCHENTRYMASTER { BATCHTYPE = "IC", TRANSACTIONBANKID = BankId, BATCHNO = BatchNo, AMOUNT = 0, STATUS = 3000, NOTE = Remarks, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1, FROMDATE = BendDate, TODATE = BendDate };

                                sBRSEntities.TBL_BATCHENTRYMASTER.Add(tBL_BATCHENTRYMASTER);
                                tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                                sBRSEntities.SaveChanges();
                                decimal IcAmount = 0;
                                TransactionEntity exportEntity = new TransactionEntity();
                                foreach (var item in FiteredIdList)
                                {
                                    var RecItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.ID == item.ItemId);

                                    if (RecItem != null)
                                    {
                                        IcAmount = IcAmount + Convert.ToDecimal(RecItem.AMOUNT);
                                        RecItem.BATCHID = tBL_BATCHENTRYMASTER.ID;
                                        exportEntity.TransactionDate = RecItem.TRANSACTIONDATE.Value.ToShortDateString();
                                        exportEntity.Amount = Convert.ToDecimal(RecItem.AMOUNT);
                                        exportEntity.Bank = RecItem.TBL_BANKMASTER.NAME;
                                        exportEntity.DocumentNo = RecItem.DOCUMENTNO;
                                        exportEntity.Remark = RecItem.NOTE;
                                        exportEntity.BatchNo = BatchNo;
                                        ExportEntityList.Add(exportEntity);
                                    }
                                }
                                tBL_BATCHENTRYMASTER.AMOUNT = IcAmount;
                            }

                        }

                        BatchIdR = BatchNo;
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return ExportEntityList;
                    }
                    catch (Exception ex)
                    {
                        BatchIdR = "";
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "SendToBankBatchCtrlLogic", "ProcessTransActions-Transaction");
                        transaction.Rollback();
                        return ExportEntityList;
                    }

                }
            }
            catch (Exception ex)
            {
                BatchIdR = "";
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "SendToBankBatchCtrlLogic", "ProcessTransActions");
                return ExportEntityList;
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
            public string Bank { get; set; }
            public string Remark { get; set; }
            public string BatchNo { get; set; }
        }
    }
}

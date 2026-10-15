using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class SendToBankCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TransactionApproveEntity> GetPendingApproval(int ModeId)
        {
            var TransactionAppEntityList = new List<TransactionApproveEntity>();
            var TransactionAppList = new List<TBL_BATCHENTRYMASTER>();

            try
            {
                if (ModeId == 1)
                {
                    TransactionAppList = sBRSEntities.TBL_BATCHENTRYMASTER.Where(x => x.ISACTIVE == 1 && x.STATUS == 3000 && x.BATCHTYPE == "SB").ToList();
                }
                else if (ModeId == 2)
                {
                    TransactionAppList = sBRSEntities.TBL_BATCHENTRYMASTER.Where(x => x.ISACTIVE == 1 && x.STATUS == 3000 && x.BATCHTYPE == "HO").ToList();
                }
                else if (ModeId == 3)
                {
                    TransactionAppList = sBRSEntities.TBL_BATCHENTRYMASTER.Where(x => x.ISACTIVE == 1 && x.STATUS == 3000 && x.BATCHTYPE == "IC").ToList();
                }




                if (TransactionAppList.Count > 0)
                {
                    foreach (var item in TransactionAppList)
                    {
                        var transactionApproveEntity = new TransactionApproveEntity();
                        transactionApproveEntity.ID = Convert.ToInt32(item.ID);
                        transactionApproveEntity.Date = item.CREATEDDATETIME.ToString();
                        transactionApproveEntity.BatchNo = item.BATCHNO;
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

        public List<TransactionEntity> RetrieveApprovedTrans(string StartDate, string EndDate)
        {
            var TransactionEntityList = new List<TransactionEntity>();

            try
            {
                DateTime stDate;
                DateTime endDate;
                stDate = Convert.ToDateTime(StartDate);
                endDate = Convert.ToDateTime(EndDate);

                var SBMatchedList = sBRSEntities.TBL_BATCHENTRYMASTER.Where(x => x.ISACTIVE == 1 && (x.BATCHTYPE =="IC" || x.BATCHTYPE == "SB" || x.BATCHTYPE == "HO" )&& x.STATUS == 3005 && (x.CREATEDDATETIME <= endDate && x.CREATEDDATETIME >= stDate)).ToList();
                if (SBMatchedList.Count > 0)
                {
                    foreach (var item in SBMatchedList)
                    {
                        var StatementItem = new TransactionEntity();
                        StatementItem.ID = Convert.ToInt32(item.ID);
                        StatementItem.CreatedBy = item.CREATEDBY;
                        StatementItem.BatchNo = item.BATCHNO;
                        StatementItem.Remark = item.NOTE;
                        StatementItem.Date = item.CREATEDDATETIME.Value.ToShortDateString();
                        StatementItem.Amount = Convert.ToDecimal(item.AMOUNT);
                        StatementItem.Bank = sBRSEntities.TBL_BANKMASTER.FirstOrDefault(x=> x.ID == item.TRANSACTIONBANKID).NAME;
                        if (item.BATCHTYPE == "SB")
                        {
                            StatementItem.BatchType = "Send To Bank";
                        }
                        else if (item.BATCHTYPE == "HO")
                        {
                            StatementItem.BatchType = "HO Deposit";
                        }
                        else if (item.BATCHTYPE == "IC")
                        {
                            StatementItem.BatchType = "Issued Cheque";
                        }
                        StatementItem.ImageList = new List<ImageModelEntity>();
                        var path = @"C:\SendToBankDocuments";
                        string root = path + @"\" + item.BATCHNO;
                        if (Directory.Exists(root))
                        {
                            var filters = new String[] { "png","jpg","jpeg" };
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
                                    imageModelEntity.BatchNo = item.BATCHNO;
                                    StatementItem.ImageList.Add(imageModelEntity);
                                }
                            }
                        }

                        TransactionEntityList.Add(StatementItem);
                    }
                }




                return TransactionEntityList;


            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "SendToBankCtrlLogic", "RetrieveMatchedTrans");
                return TransactionEntityList;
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
        public bool CancelBatch(int BatchId, string Remarks, string currentUser, string currentLocation, string employeeType)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {


                        var tbl_BtachMaster = sBRSEntities.TBL_BATCHENTRYMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == BatchId);

                        if (tbl_BtachMaster != null)
                        {
                            tbl_BtachMaster.STATUS = 3333;
                            tbl_BtachMaster.MODIFIEDDATETIME = DateTime.Now;
                            tbl_BtachMaster.MODIFIEDBY = currentUser;
                            tbl_BtachMaster.MODIFIEDLOCATION = currentLocation;
                            tbl_BtachMaster.NOTE = Remarks;


                            var tblResSblist = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.BATCHID == tbl_BtachMaster.ID).ToList();
                            if (tblResSblist.Count> 0)
                            {
                                foreach (var item in tblResSblist)
                                {
                                    item.BATCHID = null;
                                }
                            }

                           
                        }
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "SendToBankCtrlLogic", "CancelBatch-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "SendToBankCtrlLogic", "CancelBatch");
                return false;
            }
        }

        public struct TransactionApproveEntity
        {
            public int ID { get; set; }
            public string Date { get; set; }
            public string BatchNo { get; set; }
            public string Bank { get; set; }
            public string Remark { get; set; }

        }
        public struct TransactionEntity
        {
            public int ID { get; set; }
            public string Date { get; set; }
            public string BatchNo { get; set; }
            public string BatchType { get; set; }
            public string Bank { get; set; }
            public decimal Amount { get; set; }
            public string CreatedBy { get; set; }
            public string Remark { get; set; }
            public List<ImageModelEntity> ImageList { get; set; }

        }

        public struct ImageModelEntity
        {
            public string Image { get; set; }
            public string BatchNo { get; set; }
        }
    }
}

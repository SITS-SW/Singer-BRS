using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class BankAdjustmentCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<BatchReferenceEntity> RetrieveAdjustmentTrans(int ModeId, string BatchNo, string currentUser, string currentLocation, string employeeType)
        {

            var BatchReferenceEntityList = new List<BatchReferenceEntity>();
            var ReferenceMode = "";
            try
            {
                if (ModeId == 1)
                {
                    ReferenceMode = "BC";
                }
                else if (ModeId == 2)
                {
                    ReferenceMode = "VC";
                }
                else if (ModeId == 3)
                {
                    ReferenceMode = "CC";
                }


                var BatchEntryDetatil = sBRSEntities.TBL_BATCHENTRYDETAIL.Where(x => x.ISACTIVE == 1 && x.BATCHTYPE == ReferenceMode && x.BATCHNO == BatchNo && x.STATUS==3005).ToList();
                if (BatchEntryDetatil.Count > 0)
                {
                    foreach (var item in BatchEntryDetatil)
                    {
                        var ReferenceItem = new BatchReferenceEntity();
                        ReferenceItem.BatchEntryID = Convert.ToInt32(item.ID);
                        ReferenceItem.BatchNo = item.BATCHNO;
                        ReferenceItem.BankId = Convert.ToInt32(item.TRANSACTIONBANKID);
                        ReferenceItem.Amount = Convert.ToDecimal(item.AMOUNT);
                        ReferenceItem.BankName = sBRSEntities.TBL_BANKMASTER.Find(item.TRANSACTIONBANKID).NAME;
                        BatchReferenceEntityList.Add(ReferenceItem);
                    }
                }

                return BatchReferenceEntityList;


            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "BankAdjustmentCtrlLogic", "RetrieveSTMTTransActions");
                return BatchReferenceEntityList;
            }
        }

        public List<BatchReferenceEntity> RetrieveRGLTransActions(int ModeId, string BatchNo, string currentUser, string currentLocation, string employeeType)
        {

            var BatchReferenceEntityList = new List<BatchReferenceEntity>();
            var ReferenceMode = "";
            try
            {
                if (ModeId == 1)
                {
                    ReferenceMode = "BC";
                }
                else if (ModeId == 2)
                {
                    ReferenceMode = "VC";
                }
                else if (ModeId == 3)
                {
                    ReferenceMode = "CC";
                }


                var tblCashBookDetails = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.DOCUMENT_TYPE =="CHECK" && x.ISACTIVE==1 && x.ISDELETE == 0 && x.REMARKS == BatchNo && (x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 525)).ToList();
                if (tblCashBookDetails.Count > 0)
                {
                    foreach (var item in tblCashBookDetails)
                    {
                        var recItem = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);
                        if (recItem != null)
                        {
                            var ReferenceItem = new BatchReferenceEntity();
                            ReferenceItem.BatchEntryID = Convert.ToInt32(recItem.ID);
                            ReferenceItem.BatchNo = item.REMARKS;
                            ReferenceItem.BankId = Convert.ToInt32(recItem.TRANSACTIONBANKID);
                            ReferenceItem.Amount = Convert.ToDecimal(recItem.AMOUNT);
                            ReferenceItem.BankName = sBRSEntities.TBL_BANKMASTER.Find(recItem.TRANSACTIONBANKID).NAME;
                            BatchReferenceEntityList.Add(ReferenceItem);
                        }
                     
                    }
                }

                return BatchReferenceEntityList;


            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "BankAdjustmentCtrlLogic", "RetrieveSTMTTransActions");
                return BatchReferenceEntityList;
            }
        }

        public bool ProcessTransActions(List<BatchReferenceEntity> GLTransactioList, List<BatchReferenceEntity> STMTTransactioList, string Remarks, int selectedMode, string currentUser, string currentLocation, string employeeType)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        var BatchMasterId = 0;
                       
                        if (GLTransactioList.Count > 0 && STMTTransactioList.Count > 0)
                        {
                            foreach (var STitem in STMTTransactioList)
                            {
                                var batchEntryDetail = sBRSEntities.TBL_BATCHENTRYDETAIL.Find(STitem.BatchEntryID);
                                if (batchEntryDetail !=null)
                                {
                                    batchEntryDetail.STATUS = 3010;
                                    batchEntryDetail.MODIFIEDBY = currentUser;
                                    batchEntryDetail.MODIFIEDDATETIME = DateTime.Now;
                                    batchEntryDetail.MODIFIEDLOCATION = currentLocation;
                                    BatchMasterId = Convert.ToInt32(batchEntryDetail.BATCHENTRYMASTERID);

                                    var GLtran = GLTransactioList.FirstOrDefault(x => x.BankId == STitem.BankId && x.Amount == STitem.Amount);
                                    if (GLtran.BatchNo !="")
                                    {
                                        var recDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.Find(GLtran.BatchEntryID);
                                        if (recDetail != null)
                                        {
                                            recDetail.STATUS = 3010;
                                            recDetail.MODIFIEDBY = currentUser;
                                            recDetail.MODIFIEDDATETIME = DateTime.Now;
                                            recDetail.MODIFIEDLOCATION = currentLocation;
                                            recDetail.TRANSACTIONMATCHEDDATE = DateTime.Now;
                                            recDetail.STATEMENTID = batchEntryDetail.ID;

                                            var CashBookDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(recDetail.CASHBOOKID);
                                            if (CashBookDetail != null)
                                            {
                                                CashBookDetail.STATUS = 3010;
                                            }

                                            var recHistory = sBRSEntities.TBL_RECONCILEGLHISTORY.FirstOrDefault(x => x.ISACTIVE == 1 && x.RECONCILEGLDETAILID == recDetail.ID);
                                            if (recHistory != null)
                                            {
                                                recHistory.ISACTIVE = 0;
                                                var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY { RECONCILEGLDETAILID = recDetail.ID, DOCUMENTNO = recHistory.DOCUMENTNO, AMOUNT = recHistory.AMOUNT, MATCHEDSTATUS = "", UNDERREMITANCESTATUS = recHistory.UNDERREMITANCESTATUS, TRANSACTIONBANKID = recHistory.TRANSACTIONBANKID, REASONID = recHistory.REASONID, TRANSACTIONPAYMENTMODE = recHistory.TRANSACTIONPAYMENTMODE.ToString(), MANUALPUNCHSTATUS = recHistory.MANUALPUNCHSTATUS, CCOFFLINESTATUS = recHistory.CCOFFLINESTATUS, ACCOUNTTYPE = recHistory.ACCOUNTTYPE, ISSUEDCHEQUESTATUS = recHistory.ISSUEDCHEQUESTATUS, HEADOFFICEDEPOSITSTATUS = recHistory.HEADOFFICEDEPOSITSTATUS, NOTE = Remarks, STATUS = 3010, TRANSACTIONDATE = recHistory.TRANSACTIONDATE, CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                                sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                                            }
                                           

                                            
                                            sBRSEntities.SaveChanges();
                                        }
                                    }
                                }
                             
                            }

                            var batchMaster = sBRSEntities.TBL_BATCHENTRYMASTER.Find(BatchMasterId);
                            if (batchMaster != null)
                            {
                                batchMaster.STATUS = 3010;
                                batchMaster.MODIFIEDBY = currentUser;
                                batchMaster.MODIFIEDDATETIME = DateTime.Now;
                                batchMaster.MODIFIEDLOCATION = currentLocation;
                                batchMaster.MATCHEDDATE = DateTime.Now;
                                if (batchMaster.BATCHTYPE=="BC")
                                {
                                    var bankChangeList = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Where(x => x.BATCHID == batchMaster.ID).ToList();

                                    foreach (var item in bankChangeList)
                                    {
                                        item.STATUS = 3010;
                                    }
                                }
                                else if (batchMaster.BATCHTYPE == "VC")
                                {
                                    var valueChangeList = sBRSEntities.TBL_RECONCILEGLVALUECHANGE.Where(x => x.BATCHID == batchMaster.ID).ToList();

                                    foreach (var item in valueChangeList)
                                    {
                                        item.STATUS = 3010;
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
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "BankAdjustmentCtrlLogic", "ProcessTransActions-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "BankAdjustmentCtrlLogic", "ProcessTransActions");
                return false;
            }
        }

        public struct BatchReferenceEntity
        {
            public int BatchEntryID { get; set; }
            public string BatchNo { get; set; }
            public decimal Amount { get; set; }
            public string BankName { get; set; }
            public int BankId { get; set; }
        }
    }
}

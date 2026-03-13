using Oracle.DataAccess.Client;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Models;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class RecApprovalLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BANKMASTER> GetBankMasterList()
        {
            var tbl_BANKMASTERList = new List<TBL_BANKMASTER>();

            try
            {
                tbl_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();

                return tbl_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RecApprovalLogic", "GetBankMasterList");
                return tbl_BANKMASTERList;
            }
        }
        public RecSummaryModel ViewRecSummary(DateTime? toDate, int? Bank, string user)
        {

            var result2 = new RecSummaryModel();

            try
            {
                bool Success = false;
                RecDataAccess dataAccess = new RecDataAccess();
                OracleParameter[] paramArray = new OracleParameter[3];

                paramArray[0] = new OracleParameter("p_todate", OracleDbType.Date);
                paramArray[0].Value = toDate;
                paramArray[1] = new OracleParameter("p_bank_id", OracleDbType.Int32);
                paramArray[1].Value = Bank;
                paramArray[2] = new OracleParameter("P_user", OracleDbType.Varchar2);
                paramArray[2].Value = user;
                Success = dataAccess.dbUpdateBySP(paramArray, "SP_GET_REC_APPROVE");

                var rYear = Convert.ToDecimal(toDate.Value.ToString("yy"));
                var rMonth = Convert.ToDecimal(toDate.Value.Month);
                var bankId = Convert.ToDecimal(Bank);
                if (Success == true)
                {

                    var RecSuumeryData = sBRSEntities.TBL_RECSUMMERYDATA.Where(x => x.YEAR == rYear && x.MONTH == rMonth && x.BANKMASTERID == bankId && x.STATUS == 1).FirstOrDefault();
                    if (RecSuumeryData != null)
                    {
                        result2 =
             new RecSummaryModel

             {
                 ItemId = RecSuumeryData.ID,
                 LE_BAL = RecSuumeryData.LE_BAL,
                 URAMOUNT = RecSuumeryData.URAMOUNT,
                 CNPAMOUNT = RecSuumeryData.CNPAMOUNT,

                 INTER_BANK_ADJ_BANK = RecSuumeryData.INTER_BANK_ADJ_BANK,

                 PLUSTOTAL = RecSuumeryData.PLUSTOTAL,

                 DNRAMOUNT = RecSuumeryData.DNRAMOUNT,
                 UPAMOUNT = RecSuumeryData.UPAMOUNT,

                 INTER_BANK_ADJ_CASHBOOK = RecSuumeryData.INTER_BANK_ADJ_CASHBOOK,

                 COMMISIONAMOUNT = RecSuumeryData.COMMISIONAMOUNT,

                 VALUECHANGTOT = RecSuumeryData.VALUECHANGTOT,

                 MINUSTOTAL = RecSuumeryData.MINUSTOTAL,

                 LESSMINADDPLUSBALANCE = RecSuumeryData.LESSMINADDPLUSBALANCE,
                 BANKBALANCE = RecSuumeryData.BANKBALANCE,
                 DIFFERENCE = RecSuumeryData.DIFFERENCE

             };
                    }


                }



                return result2;


            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "RecApprovalLogic", "ViewRecSummary");
                return result2;
            }

        }

        public int ValidateExistingApproval(int? year, int? month, int? Bank)
        {
            int status = 0;

            try
            {

                var TblRecSumData = sBRSEntities.TBL_RECSUMMERYDATA.FirstOrDefault(x => x.ISACTIVE == 1 && x.YEAR == year && x.MONTH == month && x.BANKMASTERID == Bank);
                if (TblRecSumData != null)
                {
                    if (TblRecSumData.STATUS == 1)
                    {
                        status = 1;
                    }
                    else if (TblRecSumData.STATUS == 2)
                    {
                        status = 2;
                    }
                }
                else
                {
                    status = 0;
                }


            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "RecApprovalLogic", "ValidateExistingApproval");
                return status;
            }
            return status;
        }

        public bool SubmitApproval(int itemId)
        {


            try
            {

                var TblRecSumData = sBRSEntities.TBL_RECSUMMERYDATA.Find(itemId);
                if (TblRecSumData != null)
                {
                    TblRecSumData.STATUS = 2;
                }

                sBRSEntities.SaveChanges();


            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "RecApprovalLogic", "SubmitApproval");
                return false;
            }
            return true;
        }

        public List<TransactionApproveEntity> GetPendingApproval()
        {
            var TransactionAppEntityList = new List<TransactionApproveEntity>();
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {

                        var TransactionAppList = sBRSEntities.TBL_RECSUMMERYDATA.Where(x => x.ISACTIVE == 1 && x.STATUS == 2).ToList();


                        if (TransactionAppList.Count > 0)
                        {
                            foreach (var item in TransactionAppList)
                            {
                                var transactionApproveEntity = new TransactionApproveEntity();
                                transactionApproveEntity.Id = Convert.ToInt32(item.ID);
                                transactionApproveEntity.Year = Convert.ToInt32(item.YEAR);
                                transactionApproveEntity.Month = Convert.ToInt32(item.MONTH);
                                transactionApproveEntity.Bank = sBRSEntities.TBL_BANKMASTER.Find(item.BANKMASTERID).NAME;
                                transactionApproveEntity.RequestBy = item.CREATEDBY;
                                TransactionAppEntityList.Add(transactionApproveEntity);
                            }

                        }
                        return TransactionAppEntityList;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "RecApprovalLogic", "GetPendingApproval-Transaction");
                        transaction.Rollback();
                        return TransactionAppEntityList;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "RecApprovalLogic", "GetPendingApproval");
                return TransactionAppEntityList;
            }
        }

        public RecSummaryModel GetDetailList(int itemId)
        {
            var transactionItem = new RecSummaryModel();
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {



                        var tBL_RECSUMMERYDATA = sBRSEntities.TBL_RECSUMMERYDATA.Where(x => x.ID == itemId).FirstOrDefault();


                        if (tBL_RECSUMMERYDATA != null)
                        {

                            transactionItem.ItemId = tBL_RECSUMMERYDATA.ID;
                            transactionItem.LE_BAL = tBL_RECSUMMERYDATA.LE_BAL;
                            transactionItem.URAMOUNT = tBL_RECSUMMERYDATA.URAMOUNT;
                            transactionItem.CNPAMOUNT = tBL_RECSUMMERYDATA.CNPAMOUNT;

                            transactionItem.INTER_BANK_ADJ_BANK = tBL_RECSUMMERYDATA.INTER_BANK_ADJ_BANK;

                            transactionItem.PLUSTOTAL = tBL_RECSUMMERYDATA.PLUSTOTAL;

                            transactionItem.DNRAMOUNT = tBL_RECSUMMERYDATA.DNRAMOUNT;
                            transactionItem.UPAMOUNT = tBL_RECSUMMERYDATA.UPAMOUNT;

                            transactionItem.INTER_BANK_ADJ_CASHBOOK = tBL_RECSUMMERYDATA.INTER_BANK_ADJ_CASHBOOK;

                            transactionItem.COMMISIONAMOUNT = tBL_RECSUMMERYDATA.COMMISIONAMOUNT;

                            transactionItem.VALUECHANGTOT = tBL_RECSUMMERYDATA.VALUECHANGTOT;

                            transactionItem.MINUSTOTAL = tBL_RECSUMMERYDATA.MINUSTOTAL;

                            transactionItem.LESSMINADDPLUSBALANCE = tBL_RECSUMMERYDATA.LESSMINADDPLUSBALANCE;
                            transactionItem.BANKBALANCE = tBL_RECSUMMERYDATA.BANKBALANCE;
                            transactionItem.DIFFERENCE = tBL_RECSUMMERYDATA.DIFFERENCE;
                        }


                        return transactionItem;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "RecApprovalLogic", "GetDetailList-Transaction");
                        transaction.Rollback();
                        return transactionItem;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "RecApprovalLogic", "GetDetailList");
                return transactionItem;
            }
        }
        public bool CheckAuthorized(string currentUser, string currentLocation, string employeeType)
        {

            var isAuth = false;
            try
            {
                if (currentUser != "")
                {
                    var approver = sBRSEntities.TBL_APPROVER.FirstOrDefault(x => x.APPROVERID.ToLower() == currentUser.ToLower());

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
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "RecApprovalLogic", "CheckAuthorized-Transaction");
                return false;
            }


        }
        public bool ClearForm(int itemId)
        {


            try
            {

                var TblRecSumData = sBRSEntities.TBL_RECSUMMERYDATA.Find(itemId);

                if (TblRecSumData != null)
                {
                    sBRSEntities.TBL_RECSUMMERYDATA.Remove(TblRecSumData);
                }

                sBRSEntities.SaveChanges();


            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "RecApprovalLogic", "ClearForm");
                return false;
            }
            return true;
        }
    }

    public struct TransactionApproveEntity
    {

        public int Id { get; set; }
        public string Bank { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public string RequestBy { get; set; }
    }

    //public struct RecSummaryModel
    //{
    //    public Nullable<decimal> ItemId { get; set; }
    //    public Nullable<decimal> LE_BAL { get; set; }
    //    public Nullable<decimal> URAMOUNT { get; set; }
    //    public Nullable<decimal> URCCAMOUNT { get; set; }
    //    public Nullable<decimal> CNPAMOUNT { get; set; }
    //    public Nullable<decimal> PLUSTOTAL { get; set; }
    //    public Nullable<decimal> DNRAMOUNT { get; set; }
    //    public Nullable<decimal> DNRCCAMOUNT { get; set; }
    //    public Nullable<decimal> UPAMOUNT { get; set; }
    //    public Nullable<decimal> MINUSTOTAL { get; set; }
    //    public Nullable<decimal> LESSMINADDPLUSBALANCE { get; set; }
    //    public Nullable<decimal> BANKBALANCE { get; set; }
    //    public Nullable<decimal> DIFFERENCE { get; set; }
    //    public Nullable<decimal> INTER_BANK_ADJ_BANK { get; set; }
    //    public Nullable<decimal> INTER_BANK_ADJ_CASHBOOK { get; set; }
    //    public Nullable<decimal> COMMISIONAMOUNT { get; set; }

    //    public Nullable<decimal> VALUECHANGTOT { get; set; }



    //}
}

using Oracle.DataAccess.Client;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Models;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SITS.SIN.BRS.BL.Controller
{
    public class CashBookSyncCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BANKMASTER> GetActiveBankMaster()
        {

            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();

            try
            {

                tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();

                return tBL_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "CashBookSyncCtrlLogic", "GetActiveBankMaster");
                return tBL_BANKMASTERList;
            }
        }
        public List<TBL_RSLPERIODMASTER> GetActiveRslPeriodList()
        {

            var tBL_RSLPERIODMASTERList = new List<TBL_RSLPERIODMASTER>();
            var tBL_RSLPERIODMASTERListRet = new List<TBL_RSLPERIODMASTER>();

            try
            {

                tBL_RSLPERIODMASTERList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1 && x.TBL_PHYSICALYEARMASTER.ISACTIVE == 1).ToList();
                tBL_RSLPERIODMASTERListRet = tBL_RSLPERIODMASTERList.OrderByDescending(x => x.STARTDATE).ToList();
                return tBL_RSLPERIODMASTERListRet;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "CashBookSyncCtrlLogic", "GetActiveRslPeriodList");
                return tBL_RSLPERIODMASTERListRet;
            }
          
        }
        public List<SyncDetailEntity> GetSyncSummery(DateTime StartDate,int bankId)
        {
            int month = StartDate.Month;
            var SyncDetailEntityList = new List<SyncDetailEntity>();

            try
            {
               var syncDetailList = sBRSEntities.TBL_CASHBOOK_SUMMERY.Where(x => x.FROM_DATE.Value.Month == month && x.BANK_ID==bankId).ToList();

                SyncDetailEntityList.AddRange(syncDetailList.Select(item => new SyncDetailEntity
                {
                    tBL_BANKMASTER = item.TBL_BANKMASTER,
                    tBL_RSLPERIODMASTER = item.TBL_RSLPERIODMASTER,
                    NoOfRecords = Convert.ToInt32(item.TOTAL_NO_OF_REC),
                    BalanceAmount=item.TOTAL_AMOUNT??0

                }));
                return SyncDetailEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "CashBookSyncCtrlLogic", "GetSyncSummery");
                return SyncDetailEntityList;
            }
        }

        public List<SyncDetailEntity> RslPeriodChange( int RSLId)
        {
           
            var SyncDetailEntityList = new List<SyncDetailEntity>();

            try
            {
                var syncDetailList = sBRSEntities.TBL_CASHBOOK_SUMMERY.Where(x =>  x.RSL_PERIOD_ID == RSLId).ToList();

                SyncDetailEntityList.AddRange(syncDetailList.Select(item => new SyncDetailEntity
                {
                    tBL_BANKMASTER = item.TBL_BANKMASTER,
                    tBL_RSLPERIODMASTER = item.TBL_RSLPERIODMASTER,
                    NoOfRecords = Convert.ToInt32(item.TOTAL_NO_OF_REC),
                    BalanceAmount = item.TOTAL_AMOUNT??0

                }));
                return SyncDetailEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "CashBookSyncCtrlLogic", "RslPeriodChange");
                return SyncDetailEntityList;
            }
        }
        

        public bool ProcessCashBookSync(DateTime FromDate, DateTime ToDate, string GLACC_No, DateTime SyncDate, int RslPeriodID, int BankId, string currentUser, string currentLocation, string Note)
        {
            bool Success = false;
            try
            {
                RecDataAccess dataAccess = new RecDataAccess();
                OracleParameter[] paramArray = new OracleParameter[9];
                paramArray[0] = new OracleParameter("P_FROM_DATE", OracleDbType.Date);
                paramArray[0].Value = FromDate;
                paramArray[1] = new OracleParameter("P_TO_DATE", OracleDbType.Date);
                paramArray[1].Value = ToDate;
                paramArray[2] = new OracleParameter("P_GL_ACC_ID", OracleDbType.Varchar2, 50);
                paramArray[2].Value = GLACC_No;
                paramArray[3] = new OracleParameter("P_SYNC_USER", OracleDbType.Varchar2, 50);
                paramArray[3].Value = currentUser;
                paramArray[4] = new OracleParameter("P_SYNC_DATE", OracleDbType.Date);
                paramArray[4].Value = SyncDate;
                paramArray[5] = new OracleParameter("P_SYNC_LOCATION", OracleDbType.Varchar2, 20);
                paramArray[5].Value = currentLocation;
                paramArray[6] = new OracleParameter("P_RSL_PERIOD_ID", OracleDbType.Int32);
                paramArray[6].Value = RslPeriodID;
                paramArray[7] = new OracleParameter("P_BANK_ID", OracleDbType.Int32);
                paramArray[7].Value = BankId;
                paramArray[8] = new OracleParameter("P_NOTE", OracleDbType.Varchar2, 500);
                paramArray[8].Value = Note;

                Success = dataAccess.dbUpdateBySP(paramArray, "SP_SYNC_DATA_BY_IFS");
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "CashBookSyncCtrlLogic", "ProcessCashBookSync");

                Success = false;
            }
            return Success;
        }

        public struct SyncDetailEntity
        {
            public TBL_BANKMASTER tBL_BANKMASTER { get; set; }
            public TBL_RSLPERIODMASTER tBL_RSLPERIODMASTER { get; set; }
            public int NoOfRecords { get; set; }
            public decimal BalanceAmount { get; set; }

        }

    }
}



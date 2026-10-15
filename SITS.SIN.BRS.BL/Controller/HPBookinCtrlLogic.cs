using Oracle.DataAccess.Client;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Models;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SITS.SIN.BRS.BL.Controller
{
    public class HPBookinCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BANKMASTER> GetActiveHPBankMaster()
        {
            HttpRequest request = HttpContext.Current.Request;
            string path = HttpContext.Current.Server.MapPath("~/Logs/");
            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();
            var BankList = new List<TBL_BANKMASTER>();
            try
            {

                tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1 && x.ISHPACC == 1).ToList();




                return tBL_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RefEditCtrlLogic", "GetActiveBankMaster");
                return tBL_BANKMASTERList;
            }
        }






        public bool ProcessTransActions(int bankId, string currentUser, string currentLocation, string employeeType)
        {
            bool Success = false;
            try
            {
               

                RecDataAccess dataAccess = new RecDataAccess();
                OracleParameter[] paramArray = new OracleParameter[3];
                paramArray[0] = new OracleParameter("P_BANK_ID", OracleDbType.Int32);
                paramArray[0].Value = bankId;
                paramArray[1] = new OracleParameter("P_BOOK_USER", OracleDbType.Varchar2, 50);
                paramArray[1].Value = currentUser;
                paramArray[2] = new OracleParameter("P_BOOK_LOCATION", OracleDbType.Varchar2, 20);
                paramArray[2].Value = currentLocation;

                Success = dataAccess.dbUpdateBySP(paramArray, "SP_HPBOOKING_IFS");
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "HPBookinCtrlLogic", "ProcessTransActions");
                throw ex;
            }
            return Success;

        }


    }
}

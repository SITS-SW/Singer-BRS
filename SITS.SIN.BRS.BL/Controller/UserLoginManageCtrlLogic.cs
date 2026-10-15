using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class UserLoginManageCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();


        public List<TBL_BRUSERS> GetActiveBrUsersList()
        {
            var TBL_BRUSERS_LIST = new List<TBL_BRUSERS>();
            try
            {
                TBL_BRUSERS_LIST = sBRSEntities.TBL_BRUSERS.Where(x => x.ISACTIVE == 1).OrderBy(x => x.USERID).ToList();
                return TBL_BRUSERS_LIST;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserLoginManageCtrlLogic", "GetActiveBrUsersList");
                return TBL_BRUSERS_LIST;
            }
        }
    }
}

using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class AuditTrailerControlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_APPEVENTLOG> ViewAuditTrailer(string fromdate, string todate)
        {
            
         
            DateTime dtFromDate = Convert.ToDateTime(fromdate);
            DateTime dtToDate = Convert.ToDateTime(todate);
            var EventList = new List<TBL_APPEVENTLOG>();
            try
            {

                 EventList = sBRSEntities.TBL_APPEVENTLOG.Where(x => x.CREATEDDATETIME >= dtFromDate && x.CREATEDDATETIME <= dtToDate).ToList();

                return EventList;

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "AuditTrailerControlLogic", "ViewAuditTrailer");
                return EventList;
            }
        }
    }
}

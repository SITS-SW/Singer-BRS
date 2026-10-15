using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class DocInquiryCtrlLogiccs
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_RSLPERIODMASTER> GetAllRslPeriods()
        {

            var tBL_RSLPERIODMASTERList = new List<TBL_RSLPERIODMASTER>();

            try
            {

                tBL_RSLPERIODMASTERList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1).ToList();
              

                return tBL_RSLPERIODMASTERList.OrderByDescending(x=> x.ID).ToList();
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "DocInquiryCtrlLogiccs", "GetAllRslPeriods");
                return tBL_RSLPERIODMASTERList;
            }
        }
        public List<TBL_SITEMASTER> GetActiveSiteList()
        {

            var tBL_SITEMASTERList = new List<TBL_SITEMASTER>();

            try
            {

                tBL_SITEMASTERList = sBRSEntities.TBL_SITEMASTER.OrderBy(x => x.ID).Where(x => x.ISACTIVE == 1).ToList();
                return tBL_SITEMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "DocInquiryCtrlLogiccs", "GetActiveSiteList");
                return tBL_SITEMASTERList;
            }
        }
    }
}

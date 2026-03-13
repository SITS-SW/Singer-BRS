
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Utility
{
    public class Common
    {
        public static void UpdatePIPStatus( int status)
     {
            SBRSEntities ssBRSEntities = new SBRSEntities();
            TBL_SERIALSEQUENCE tBL_SERIALSEQUENCE = new TBL_SERIALSEQUENCE();
            try
            {
                tBL_SERIALSEQUENCE = ssBRSEntities.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.TYPE == "ProcessInProgress");
                if (tBL_SERIALSEQUENCE != null)
                {

                    try
                    {
                        tBL_SERIALSEQUENCE.SEQUENCE = status;
                        ssBRSEntities.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.BRS.Logic.Utility", ex, "Common", "UpdatePIPStatus-Transaction");
                    }
                }

            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.BRS.Logic.Utility", ex, "Common", "UpdatePIPStatus");
            }
         
        }
    }
}

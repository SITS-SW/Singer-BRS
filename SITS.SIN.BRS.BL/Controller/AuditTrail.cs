using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.Utility.Utility
{
    public class AuditTrail
    {
        public static bool UpdateAuditTrails(string Event, string description, string currentUser, string currentLocation)
        {

            if (!string.IsNullOrEmpty(Event) && !string.IsNullOrEmpty(description) &&
                !string.IsNullOrEmpty(currentUser) && !string.IsNullOrEmpty(currentLocation))
            {

                var sBRSETEntities = new SBRSEntities();

                try
                {
                    var appEventlog = new TBL_APPEVENTLOG
                    {
                        CREATEDDATETIME = DateTime.Now,
                        CREATEDBY = currentUser,
                        CREATEDLOCATION = currentLocation,
                        DESCRIPTION = description,
                        EVENT = Event
                    };

                    sBRSETEntities.TBL_APPEVENTLOG.Add(appEventlog);
                    sBRSETEntities.SaveChanges();
                    return true;
                }
                catch (Exception e)
                {
                    Logger.LogWriter("SITS.SIN.BRS.Utility.Utility", e, "AuditTrail", "UpdateAuditTrails");
                    return false;
                }
            }
            return true;
        }
    }
}

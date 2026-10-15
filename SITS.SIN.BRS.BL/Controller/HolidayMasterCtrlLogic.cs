using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Utility.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class HolidayMasterCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();


        public List<TBL_HOLIDAYMASTER> GetAllHolidays()
        {


            var HolidayMasterList = new List<TBL_HOLIDAYMASTER>();
            try
            {


                HolidayMasterList = sBRSEntities.TBL_HOLIDAYMASTER.Where(x => x.ISACTIVE == 1).ToList();
                return HolidayMasterList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "HolidayMasterCtrlLogic", "GetAllHolidays");
                return HolidayMasterList;
            }
        }
        public bool RemoveHolidayById(int HId,string CurrentUser,string CurrentLocation)
        {
            try
            {

                // eKREntities.Configuration.ProxyCreationEnabled = false;
                var tBL_HOLIDAYMASTER = sBRSEntities.TBL_HOLIDAYMASTER.Where(x => x.ID == HId).FirstOrDefault();
                tBL_HOLIDAYMASTER.ISACTIVE = 0;
                sBRSEntities.SaveChanges();
                AuditTrail.UpdateAuditTrails("Holiday Master Data Changed",
                    "Date:" + tBL_HOLIDAYMASTER.DATE + "; RecordId:" + tBL_HOLIDAYMASTER.ID + "; Table:TBL_HOLIDAYMASTER" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation, CurrentUser, CurrentLocation);

                return true;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "HolidayMasterCtrlLogic", "RemoveHolidayById");
                return false;
            }
        }
        public bool SaveHolidayMaster(List<TBL_HOLIDAYMASTER> HolidayList, string CurrentUser,string CurrentLocation)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {

                        var tBL_HOLIDAYMASTER = new TBL_HOLIDAYMASTER();
                        foreach (TBL_HOLIDAYMASTER item in HolidayList)
                        {
                            if (item.ID == 0)
                            {
                                tBL_HOLIDAYMASTER = new TBL_HOLIDAYMASTER { DATE=item.DATE, NOTE = item.NOTE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                sBRSEntities.TBL_HOLIDAYMASTER.Add(tBL_HOLIDAYMASTER);
                                sBRSEntities.SaveChanges();
                                AuditTrail.UpdateAuditTrails("Holiday Master Data Saved",
                      "Date:" + tBL_HOLIDAYMASTER.DATE + "; RecordId:" + tBL_HOLIDAYMASTER.ID + "; Table:TBL_HOLIDAYMASTER" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,CurrentUser, CurrentLocation);
                            }
                        }

                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "HolidayMasterCtrlLogic", "SaveHolidayMaster-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "HolidayMasterCtrlLogic", "SaveHolidayMaster");
                return false;
            }
        }
    }
}

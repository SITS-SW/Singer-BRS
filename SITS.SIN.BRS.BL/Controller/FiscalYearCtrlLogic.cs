using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Utility.Utility;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class FiscalYearCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_PHYSICALYEARMASTER> GetAllFiscalYears()
        {
            
            var tBL_PHYSICALYEARMASTERList = new List<TBL_PHYSICALYEARMASTER>();

            try
            {

                tBL_PHYSICALYEARMASTERList = sBRSEntities.TBL_PHYSICALYEARMASTER.ToList();

                return tBL_PHYSICALYEARMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "FiscalYearCtrlLogic", "GetAllFiscalYears");
                return tBL_PHYSICALYEARMASTERList;
            }
        }

        public TBL_PHYSICALYEARMASTER GetFiscalYearById(int Id)
        {
            var tBL_PHYSICALYEARMASTER = new TBL_PHYSICALYEARMASTER();

            try
            {

                tBL_PHYSICALYEARMASTER = sBRSEntities.TBL_PHYSICALYEARMASTER.Where(x => x.ID == Id).FirstOrDefault();

                return tBL_PHYSICALYEARMASTER;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "FiscalYearCtrlLogic", "GetFiscalYearById");
                return tBL_PHYSICALYEARMASTER;
            }
        }

        public bool SaveFiscalYear(int ID, string StartYear, string StartMonth, string StartDay, string EndYear, string EndMonth, string EndDay, string Note, string CurrentUser, string CurrentLocation, int IsActive)
        {
            var datachange = string.Empty;
            try
            {

                var stDateString = StartYear + "-" + StartMonth + "-" + StartDay;
                var endDateString = EndYear + "-" + EndMonth + "-" + EndDay;
                DateTime startDate = DateTime.ParseExact(stDateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                DateTime endDate = DateTime.ParseExact(endDateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);


                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (ID == 0)
                        {
                            var tBL_PHYSICALYEARMASTER = new TBL_PHYSICALYEARMASTER();

                            tBL_PHYSICALYEARMASTER = new TBL_PHYSICALYEARMASTER { STARTDATE = startDate, ENDDATE = endDate, NOTE = Note,STATUS="", CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = IsActive, };
                            sBRSEntities.TBL_PHYSICALYEARMASTER.Add(tBL_PHYSICALYEARMASTER);
                            sBRSEntities.SaveChanges();
                            AuditTrail.UpdateAuditTrails("Physical Year Master Data Saved",
                       "STARTDATE:" + startDate + "; RecordId:" + tBL_PHYSICALYEARMASTER.ID + "; Table:TBL_PHYSICALYEARMASTER" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                       CurrentUser, CurrentLocation);
                        }
                        else
                        {
                            var tBL_PHYSICALYEARMASTER = sBRSEntities.TBL_PHYSICALYEARMASTER.Find(ID);
                            if (tBL_PHYSICALYEARMASTER != null)
                            {
                                tBL_PHYSICALYEARMASTER.ISACTIVE = IsActive;
                                datachange = datachange + "Field:ISACTIVE :Pre-Val:" + tBL_PHYSICALYEARMASTER.ISACTIVE + ": New-Val:" +
                                         IsActive + ";";
                                tBL_PHYSICALYEARMASTER.STARTDATE = startDate;
                                datachange = datachange + "Field:STARTDATE :Pre-Val:" + tBL_PHYSICALYEARMASTER.STARTDATE + ": New-Val:" +
                                        startDate + ";";

                                tBL_PHYSICALYEARMASTER.ENDDATE = endDate;
                                datachange = datachange + "Field:ENDDATE :Pre-Val:" + tBL_PHYSICALYEARMASTER.ENDDATE + ": New-Val:" +
                                       endDate + ";";
                                tBL_PHYSICALYEARMASTER.NOTE = Note;
                                datachange = datachange + "Field:NOTE :Pre-Val:" + tBL_PHYSICALYEARMASTER.NOTE + ": New-Val:" +
                                       Note + ";";
                                tBL_PHYSICALYEARMASTER.STATUS = "";
                                datachange = datachange + "Field:STATUS :Pre-Val:" + tBL_PHYSICALYEARMASTER.STATUS + ": New-Val:" +
                                       "" + ";";
                                tBL_PHYSICALYEARMASTER.MODIFIEDDATETIME = DateTime.Now;
                                tBL_PHYSICALYEARMASTER.MODIFIEDBY = CurrentUser;
                                tBL_PHYSICALYEARMASTER.MODIFIEDLOCATION = CurrentLocation;
                                sBRSEntities.SaveChanges();
                                AuditTrail.UpdateAuditTrails("Piscal Year Master Data Changed",
                              "STARTDATE:" + startDate + "; RecordId:" + tBL_PHYSICALYEARMASTER.ID + "; Table:TBL_PHYSICALYEARMASTER" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);
                            }
                            
                        }
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "FiscalYearCtrlLogic", "SaveFiscalYear-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "FiscalYearCtrlLogic", "SaveFiscalYear");
                return false;
            }
        }

        public string CheckFiscalYearValidity(int ID, string StartYear, string StartMonth, string StartDay, string EndYear, string EndMonth, string EndDay, string Note, string CurrentUser, string CurrentLocation, int IsActive)
        {
            string Status = "";
            try
            {
                var stDateString = StartYear + "-" + StartMonth + "-" + StartDay;
                var endDateString = EndYear + "-" + EndMonth + "-" + EndDay;
                DateTime startDate = DateTime.ParseExact(stDateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                DateTime endDate = DateTime.ParseExact(endDateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);

                if (IsActive==1)
                {
                    var OpenFiscalYearlist = sBRSEntities.TBL_PHYSICALYEARMASTER.Where(x => x.ISACTIVE == 1).ToList();

                    if (OpenFiscalYearlist.Count > 1)
                    {
                        Status = "CountOver";
                        return Status;
                    }
                    if (OpenFiscalYearlist.Count == 1)
                    {
                        var OpenFiscalYear = OpenFiscalYearlist[0];
                        DateTime lastOpenEndDate = OpenFiscalYear.ENDDATE.Value;
                        if (lastOpenEndDate.AddDays(1) != startDate)
                        {
                            Status = "InvalidRange";
                            return Status;
                        }
                    }
                   
                }
                else
                {
                    var existingYearList = sBRSEntities.TBL_PHYSICALYEARMASTER.Where(x => x.STARTDATE == startDate && x.ISACTIVE == 0).ToList();

                    if (existingYearList.Count > 0)
                    {
                        Status = "YearExist";
                    }
                }
                return Status;

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "FiscalYearCtrlLogic", "SaveFiscalYear");
                return Status="error";
            }
        }


    }
}

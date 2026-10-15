using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class UploadedStatusCtrlLogic
    {
        public List<TBL_BANKMASTER> GetActiveBankMaster()
        {
            SBRSEntities sBRSEntities = new SBRSEntities();
            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();

            try
            {

                tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();

                return tBL_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UploadedStatusCtrlLogic", "GetActiveBankMaster");
                return tBL_BANKMASTERList;
            }
        }
        public static IEnumerable<DateTime> EachCalendarDay(DateTime startDate, DateTime endDate)
        {
            for (var date = startDate.Date; date.Date <= endDate.Date; date = date.AddDays(1)) yield
            return date;
        }
        public List<UploadedStatusEntity> ProcessUploadStatus(int bankid, string type, string fromdate, string todate)
        {
            SBRSEntities sBRSEntities = new SBRSEntities();
            var UploadedStatusEntityList = new List<UploadedStatusEntity>();
            DateTime dtFromDate = Convert.ToDateTime(fromdate);
            DateTime dtToDate = Convert.ToDateTime(todate);
            try
            {
                if (type== "Bank Statement")
                {
                    foreach (DateTime day in EachCalendarDay(dtFromDate, dtToDate))
                    {
                        UploadedStatusEntity uploadedStatusEntity = new UploadedStatusEntity();
                        uploadedStatusEntity.statusDate = day;
                        var bsUploadDetail = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.BANKMASTERID == bankid && x.TRANSACTIONDATE == day).FirstOrDefault();
                        if (bsUploadDetail != null)
                        {
                            uploadedStatusEntity.staus = "Available";
                        }
                        else
                        {
                            uploadedStatusEntity.staus = "Not Available";
                            var holidayMaster = sBRSEntities.TBL_HOLIDAYMASTER.Where(x => x.DATE == day && x.ISACTIVE == 1).FirstOrDefault();
                            if (holidayMaster!=null)
                            {
                                uploadedStatusEntity.holidayStatus = "Holiday";
                            }
                            
                        }
                        UploadedStatusEntityList.Add(uploadedStatusEntity);

                    }
                }
                if (type == "Merchant Statement")
                {
                    foreach (DateTime day in EachCalendarDay(dtFromDate, dtToDate))
                    {
                        UploadedStatusEntity uploadedStatusEntity = new UploadedStatusEntity();
                        uploadedStatusEntity.statusDate = day; 
                         var bsUploadDetail = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.BANKMASTERID == bankid && x.POSTDATE == day).FirstOrDefault();
                        if (bsUploadDetail != null)
                        {
                            uploadedStatusEntity.staus = "Available";
                        }
                        else
                        {
                            uploadedStatusEntity.staus = "Not Available";
                            var holidayMaster = sBRSEntities.TBL_HOLIDAYMASTER.Where(x => x.DATE == day && x.ISACTIVE == 1).FirstOrDefault();
                            if (holidayMaster != null)
                            {
                                uploadedStatusEntity.holidayStatus = "Holiday";
                            }

                        }
                        UploadedStatusEntityList.Add(uploadedStatusEntity);

                    }
                }
                if (type == "Credit Card Statement")
                {
                    foreach (DateTime day in EachCalendarDay(dtFromDate, dtToDate))
                    {
                        UploadedStatusEntity uploadedStatusEntity = new UploadedStatusEntity();
                        uploadedStatusEntity.statusDate = day;
                        var bsUploadDetail = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.BANKMASTERID == bankid && x.POSTDATE == day).FirstOrDefault();
                        if (bsUploadDetail != null)
                        {
                            uploadedStatusEntity.staus = "Available";
                        }
                        else
                        {
                            uploadedStatusEntity.staus = "Not Available";
                            var holidayMaster = sBRSEntities.TBL_HOLIDAYMASTER.Where(x => x.DATE == day && x.ISACTIVE==1).FirstOrDefault();
                            if (holidayMaster != null)
                            {
                                uploadedStatusEntity.holidayStatus = "Holiday";
                            }

                        }
                        UploadedStatusEntityList.Add(uploadedStatusEntity);

                    }
                }
               
                return UploadedStatusEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UploadedStatusCtrlLogic", "ProcessUploadStatus");
                return UploadedStatusEntityList;
            }
        }

        public struct UploadedStatusEntity
        {
            public DateTime statusDate { get; set; }
            public string staus { get; set; }
            public string holidayStatus { get; set; }

        }
    }
}

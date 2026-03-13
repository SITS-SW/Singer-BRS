using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class RSLPeriodCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_PHYSICALYEARMASTER> GetActiveFiscalYears()
        {

            var tBL_PHYSICALYEARMASTERList = new List<TBL_PHYSICALYEARMASTER>();

            try
            {

                tBL_PHYSICALYEARMASTERList = sBRSEntities.TBL_PHYSICALYEARMASTER.Where(x => x.ISACTIVE == 1).ToList();

                return tBL_PHYSICALYEARMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RSLPeriodCtrlLogic", "GetActiveFiscalYears");
                return tBL_PHYSICALYEARMASTERList;
            }
        }
        public List<TBL_RSLPERIODMASTER> GetRSLByYear(int FYId)
        {

            var tBL_RSLPERIODMASTERList = new List<TBL_RSLPERIODMASTER>();

            try
            {

                tBL_RSLPERIODMASTERList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1 && x.PHYSICALYEARID == FYId).ToList();

                return tBL_RSLPERIODMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RSLPeriodCtrlLogic", "GetRSLByYear");
                return tBL_RSLPERIODMASTERList;
            }
        }

        public List<RSLDetail> GetAllRslPeriods()
        {

            var tBL_RSLPERIODMASTERList = new List<TBL_RSLPERIODMASTER>();
            var RSLRetList = new List<RSLDetail>();

            try
            {

                tBL_RSLPERIODMASTERList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1).ToList();
                foreach (var item in tBL_RSLPERIODMASTERList)
                {
                    var rlsitem = new RSLDetail();
                    rlsitem.RSLID = Convert.ToInt32(item.ID);
                    rlsitem.FromDate = Convert.ToDateTime(item.STARTDATE);
                    rlsitem.Todate = Convert.ToDateTime(item.ENDDATE);
                    RSLRetList.Add(rlsitem);

                }

                return RSLRetList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RSLPeriodCtrlLogic", "GetAllRslPeriods");
                return RSLRetList;
            }
        }

        public TBL_RSLPERIODMASTER GetRslPeriodById(int Id)
        {

            var tBL_RSLPERIODMASTER = new TBL_RSLPERIODMASTER();

            try
            {

                tBL_RSLPERIODMASTER = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ID == Id).FirstOrDefault();

                return tBL_RSLPERIODMASTER;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RSLPeriodCtrlLogic", "GetRslPeriodById");
                return tBL_RSLPERIODMASTER;
            }
        }

        public bool CheckRslPeriodMaster(int id, int yearId, string startDate, string endDate, string fiscalStDate, string fiscalEndDate, int IsActive)
        {
            var ExistingRslPeriodList = new List<TBL_RSLPERIODMASTER>();

            bool valid = true;
            DateTime stDate = Convert.ToDateTime(startDate);
            DateTime eDate = Convert.ToDateTime(endDate);
            DateTime fStDate = Convert.ToDateTime(fiscalStDate);
            DateTime fEndDate = Convert.ToDateTime(fiscalEndDate);
            try

            {
                if (IsActive == 1)
                {
                    if (id == 0)
                    {
                        ExistingRslPeriodList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1 && x.PHYSICALYEARID == yearId).OrderBy(x => x.ID).ToList();

                        if (ExistingRslPeriodList.Count != 0)
                        {

                            var item = ExistingRslPeriodList.Last();
                            DateTime dtEndDate = Convert.ToDateTime(item.ENDDATE);
                            if (dtEndDate.AddDays(1) != stDate)
                            {
                                valid = false;
                            }


                        }
                        else
                        {
                            if (fStDate != stDate)
                            {
                                valid = false;
                            }

                        }
                    }
                    else
                    {
                        ExistingRslPeriodList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1 && x.PHYSICALYEARID == yearId).OrderBy(x => x.ID).ToList();
                        var item = ExistingRslPeriodList.Last();
                        if (id != item.ID)
                        {
                            valid = false;

                        }
                        else
                        {
                            if (item.STARTDATE != Convert.ToDateTime(startDate))
                            {
                                valid = false;
                            }
                        }
                    }

                }
                else
                {
                    ExistingRslPeriodList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1 && x.PHYSICALYEARID == yearId).OrderBy(x => x.ID).ToList();
                    var item = ExistingRslPeriodList.Last();
                    if (item.ID != id)
                    {
                        valid = false;
                    }
                }
                return valid;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "RSLPeriodCtrlLogic", "CheckRslPeriodMaster");
                return false;
            }
        }

        public bool SaveRSLPeriodMaster(int Id, int yearId, string startDate, string endDate, string fiscalStDate, string fiscalEndDate, string Note, string CurrentUser, string CurrentLocation, int IsActive)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (Id == 0)
                        {
                            var tBL_RSLPERIODMASTER = new TBL_RSLPERIODMASTER();
                            var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x => x.TYPE == "RSLPeriod").FirstOrDefault();
                            var RslPeriodId = "00" + tBL_SERIALSEQUENCE.SEQUENCE;
                            tBL_RSLPERIODMASTER = new TBL_RSLPERIODMASTER { PHYSICALYEARID = yearId, STARTDATE = Convert.ToDateTime(startDate), ENDDATE = Convert.ToDateTime(endDate), RSLPERIODID = RslPeriodId, NOTE = Note, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = IsActive, };

                            sBRSEntities.TBL_RSLPERIODMASTER.Add(tBL_RSLPERIODMASTER);
                            tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                        }
                        else
                        {
                            var tBL_RSLPERIODMASTER = sBRSEntities.TBL_RSLPERIODMASTER.Find(Id);
                            tBL_RSLPERIODMASTER.ISACTIVE = IsActive;
                            tBL_RSLPERIODMASTER.PHYSICALYEARID = yearId;
                            tBL_RSLPERIODMASTER.STARTDATE = Convert.ToDateTime(startDate);
                            tBL_RSLPERIODMASTER.ENDDATE = Convert.ToDateTime(endDate);
                            tBL_RSLPERIODMASTER.STATUS = "";
                            tBL_RSLPERIODMASTER.NOTE = Note;
                            tBL_RSLPERIODMASTER.MODIFIEDDATETIME = DateTime.Now;
                            tBL_RSLPERIODMASTER.MODIFIEDBY = CurrentUser;
                            tBL_RSLPERIODMASTER.MODIFIEDLOCATION = CurrentLocation;
                        }


                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "RSLPeriodCtrlLogic", "SaveRSLPeriodMaster-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "RSLPeriodCtrlLogic", "SaveRSLPeriodMaster");
                return false;
            }
        }
    }
    public struct RSLDetail
    {
        public int RSLID { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime Todate { get; set; }

       
    }
}

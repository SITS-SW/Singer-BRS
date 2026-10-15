using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class SiteMasterCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();



        public List<TBL_AREAMASTER> GetActiveAreaMaster()
        {
            var TBL_AreaMASTERList = new List<TBL_AREAMASTER>();

            try
            {
                sBRSEntities.Configuration.ProxyCreationEnabled = false;
                TBL_AreaMASTERList = sBRSEntities.TBL_AREAMASTER.Where(x => x.ISACTIVE == 1).ToList();

                return TBL_AreaMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SiteMasterCtrlLogic", "GetActiveAreaMaster");
                return TBL_AreaMASTERList;
            }
        }

        public List<TBL_DISTRICTMASTER> GetActiveDistrictMaster()
        {
            var tBL_DISTRICTMASTERList = new List<TBL_DISTRICTMASTER>();

            try
            {
                sBRSEntities.Configuration.ProxyCreationEnabled = false;
                tBL_DISTRICTMASTERList = sBRSEntities.TBL_DISTRICTMASTER.Where(x => x.ISACTIVE == 1).ToList();

                return tBL_DISTRICTMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SiteMasterCtrlLogic", "GetActiveDistrictMaster");
                return tBL_DISTRICTMASTERList;
            }
        }

        public TBL_SITEMASTER GetSiteDetailById(int DetailId)
        {

            var tBL_SITEMASTER = new TBL_SITEMASTER();
            try
            {
                // eKREntities.Configuration.ProxyCreationEnabled = false;
                tBL_SITEMASTER = sBRSEntities.TBL_SITEMASTER.Where(x => x.ID == DetailId).FirstOrDefault();

                return tBL_SITEMASTER;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SiteMasterCtrlLogic", "GetSiteDetailById");
                return tBL_SITEMASTER;
            }
        }

        public List<SiteMasterEntity> GetAllSites()
        {


            var SiteMasterEntityList = new List<SiteMasterEntity>();
            try
            {
               
                var siteMasterList = sBRSEntities.TBL_SITEMASTER.ToList();
                SiteMasterEntityList.AddRange(siteMasterList.Select(item => new SiteMasterEntity
                {

                    tBL_SITEMASTER = item,
                    tBL_AREAMASTER = item.TBL_AREAMASTER,
                    tBL_DISTRICTMASTER = item.TBL_DISTRICTMASTER

                }));
                return SiteMasterEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SiteMasterCtrlLogic", "GetAllSites");
                return SiteMasterEntityList;
            }
        }


        public bool SaveSiteMaster(int Id, string SiteCode, string SiteName, int AreaId, int DistrictId, string BMEmail, string AMEmail, string DMEmail, string Note, string CurrentUser, string CurrentLocation, int IsActive)
        {
            var datachange = string.Empty;
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (Id == 0)
                        {
                            var tBL_SITEMASTER = new TBL_SITEMASTER();

                            tBL_SITEMASTER = new TBL_SITEMASTER { SITECODE = SiteCode, NAME = SiteName, AREAID = AreaId, DISTRICTID = DistrictId, BRANCHMEMAIL = BMEmail, AREAMEMAIL = AMEmail, DISTRICTMEMAIL = DMEmail, NOTE = Note, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = IsActive, };

                            sBRSEntities.TBL_SITEMASTER.Add(tBL_SITEMASTER);
                            sBRSEntities.SaveChanges();
                        }
                        else
                        {
                            var tBL_SITEMASTER = sBRSEntities.TBL_SITEMASTER.Find(Id);
                            if (tBL_SITEMASTER != null)
                            {
                                tBL_SITEMASTER.ISACTIVE = IsActive;
                                datachange = datachange + "Field:ISACTIVE :Pre-Val:" + tBL_SITEMASTER.ISACTIVE + ": New-Val:" +
                                            IsActive + ";";
                                tBL_SITEMASTER.SITECODE = SiteCode;
                                datachange = datachange + "Field:SITECODE :Pre-Val:" + tBL_SITEMASTER.SITECODE + ": New-Val:" +
                                           SiteCode + ";";
                                tBL_SITEMASTER.NAME = SiteName;
                                datachange = datachange + "Field:NAME :Pre-Val:" + tBL_SITEMASTER.NAME + ": New-Val:" +
                                           SiteName + ";";
                                tBL_SITEMASTER.AREAID = AreaId;
                                datachange = datachange + "Field:AREAID :Pre-Val:" + tBL_SITEMASTER.AREAID + ": New-Val:" +
                                           AreaId + ";";
                                tBL_SITEMASTER.DISTRICTID = DistrictId;
                                datachange = datachange + "Field:DISTRICTID :Pre-Val:" + tBL_SITEMASTER.DISTRICTID + ": New-Val:" +
                                          DistrictId + ";";
                                tBL_SITEMASTER.BRANCHMEMAIL = BMEmail;
                                datachange = datachange + "Field:BRANCHMEMAIL :Pre-Val:" + tBL_SITEMASTER.BRANCHMEMAIL + ": New-Val:" +
                                         BMEmail + ";";
                                tBL_SITEMASTER.AREAMEMAIL = AMEmail;
                                datachange = datachange + "Field:AREAMEMAIL :Pre-Val:" + tBL_SITEMASTER.AREAMEMAIL + ": New-Val:" +
                                        AMEmail + ";";
                                tBL_SITEMASTER.DISTRICTMEMAIL = DMEmail;
                                datachange = datachange + "Field:DISTRICTMEMAIL :Pre-Val:" + tBL_SITEMASTER.DISTRICTMEMAIL + ": New-Val:" +
                                        DMEmail + ";";
                                tBL_SITEMASTER.NOTE = Note;
                                datachange = datachange + "Field:NOTE :Pre-Val:" + tBL_SITEMASTER.NOTE + ": New-Val:" +
                                       Note + ";";
                                tBL_SITEMASTER.MODIFIEDDATETIME = DateTime.Now;
                                tBL_SITEMASTER.MODIFIEDBY = CurrentUser;
                                tBL_SITEMASTER.MODIFIEDLOCATION = CurrentLocation;
                                sBRSEntities.SaveChanges();
                            }
                          
                        }
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "AreaMasterCtrlLogic", "SaveAreaMaster-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "AreaMasterCtrlLogic", "SaveAreaMaster");
                return false;
            }
        }


        public bool CheckNSaveSiteMaster(int Id, string SiteCode,int IsActive)
        {
            bool isDuplicate = false;

            try
            {
                var SiteMasterList = new List<TBL_SITEMASTER>();
                if (Id == 0)
                {

                    SiteMasterList = sBRSEntities.TBL_SITEMASTER.Where(x => x.SITECODE.ToLower() == SiteCode.ToLower()).ToList();
                }
                else
                {
                    SiteMasterList = sBRSEntities.TBL_SITEMASTER.Where(x => x.SITECODE.ToLower() == SiteCode.ToLower() && x.ID != Id).ToList();
                }


                if (SiteMasterList != null)
                {
                    if (SiteMasterList.Count == 0)
                    {
                        isDuplicate = false;
                    }
                    else
                    {
                        isDuplicate = true;
                    }

                }
                return isDuplicate;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "SiteMasterCtrlLogic", "CheckNSaveSiteMaster");
                return isDuplicate;
            }




        }
        public struct SiteMasterEntity
        {
            public TBL_SITEMASTER tBL_SITEMASTER { get; set; }
            public TBL_DISTRICTMASTER tBL_DISTRICTMASTER { get; set; }
            public TBL_AREAMASTER tBL_AREAMASTER { get; set; }

        }
    }
}

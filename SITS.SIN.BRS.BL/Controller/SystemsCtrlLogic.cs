using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class SystemsCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public bool SaveSystemDetails(int ID, string SystemName, int IsActive, string CurrentUser, string CurrentLocation)
        {
            var datachange = string.Empty;
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (ID == 0)
                        {
                            var tblBrSystems = new TBL_BRSYSTEMS();
                            tblBrSystems = new TBL_BRSYSTEMS
                            {
                                NAME = SystemName.Trim(),
                                STATUS = 0, //new
                                ISACTIVE = IsActive,
                                CREATEDLOCATION = CurrentLocation,
                                MODIFIEDBY = CurrentUser,
                                MODIFIEDDATETIME = DateTime.Now,
                                MODIFIEDLOCATION = CurrentLocation,
                                CREATEDBY = CurrentUser,
                                CREATEDDATETIME = DateTime.Now
                            };

                            sBRSEntities.TBL_BRSYSTEMS.Add(tblBrSystems);
                            sBRSEntities.SaveChanges();
                        }
                        else
                        {
                            var tblBrSystems = sBRSEntities.TBL_BRSYSTEMS.Find(ID);
                            if (tblBrSystems != null)
                            {
                                tblBrSystems.NAME = SystemName.Trim();
                                tblBrSystems.ISACTIVE = IsActive;
                                tblBrSystems.MODIFIEDDATETIME = DateTime.Now;
                                tblBrSystems.MODIFIEDBY = CurrentUser;
                                tblBrSystems.MODIFIEDLOCATION = CurrentLocation;
                                tblBrSystems.STATUS = 1;//edit
                                sBRSEntities.SaveChanges();
                            }

                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "SystemsCtrlLogic", "SaveSystemDetails-Transaction");
                        transaction.Rollback();
                        return false;
                    }
                }

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "SystemsCtrlLogic", "SaveSystemDetails");
                return false;
            }
        }

        public List<TBL_BRSYSTEMS> GetAllBrSystemsList()
        {
            var TBL_BRSYSTEMS_LIST = new List<TBL_BRSYSTEMS>();

            try
            {
                TBL_BRSYSTEMS_LIST = sBRSEntities.TBL_BRSYSTEMS.OrderBy(x => x.ID).ToList();
                return TBL_BRSYSTEMS_LIST;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SystemsCtrlLogic", "GetAllBrSystemsList");
                return TBL_BRSYSTEMS_LIST;
            }
        }

        public TBL_BRSYSTEMS GetSelectedBrSystemById(int Id)
        {
            var TBL_BRSYSTEMS = new TBL_BRSYSTEMS();
            try
            {
                TBL_BRSYSTEMS = sBRSEntities.TBL_BRSYSTEMS.Where(x => x.ID == Id).FirstOrDefault();
                return TBL_BRSYSTEMS;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SystemsCtrlLogic", "GetSelectedBrSystemById");
                return TBL_BRSYSTEMS;
            }
        }
    }
}

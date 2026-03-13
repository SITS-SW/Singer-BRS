using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class UserRolesCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public bool SaveUserRoles(int ID,string roleName, string note, int systemId, int IsActive, string CurrentUser, string CurrentLocation)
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
                            var tbluserrole = new TBL_USERROLE();

                            tbluserrole = new TBL_USERROLE
                            {
                                ROLENAME = roleName.Trim(),
                                NOTE = note.Trim(),
                                SYSTEMID = systemId,
                                ISACTIVE = IsActive,
                                CREATEDLOCATION = CurrentLocation,
                                MODIFIEDBY = CurrentUser,
                                MODIFIEDDATETIME = DateTime.Now,
                                MODIFIEDLOCATION = CurrentLocation,
                                CREATEDBY = CurrentUser,
                                CREATEDDATETIME = DateTime.Now,
                                STATUS = 0 //new
                            };
                            sBRSEntities.TBL_USERROLE.Add(tbluserrole);
                            sBRSEntities.SaveChanges();
                        }
                        else
                        {
                            var tbluserrole = sBRSEntities.TBL_USERROLE.Find(ID);
                            if(tbluserrole != null)
                            {
                                tbluserrole.ROLENAME = roleName.Trim();
                                tbluserrole.NOTE = note.Trim();
                                tbluserrole.ISACTIVE = IsActive;
                                tbluserrole.SYSTEMID = systemId;
                                tbluserrole.MODIFIEDDATETIME = DateTime.Now;
                                tbluserrole.MODIFIEDBY = CurrentUser;
                                tbluserrole.MODIFIEDLOCATION = CurrentLocation;
                                tbluserrole.STATUS = 1; //edit
                                sBRSEntities.SaveChanges();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserRolesCtrlLogic", "SaveUserRoles-Transaction");
                        transaction.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserRolesCtrlLogic", "SaveUserRoles");
                return false;
            }
        }

        public List<TBL_BRSYSTEMS> GetActiveSystemsList()
        {
            var TBL_BRSYSTEMS_LIST = new List<TBL_BRSYSTEMS>();

            try
            {
                sBRSEntities.Configuration.ProxyCreationEnabled = false;
                TBL_BRSYSTEMS_LIST = sBRSEntities.TBL_BRSYSTEMS.Where(x => x.ISACTIVE == 1).OrderBy(x => x.ID).ToList();

                return TBL_BRSYSTEMS_LIST;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserRolesCtrlLogic", "GetActiveSystemsList");
                return TBL_BRSYSTEMS_LIST;
            }
        }

        public List<TBL_USERROLE> GetActiveUserRoles()
        {
            var TBL_USERROLE_LIST = new List<TBL_USERROLE>();
            try
            {
                //TBL_USERROLE_LIST = sBRSEntities.TBL_USERROLE.Where(x => x.ISACTIVE == 1).OrderBy(x => x.ID).ToList();
                TBL_USERROLE_LIST = sBRSEntities.TBL_USERROLE.OrderBy(x => x.ID).ToList();

                return TBL_USERROLE_LIST;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserRolesCtrlLogic", "GetActiveUserRoles");
                return TBL_USERROLE_LIST;
            }
        }

        public TBL_USERROLE GetSelectedRoleById(int Id)
        {
            var TBL_USERROLE = new TBL_USERROLE();

            try
            {
                TBL_USERROLE = sBRSEntities.TBL_USERROLE.Where(x => x.ID == Id).FirstOrDefault();
                return TBL_USERROLE;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserRolesCtrlLogic", "GetSelectedRoleById");
                return TBL_USERROLE;
            }
        }


    }
}

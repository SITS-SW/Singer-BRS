using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class UserAccessCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_USERROLE> GetActiveUserRole()
        {
            var UserRoleList = new List<TBL_USERROLE>();
            try
            {
                UserRoleList = sBRSEntities.TBL_USERROLE.Where(x => x.ISACTIVE == 1).ToList();
                return UserRoleList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserAccessCtrlLogic", "GetActiveUserRole");
                return UserRoleList;
            }
        }

        public List<TBL_USERROLE> GetActiveUserRolesList(int systemId)
        {
            var TBL_USERROLE_LIST = new List<TBL_USERROLE>();
            try
            {
                TBL_USERROLE_LIST = sBRSEntities.TBL_USERROLE.Where(x => x.ISACTIVE == 1 && x.SYSTEMID == systemId).OrderBy(x => x.ID).ToList();

                return TBL_USERROLE_LIST;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserAccessCtrlLogic", "GetActiveUserRoles");
                return TBL_USERROLE_LIST;
            }
        }



        public List<TBL_BRSYSTEMS> GetActiveSystemList()
        {
            var TBL_BRSYSTEMS_LIST = new List<TBL_BRSYSTEMS>();
            try
            {
                TBL_BRSYSTEMS_LIST = sBRSEntities.TBL_BRSYSTEMS.Where(x => x.ISACTIVE == 1).OrderBy(x => x.ID).ToList();

                return TBL_BRSYSTEMS_LIST;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserAccessCtrlLogic", "GetActiveSystemList");
                return TBL_BRSYSTEMS_LIST;
            }
        }
        public List<ModuleAccessEntity> GetSystemModuleByRole( int id, int SystemId)
        {
            //var SystemModuleList = new List<TBL_SYSTEMMODULE>();
            var moduleAccessList = new List<ModuleAccessEntity>();
            try
            {
                var allModules = sBRSEntities.TBL_SYSTEMMODULE.Where(x=> x.SYSTEMID == SystemId).ToList();

                var roleAccess = sBRSEntities.TBL_MODULEACCESS
              .Where(x => x.USERROLEID == id)
              .ToList();

                moduleAccessList = allModules
               .Select(module =>
               {
                    // Check if module access exists
                    var access = roleAccess.FirstOrDefault(a => a.SYSTEMMODULEID == module.ID);

                   return new ModuleAccessEntity
                   {
                       ID = access != null ? Convert.ToInt32(access.ID) : 0,
                       SYSTEMMODULEID = (int)module.ID,
                       USERROLEID = id,
                       ISACTIVE = access != null ? Convert.ToInt32(access.ISACTIVE) : 0,
                       MODULENAME = module.MODULENAME,
                       NOTE= module.NOTE
                   };
               })
               .ToList();
                return moduleAccessList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserAccessCtrlLogic", "GetSystemModuleByRole");
                return moduleAccessList;
            }
        }

        public bool SaveUserAccess( string CurrentUser, string CurrentLocation,  List<ModuleAccessEntity> SystemModuleList)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (SystemModuleList.Count !=0)
                        {
                            foreach (var item in SystemModuleList)
                            {
                                if (item.ID == 0)
                                {
                                  
                                    if (item .ISACTIVE== 1)
                                    {
                                       var TBL_MODULEACCESS = new TBL_MODULEACCESS { SYSTEMMODULEID=item.SYSTEMMODULEID, USERROLEID = item.USERROLEID, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                        sBRSEntities.TBL_MODULEACCESS.Add(TBL_MODULEACCESS);
                                    }
                                   
                                }
                                else
                                {
                                    var TblModuleAccess = sBRSEntities.TBL_MODULEACCESS.Find(item.ID);
                                    if (TblModuleAccess != null)
                                    {
                                        TblModuleAccess.ISACTIVE = item.ISACTIVE;
                                    }
                                }
                                
                            }

                        }
                        
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "BankMasterCtrlLogic", "SaveUserAccess-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "BankMasterCtrlLogic", "SaveBankMaster");
                return false;
            }
        }

        public struct ModuleAccessEntity
        {
            public int ID { get; set; }
            public int SYSTEMMODULEID { get; set; }
            public int USERROLEID { get; set; }
            public int ISACTIVE { get; set; }
            public string MODULENAME { get; set; }
            public string NOTE { get; set; }// If needed
        }

    }
}

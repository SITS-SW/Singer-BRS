using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class UserRoleAccessCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public List<TBL_USERROLE> GetActiveUserRolesList( int systemId)
        {
            var TBL_USERROLE_LIST = new List<TBL_USERROLE>();
            try
            {
                TBL_USERROLE_LIST = sBRSEntities.TBL_USERROLE.Where(x => x.ISACTIVE == 1 && x.SYSTEMID == systemId).OrderBy(x => x.ID).ToList();

                return TBL_USERROLE_LIST;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserRoleAccessCtrlLogic", "GetActiveUserRoles");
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserRoleAccessCtrlLogic", "GetActiveSystemList");
                return TBL_BRSYSTEMS_LIST;
            }
        }

        public List<TBL_BRUSERS> GetActiveBrUsersList()
        {
            var TBL_BRUSERS_LIST = new List<TBL_BRUSERS>();
            try
            {
                TBL_BRUSERS_LIST = sBRSEntities.TBL_BRUSERS.Where(x => x.ISACTIVE == 1).OrderBy(x => x.ID).ToList();
                return TBL_BRUSERS_LIST;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserRoleAccessCtrlLogic", "GetActiveBrUsersList");
                return TBL_BRUSERS_LIST;
            }
        }

        public List<UserRoleAccessDet> GetRoleAccessDetByUser(int userId)
        {
            List<UserRoleAccessDet> ListUserRoleAccess = new List<UserRoleAccessDet>();
            try
            {
                var ListRoleAccess = sBRSEntities.TBL_USERROLEACCESS.Where(x => x.ISACTIVE == 1 && x.USERID == userId).ToList();

                ListUserRoleAccess.AddRange(ListRoleAccess.Select(item => new UserRoleAccessDet
                {
                    ID = Convert.ToInt32(item.ID),
                    USERID = Convert.ToInt32(item.USERID),
                    USERNAME = item.TBL_BRUSERS.USERID,
                    ROLEID = Convert.ToInt32(item.ROLEID),
                    ROLENAME = item.TBL_USERROLE.ROLENAME,
                    SYSNAME = item.TBL_USERROLE.TBL_BRSYSTEMS.NAME
                }));

                return ListUserRoleAccess;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserRoleAccessCtrlLogic", "GetRoleAccessDetByUser");
                return ListUserRoleAccess;
            }
        }

        public bool RemoveRoleAccessById(int CntcPId, string CurrentUser, string CurrentLocation)
        {
            try
            {
                var tBL_USERROLEACCESS = sBRSEntities.TBL_USERROLEACCESS.Where(x => x.ID == CntcPId).FirstOrDefault();
                tBL_USERROLEACCESS.ISACTIVE = 0;
                tBL_USERROLEACCESS.STATUS = 1;//edit
                tBL_USERROLEACCESS.MODIFIEDBY = CurrentUser;
                tBL_USERROLEACCESS.MODIFIEDLOCATION = CurrentLocation;
                tBL_USERROLEACCESS.MODIFIEDDATETIME = DateTime.Now;
                sBRSEntities.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserRoleAccessCtrlLogic", "RemoveRoleAccessById");
                return false;
            }
        }

        public bool SaveUserRoleAccess(List<UserRoleAccessDet> AddedUserList, string CurrentUser, string CurrentLocation)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        var tBL_USERROLEACCESS = new TBL_USERROLEACCESS();
                        foreach (var item in AddedUserList)
                        {
                            if (item.ID == 0)
                            {
                                tBL_USERROLEACCESS = new TBL_USERROLEACCESS
                                {
                                    USERID = item.USERID,
                                    ROLEID = item.ROLEID,
                                    STATUS = 0,//new
                                    ISACTIVE = 1,
                                    CREATEDLOCATION = CurrentLocation,
                                    MODIFIEDBY = CurrentUser,
                                    MODIFIEDDATETIME = DateTime.Now,
                                    MODIFIEDLOCATION = CurrentLocation,
                                    CREATEDBY = CurrentUser,
                                    CREATEDDATETIME = DateTime.Now

                                };
                                sBRSEntities.TBL_USERROLEACCESS.Add(tBL_USERROLEACCESS);
                                sBRSEntities.SaveChanges();
                            }

                            
                        }

                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserRoleAccessCtrlLogic", "SaveUserRoleAccess-Transaction");
                        transaction.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserRoleAccessCtrlLogic", "SaveUserRoleAccess");
                return false;
            }
        }

        public struct UserRoleAccessDet
        {
            public int ID { get; set; }
            public int USERID { get; set; }
            public string USERNAME { get; set; }
            public string SYSNAME { get; set; }
            public int ROLEID { get; set; }
            public string ROLENAME { get; set; }


        }
       
    }
}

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
    public class AuthenticationCRTLLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public CurrentUser GetLayoutControlDetail(string FirstName, string LastName, string EmployeeType,
           string Department, string Email, string MobileNo, string UserId)
        {
            var currentUser = new CurrentUser();
            try
            {
                currentUser = new CurrentUser
                {
                    FirstName = FirstName,
                    LastName = LastName,
                    EmployeeType = EmployeeType,
                    Department = Department,
                    Email = Email,
                    MobileNo = MobileNo,
                    UserId = UserId,
                    MasterFiles = GetEmployeeTypeValidateUserProfile("MasterFiles", EmployeeType),
                    ReconcileStartUp = GetEmployeeTypeValidateUserProfile("ReconcileStartUp", EmployeeType),
                    TransactionMatching = GetEmployeeTypeValidateUserProfile("TransactionMatching", EmployeeType),
                    FileUpload = GetEmployeeTypeValidateUserProfile("FileUpload", EmployeeType),
                    RecBankMerch = GetEmployeeTypeValidateUserProfile("RecBankMerchStatement", EmployeeType),
                    RecCreditCardMerch = GetEmployeeTypeValidateUserProfile("RecCreditCardMerchStatement", EmployeeType),
                    TnxBooking = GetEmployeeTypeValidateUserProfile("TransactionBooking", EmployeeType),
                    TnxFreezing = GetEmployeeTypeValidateUserProfile("TransactionFreezing", EmployeeType),

                };
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", e, "AuthenticationCRTLLogic", "GetLayoutControlDetail");
            }
            return currentUser;
        }
        public bool ClearReservation(string currentUser)
        {
            try
            {
                var AllReserveList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.RESERVEDBY == currentUser && x.RESSTATUS == 1).ToList();

                if (AllReserveList != null)
                {
                    if (AllReserveList.Count > 0)
                    {
                        foreach (var Ritem in AllReserveList)
                        {
                            Ritem.RESSTATUS = 0;
                            Ritem.RESERVEDBY = "";
                        }
                    }
                }
                sBRSEntities.SaveChanges();

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "AuthenticationCRTLLogic", "ClearReservation");
                return false;
            }
            return true;
        }

        public bool ClearMerchantCreditCardReservation(string currentUser)
        {
            try
            {
                var AllReserveList = sBRSEntities.TBL_MERCHANTCCSTATEMENT.Where(x => x.ISACTIVE == 1 && x.RESERVEDBY == currentUser && x.RESSTATUS == 1).ToList();

                if (AllReserveList != null)
                {
                    if (AllReserveList.Count > 0)
                    {
                        foreach (var Ritem in AllReserveList)
                        {
                            Ritem.RESSTATUS = 0;
                            Ritem.RESERVEDBY = null;
                        }
                    }
                }
                sBRSEntities.SaveChanges();

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "AuthenticationCRTLLogic", "ClearReservation");
                return false;
            }
            return true;
        }
        //public bool GetEmployeeTypeValidateUserProfile(string module, string EmployeeType)
        //{

        //    var tbl_ModuleAccess = new TBL_MODULEACCESS();

        //    try
        //    {
        //        var userRoleId = sBRSEntities.TBL_USERROLE.FirstOrDefault(x => x.ISACTIVE == 1 && x.ROLENAME.ToLower() == EmployeeType.ToLower()).ID;
        //        var systemModuleId = sBRSEntities.TBL_SYSTEMMODULE.FirstOrDefault(x => x.ISACTIVE == 1 && x.MODULENAME == module).ID;
        //        tbl_ModuleAccess = sBRSEntities.TBL_MODULEACCESS.FirstOrDefault(x => x.ISACTIVE == 1 && x.SYSTEMMODULEID == systemModuleId && x.USERROLEID == userRoleId);
        //        if (tbl_ModuleAccess!= null)
        //        {
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }

        //    }
        //    catch (Exception ex)
        //    {

        //        Logger.LogWriter("SITS.EKR.Logic.Utility", ex, "Common", "GetEmployeeTypeValidateUserProfile");
        //        return false;
        //    }
        //}

        public bool GetEmployeeTypeValidateUserProfile(string module, string employeeType)
        {
            try
            {
                return sBRSEntities.TBL_MODULEACCESS.Any(ma =>
                    ma.ISACTIVE == 1 &&
                    ma.TBL_SYSTEMMODULE.ISACTIVE == 1 &&
                    ma.TBL_USERROLE.ISACTIVE == 1 &&
                    ma.TBL_SYSTEMMODULE.MODULENAME == module &&
                    ma.TBL_USERROLE.ROLENAME.ToLower() == employeeType.ToLower()
                );
            }
            catch (Exception ex)
            {
                Logger.LogWriter(
                    "SITS.SIN.BRS.BL.Controller",
                    ex,
                    "AuthenticationCRTLLogic",
                    "GetEmployeeTypeValidateUserProfile"
                );
                return false;
            }
        }
        public List<string> GetAllocatedScreenByUserRoles(decimal sysId, string employeeType)
        {
            try
            {
                var moduleNames = sBRSEntities.TBL_MODULEACCESS
                    .Where(ma =>
                        ma.ISACTIVE == 1 &&
                        ma.TBL_SYSTEMMODULE.ISACTIVE == 1 &&
                        ma.TBL_USERROLE.ISACTIVE == 1 &&
                        ma.TBL_SYSTEMMODULE.SYSTEMID == sysId &&
                        ma.TBL_USERROLE.ROLENAME.ToLower() == employeeType.ToLower()
                    )
                    .Select(ma => ma.TBL_SYSTEMMODULE.MODULENAME)
                    .Distinct()
                    .OrderBy(name => name)
                    .ToList();
                return moduleNames;
            }
            catch (Exception ex)
            {
                Logger.LogWriter(
                    "SITS.SIN.BRS.BL.Controller",
                    ex,
                    "AuthenticationCRTLLogic",
                    "GetAllocatedScreenByUserRoles"
                );
                return new List<string>();
            }
        }
        public bool GetAccessLevels(string AccessLevel, string employeeType)
        {

            var tbl_ModuleAccess = new TBL_MODULEACCESS();

            try
            {
                var userRoleId = sBRSEntities.TBL_USERROLE.FirstOrDefault(x => x.ISACTIVE == 1 && x.ROLENAME.ToLower() == employeeType.ToLower()).ID;

                var systemModuleId = sBRSEntities.TBL_SYSTEMMODULE.FirstOrDefault(x => x.ISACTIVE == 1 && x.MODULENAME == AccessLevel).ID;
                tbl_ModuleAccess = sBRSEntities.TBL_MODULEACCESS.FirstOrDefault(x => x.ISACTIVE == 1 && x.SYSTEMMODULEID == systemModuleId && x.USERROLEID == userRoleId);
                if (tbl_ModuleAccess != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "AuthenticationCRTLLogic", "GetAccessLevels");
                return false;
            }
        }

        public bool GetAccessLevelsNew(string AccessLevel, string userid)
        {

            var tbl_ModuleAccess = new TBL_MODULEACCESS();

            try
            {
                var hasAccess = (from user in sBRSEntities.TBL_BRUSERS
                                 join roleAccess in sBRSEntities.TBL_USERROLEACCESS on user.ID equals roleAccess.USERID
                                 join access in sBRSEntities.TBL_MODULEACCESS on roleAccess.ROLEID equals access.USERROLEID
                                 join module in sBRSEntities.TBL_SYSTEMMODULE on access.SYSTEMMODULEID equals module.ID
                                 where user.USERID.ToLower() == userid.ToLower()
                                 && user.ISACTIVE == 1
                                       && roleAccess.ISACTIVE == 1
                                       && module.ISACTIVE == 1
                                       && access.ISACTIVE == 1
                                       && roleAccess.ISACTIVE == 1
                                       && module.MODULENAME == AccessLevel
                                 select access).Any();

                return hasAccess;

            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "AuthenticationCRTLLogic", "GetAccessLevelsNew");
                return false;
            }
        }

        public bool IsActiveUser(string userid)
        {

            var tbl_ModuleAccess = new TBL_MODULEACCESS();

            try
            {
                var userdetaiil = sBRSEntities.TBL_BRUSERS.Where(x => x.ISACTIVE == 1 && x.USERID.ToLower() == userid.ToLower());
                if (userdetaiil != null )
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "AuthenticationCRTLLogic", "IsActiveUser");
                return false;
            }
        }
    }
}

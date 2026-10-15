using Novell.Directory.Ldap;
using SITS.EKR.Logic.Utility;
using SITS.LDAP.Services;
using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static SITS.SIN.BRS.BL.Controller.UserBankAccessCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class UserBankAccessController : Controller
    {
        private SBRSEntities db = new SBRSEntities();

        
        UserBankAccessCtrlLogic _userBank = new UserBankAccessCtrlLogic();
        // GET: UserBankAccess
        RunLdap runLdap = new RunLdap();

        [AuthorizeUser(AccessLevel = "UserBankAccess")]
        public ActionResult UserBankAccess()
        {
            return View();
        }
        public JsonResult GetBankMasterList()
        {
            return Json(_userBank.GetBankAccount(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBankAccesDetByUser(string UserId)
        {
            return Json(_userBank.GetBankAccesDetByUser(UserId), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetAllLdapUserList()
        {
            return Json(GetAllUsers(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveUserBankAccess(List<UserBankAccessDet> AddedUserList)
        {
            return Json(_userBank.SaveUserBankAccess(AddedUserList,User.UserId(),User.Department()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult RemoveBankAccessById(int CntcPId)
        {
            return Json(_userBank.RemoveBankAccessById(CntcPId,User.UserId(),User.Department()), JsonRequestBehavior.AllowGet);
        }

        public List<LDAPUser> GetAllUsers()
        {
            List<LDAPUser> userList = new List<LDAPUser>();
            List<LDAPUser> userListFiltered = new List<LDAPUser>();
            LDAPUser user = new LDAPUser();
            try
            {
                List<LdapEntry> nextEntry = runLdap.getAlluserlist("(objectClass=inetOrgPerson)");
                for (int x = 0; x < nextEntry.Count(); x++)
                {
                    user.UID = nextEntry[x].getAttribute("uid").StringValue;
                    user.FirstName = nextEntry[x].getAttribute("cn").StringValue;
                    user.LastName = nextEntry[x].getAttribute("sn").StringValue;
                    user.Group = nextEntry[x].getAttribute("employeeType").StringValue;
                    userList.Add(user); 
                }
                if (userList.Any())
                {
                    userListFiltered = userList.Where(y => y.Group == "Finance").ToList(); ;
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", ex, "UserBankAccessController", "GetAllUsers");
            }
            return userListFiltered;
        }
        public struct LDAPUser
        {
            public string UID { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Group { get; set; }
        }

    }
}
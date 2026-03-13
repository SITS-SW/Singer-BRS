using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static SITS.SIN.BRS.BL.Controller.UserAccessCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class UserAccessController : Controller
    {
        // GET: UserAccess

        UserAccessCtrlLogic userAccessCtrlLogic = new UserAccessCtrlLogic();

        [AuthorizeUser(AccessLevel = "UserAccess")]
        public ActionResult AccessSetup()
        {
            return View();
        }

        public JsonResult GetActiveUserRole()
        {
            return Json(userAccessCtrlLogic.GetActiveUserRole(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetActiveSystems()
        {
            return Json(userAccessCtrlLogic.GetActiveSystemList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetRolesBySystem(int SystemId)
        {
            return Json(userAccessCtrlLogic.GetActiveUserRolesList(SystemId), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetSystemModuleByRole(int ID, int SystemId)
        {
            return Json(userAccessCtrlLogic.GetSystemModuleByRole(ID, SystemId), JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveUserAccess(List<ModuleAccessEntity> SystemModuleList)
        {
            return Json(userAccessCtrlLogic.SaveUserAccess( User.UserId(), User.Department(), SystemModuleList), JsonRequestBehavior.AllowGet);
        }

        


    }
}
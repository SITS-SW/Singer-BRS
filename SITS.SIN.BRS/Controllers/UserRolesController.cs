using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class UserRolesController : Controller
    {
        UserRolesCtrlLogic userRolesCtrlLogic = new UserRolesCtrlLogic();
        // GET: UserRoles
        [AuthorizeUser(AccessLevel = "UserRoles")]
        public ActionResult UserRoles()
        {
            return View();
        }

        public JsonResult SaveUserRoles(int ID, string RoleName, string Note, int SystemId, int IsActive)
        {
            return Json(userRolesCtrlLogic.SaveUserRoles(ID, RoleName, Note, SystemId, IsActive, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetActiveSystems()
        {
            return Json(userRolesCtrlLogic.GetActiveSystemsList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetActiveUserRoles()
        {
            return Json(userRolesCtrlLogic.GetActiveUserRoles(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSelectedRoleById(int RoleId)
        {
            return Json(userRolesCtrlLogic.GetSelectedRoleById(RoleId), JsonRequestBehavior.AllowGet);
        }
    }
}
using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static SITS.SIN.BRS.BL.Controller.UserRoleAccessCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class UserRoleAccessController : Controller
    {
        UserRoleAccessCtrlLogic userRoleAccessCtrlLogic = new UserRoleAccessCtrlLogic();
        // GET: UserRoleAccess

        [AuthorizeUser(AccessLevel = "UserRoleAccess")]
        public ActionResult UserRoleAccess()
        {
            return View();
        }
        

        public JsonResult GetActiveSystems()
        {
            return Json(userRoleAccessCtrlLogic.GetActiveSystemList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetRolesBySystem(int SystemId)
        {
            return Json(userRoleAccessCtrlLogic.GetActiveUserRolesList(SystemId), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetActiveBrUsers()
        {
            return Json(userRoleAccessCtrlLogic.GetActiveBrUsersList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetRoleAccessDetByUser(int UserId)
        {
            return Json(userRoleAccessCtrlLogic.GetRoleAccessDetByUser(UserId), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RemoveRoleAccessById(int CntcPId)
        {
            return Json(userRoleAccessCtrlLogic.RemoveRoleAccessById(CntcPId, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveUserRoleAccess(List<UserRoleAccessDet> AddedUserList)
        {
            return Json(userRoleAccessCtrlLogic.SaveUserRoleAccess(AddedUserList, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
    }
}
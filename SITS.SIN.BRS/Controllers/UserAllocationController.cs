using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static SITS.SIN.BRS.BL.Controller.UserAllocationCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class UserAllocationController : Controller
    {
        UserAllocationCtrlLogic userAllocationCtrlLogic = new UserAllocationCtrlLogic();
        // GET: UserAllocation

        [AuthorizeUser(AccessLevel = "UserAllocation")]
        public ActionResult UserAllocation()
        {
            return View();
        }

        public JsonResult GetActiveBrUsers()
        {
            return Json(userAllocationCtrlLogic.GetActiveBrUsersList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetActiveUserRoles()//only DOCCAP USERS
        {
            return Json(userAllocationCtrlLogic.GetActiveUserRolesList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetActiveBranchList()
        {
            return Json(userAllocationCtrlLogic.GetActiveBranchList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetRoleAccessDetByUser(string UserId)
        {
            return Json(userAllocationCtrlLogic.GetRoleAccessDetByUser(UserId), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveUserRoleAllocate(List<UserAllocateDetail> AddedUserList)
        {
            return Json(userAllocationCtrlLogic.SaveUserRoleAllocate(AddedUserList, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RemoveRoleAllocateById(int CntcPId)
        {
            return Json(userAllocationCtrlLogic.RemoveRoleAllocateById(CntcPId, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
    }
}
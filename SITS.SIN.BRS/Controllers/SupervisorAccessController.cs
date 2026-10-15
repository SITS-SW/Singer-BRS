using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static SITS.SIN.BRS.BL.Controller.SupervisorAccessCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class SupervisorAccessController : Controller
    {
        SupervisorAccessCtrlLogic supervisorAccessCtrlLogic = new SupervisorAccessCtrlLogic();
        // GET: SupervisorAccess
        [AuthorizeUser(AccessLevel = "SupervisorAccess")]
        public ActionResult SupervisorAccess()
        {
            return View();

           
        }

        public JsonResult GetActiveBrUsers()
        {
            return Json(supervisorAccessCtrlLogic.GetActiveBrUsersList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSupervisorAccessByUser(string UserId)
        {
            return Json(supervisorAccessCtrlLogic.GetSupervisorAccessByUser(UserId), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RemoveSupervisorById(int CntcPId)
        {
            return Json(supervisorAccessCtrlLogic.RemoveSupervisorById(CntcPId, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveSupervisorAccess(List<SupervisorAccessDet> AddedUserList)
        {
            return Json(supervisorAccessCtrlLogic.SaveSupervisorAccess(AddedUserList, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
    }
}

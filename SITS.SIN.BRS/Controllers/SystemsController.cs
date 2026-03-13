using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class SystemsController : Controller
    {
        SystemsCtrlLogic systemsCtrlLogic = new SystemsCtrlLogic();
        // GET: Systems
        [AuthorizeUser(AccessLevel = "Systems")]
        public ActionResult Systems()
        {
            return View();
        }

        public JsonResult SaveSystemDetails(int ID, string SystemName, int IsActive)
        {
            return Json(systemsCtrlLogic.SaveSystemDetails(ID, SystemName, IsActive, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllBrSystems()
        {
            return Json(systemsCtrlLogic.GetAllBrSystemsList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSelectedBrSystemById(int Id)
        {
            return Json(systemsCtrlLogic.GetSelectedBrSystemById(Id), JsonRequestBehavior.AllowGet);
        }
    }
}
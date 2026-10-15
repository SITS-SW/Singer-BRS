using SITS.SIN.BRS.BL.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SITS.SIN.BRS.Helper;

namespace SITS.SIN.BRS.Controllers
{
    public class ReasonSetupController : Controller
    {
        ReasonCtrlLogic reasonCtrlLogic = new ReasonCtrlLogic();

        // GET: ReasonSetup
        [AuthorizeUser(AccessLevel = "URReason")]
        public ActionResult Reason()
        {
            return View();
        }
        public JsonResult SaveReasonSetup(int ID,string Reason, string Note,int IsEmail, int IsActive)
        {

            return Json(reasonCtrlLogic.SaveReasonSetup(ID, Reason,  Note, User.UserId(),User.Department(), IsEmail, IsActive), JsonRequestBehavior.AllowGet);
        }

          public JsonResult GetAllReasonSetup()
        {
            return Json(reasonCtrlLogic.GetAllReasonSetup(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetReasonSetupByID(int ID)
        {
            return Json(reasonCtrlLogic.GetReasonSetupByID(ID), JsonRequestBehavior.AllowGet);
        }
        
    }
}
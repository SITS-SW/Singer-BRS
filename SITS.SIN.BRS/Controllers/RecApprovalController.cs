//using System;
using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class RecApprovalController : Controller
    {
        RecApprovalLogic recApprovalLogic = new RecApprovalLogic();
        // GET: RecApproval
        public ActionResult RecApproval()
        {
            return View();
        }
        public JsonResult GetBankMasterList()
        {
            return Json(recApprovalLogic.GetBankMasterList(), JsonRequestBehavior.AllowGet);
        }


        public JsonResult ViewRecSummary(int Year, int Month, int Bank)
        {
            var lastDayOfMonth = DateTime.DaysInMonth(Year,Month);
            DateTime toDate = new DateTime(Year, Month, lastDayOfMonth);
            return Json(recApprovalLogic.ViewRecSummary(toDate, Bank, User.UserId()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ValidateExistingApproval(int Year, int Month, int Bank)
        {
           
            return Json(recApprovalLogic.ValidateExistingApproval(Year, Month, Bank), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SubmitApproval(int itemId)
        {

            return Json(recApprovalLogic.SubmitApproval(itemId), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDetailList(int ItemId)
        {

            var ResTrans = Json(recApprovalLogic.GetDetailList(ItemId), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult CheckAuthorized()
        {
            return Json(recApprovalLogic.CheckAuthorized(User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ClearForm(int itemId)
        {

            return Json(recApprovalLogic.ClearForm(itemId), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPendingApproval()
        {

            var ResTrans = Json(recApprovalLogic.GetPendingApproval(), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

    }
}
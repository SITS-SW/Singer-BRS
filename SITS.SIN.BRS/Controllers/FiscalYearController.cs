using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class FiscalYearController : Controller
    {
        // GET: FiscalYear
        FiscalYearCtrlLogic fiscalYearCtrlLogic = new FiscalYearCtrlLogic();

        [AuthorizeUser(AccessLevel = "FiscalYear")]
        public ActionResult FiscalYear()
        {
            return View();
        }

        public JsonResult GetAllFiscalYears()
        {
            return Json(fiscalYearCtrlLogic.GetAllFiscalYears(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFiscalYearById(int fiscalYearId)
        {
            return Json(fiscalYearCtrlLogic.GetFiscalYearById(fiscalYearId), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveFiscalYear(int ID, string StartYear, string StartMonth, string StartDay, string EndYear, string EndMonth, string EndDay, string Note, int IsActive)
        {
            return Json(fiscalYearCtrlLogic.SaveFiscalYear(ID, StartYear, StartMonth, StartDay, EndYear, EndMonth, EndDay, Note, User.UserId(), User.Department(), IsActive), JsonRequestBehavior.AllowGet);
        }
        public JsonResult CheckFiscalYearValidity(int ID, string StartYear, string StartMonth, string StartDay, string EndYear, string EndMonth, string EndDay, string Note, int IsActive)
        {
            return Json(fiscalYearCtrlLogic.CheckFiscalYearValidity(ID, StartYear, StartMonth, StartDay, EndYear, EndMonth, EndDay, Note, User.UserId(), User.Department(), IsActive), JsonRequestBehavior.AllowGet);
        }
        
    }
}
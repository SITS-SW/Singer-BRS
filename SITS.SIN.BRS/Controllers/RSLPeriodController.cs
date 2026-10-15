using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class RSLPeriodController : Controller
    {
        // GET: RSLPeriod

        RSLPeriodCtrlLogic rSLPeriodCtrlLogic = new RSLPeriodCtrlLogic();
        [AuthorizeUser(AccessLevel = "RSLPeriod")]
        public ActionResult RSLPeriod()
        {
            return View();
        }
        public JsonResult GetActiveFiscalYears()
        {
            return Json(rSLPeriodCtrlLogic.GetActiveFiscalYears(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetAllRslPeriods()
        {
            return Json(rSLPeriodCtrlLogic.GetAllRslPeriods(), JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetRSLByYear(int FYId)
        {
            return Json(rSLPeriodCtrlLogic.GetRSLByYear(FYId), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetRslPeriodById(int RId)
        {
            return Json(rSLPeriodCtrlLogic.GetRslPeriodById(RId), JsonRequestBehavior.AllowGet);
        }
        
        public JsonResult CheckRslPeriodMaster(int ID, int yearId, string startDate, string endDate, string fiscalStDate,string fiscalEndDate, int IsActive)
        {
            return Json(rSLPeriodCtrlLogic.CheckRslPeriodMaster(ID, yearId, startDate, endDate, fiscalStDate, fiscalEndDate, IsActive), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveRSLPeriodMaster(int ID, int yearId, string startDate, string endDate, string fiscalStDate, string fiscalEndDate,string Note, int IsActive)
        {
            return Json(rSLPeriodCtrlLogic.SaveRSLPeriodMaster(ID, yearId, startDate, endDate, fiscalStDate, fiscalEndDate, Note, User.UserId(), User.Department(), IsActive), JsonRequestBehavior.AllowGet);
        }
        

    }
}